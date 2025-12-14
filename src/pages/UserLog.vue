<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>User Activity Log</h1>

      <!-- Show loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="error" class="error">{{ error }}</p>

      <!-- List of activity items -->
      <ul v-else class="topic-list">
        <li v-for="e in events" :key="eventKey(e)" class="topic-row">
          <!-- One activity line -->
          <span class="topic-title">
            {{ eventText(e) }}
          </span>

          <!-- Action button area -->
          <div class="topic-actions">
            <!-- Open button when possible -->
            <button v-if="canOpen(e)" class="ghost" type="button" @click="openEvent(e)">
              Open
            </button>
          </div>
        </li>

        <!-- Message when empty -->
        <li v-if="events.length === 0" class="topic-row">
          <span class="topic-title"><em>No activity found.</em></span>
        </li>
      </ul>
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard heading -->
        <h2>{{ dashboardTitle }}</h2>

        <!-- Navigation buttons -->
        <div class="stack">
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`" class="btn">New Post</RouterLink>
          <RouterLink v-if="role === 'mod'" to="/mod/flagged" class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged" class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users" class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog" class="btn">User Activity Log</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Page tools
import { computed, ref, onMounted, watch } from 'vue'
// Page navigation
import { useRoute, useRouter, RouterLink } from 'vue-router'
// Used to call the API
import { http } from '@/lib/http'

// Page address info
const route = useRoute()
// Used to change pages
const router = useRouter()

// Allowed role names
const allowedRoles = ['guest', 'user', 'mod', 'admin']

// Figure out current role
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowedRoles.includes(seg) ? seg : 'admin'
})

// Sidebar title text
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// List of activity items
const events = ref([])
// Loading status
const loading = ref(false)
// Error message
const error = ref(null)

// Optional filter by user
const userId = computed(() => {
  const raw = route.query.userId
  return typeof raw === 'string' && raw.length ? raw : null
})

// Load the activity log
async function loadLog() {
  loading.value = true
  error.value = null

  try {
    // Ask server for log list
    const { data } = await http.get('/admin/userlog', {
      withCredentials: true,
      params: userId.value ? { userId: userId.value } : {},
    })

    // Save results to page
    events.value = Array.isArray(data) ? data : []
  } catch {
    // Show load error
    error.value = 'Failed to load user log.'
    events.value = []
  } finally {
    // Stop loading message
    loading.value = false
  }
}

// Unique key for each item
function eventKey(e) {
  const type = e?.type ?? 'event'
  const id = e?.id ?? Math.random()
  const when = e?.createdAt ?? ''
  return `${type}-${id}-${when}`
}

// Text shown for each item
function eventText(e) {
  const who = e?.username ? `by ${e.username}` : 'by unknown'
  const when = e?.createdAt ? formatDate(e.createdAt) : ''
  const type = e?.type ?? 'activity'

  if (type === 'topic') {
    const title = e?.title ?? `Topic ${e?.id ?? ''}`
    return `Topic created: ${title} ${who} ${when}`.trim()
  }

  if (type === 'comment') {
    return `Comment created ${who} ${when}`.trim()
  }

  if (type === 'reply') {
    return `Reply created ${who} ${when}`.trim()
  }

  return `Activity ${who} ${when}`.trim()
}

// Convert date to readable text
function formatDate(iso) {
  try {
    return iso ? new Date(iso).toLocaleString() : ''
  } catch {
    return ''
  }
}

// Decide if "Open" shows
function canOpen(e) {
  return e?.type === 'topic' && Number(e?.id) > 0
}

// Open the related topic
function openEvent(e) {
  const id = Number(e?.id)
  if (!Number.isFinite(id) || id <= 0) return

  router.push(`/admin/comments/${id}`)
}

// Load when page opens
onMounted(loadLog)
// Reload when filter changes
watch(userId, loadLog)
</script>
