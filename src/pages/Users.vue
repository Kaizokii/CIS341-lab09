<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>Users</h1>

      <!-- Show total count -->
      <p class="section-subtitle">Total Users: {{ userCount }}</p>

      <!-- Show loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="error" class="error">{{ error }}</p>

      <!-- List of users -->
      <ul v-else class="topic-list">
        <li v-for="u in users" :key="u.id" class="topic-row">
          <!-- Username and role text -->
          <span class="topic-title">
            {{ u.username }} ({{ rolesText(u) }})
          </span>

          <!-- Action buttons -->
          <div class="topic-actions">
            <!-- Open user log -->
            <button class="ghost" type="button" @click="goUserLog(u)">
              View Log
            </button>
          </div>
        </li>

        <!-- Message when empty -->
        <li v-if="users.length === 0" class="topic-row">
          <span class="topic-title"><em>No users found.</em></span>
        </li>
      </ul>
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Sidebar heading -->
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

        <!-- Show total count again -->
        <div class="meta">Total Users: {{ userCount }}</div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Basic page tools
import { computed, ref, onMounted } from 'vue'

// Page navigation tools
import { useRoute, useRouter, RouterLink } from 'vue-router'

// Used to call the API
import { http } from '@/lib/http'

// Used to change pages
const router = useRouter()
// Current page info
const route = useRoute()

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

// List of users
const users = ref([])
// Loading status
const loading = ref(false)
// Error message
const error = ref(null)

// Total users number
const userCount = computed(() => users.value.length)

// Turn roles into text
function rolesText(u) {
  const r = Array.isArray(u?.roles) ? u.roles : []
  return r.length ? r.join(', ') : 'No role'
}

// Load user list
async function loadUsers() {
  loading.value = true
  error.value = null

  try {
    // Ask server for users
    const { data } = await http.get('/admin/users', { withCredentials: true })
    users.value = Array.isArray(data) ? data : []
  } catch {
    // Show load error
    error.value = 'Failed to load users.'
    users.value = []
  } finally {
    // Stop loading message
    loading.value = false
  }
}

// Go to user's activity
function goUserLog(u) {
  const id = u?.id
  if (!id) return

  router.push({
    path: '/admin/userlog',
    query: { userId: id },
  })
}

// Load when page opens
onMounted(loadUsers)
</script>
