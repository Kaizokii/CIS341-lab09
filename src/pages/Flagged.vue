<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ title }}</h1>

      <!-- Loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Error message -->
      <p v-else-if="error" class="error">{{ error }}</p>

      <!-- Flagged posts list -->
      <section v-else>
        <ul class="topic-list">
          <li v-for="t in flagged" :key="t.id" class="topic-row">
            <!-- Post details -->
            <div class="topic-main">
              <strong class="topic-title">{{ t.title }}</strong>
              <p class="topic-snippet">{{ t.description }}</p>
            </div>

            <!-- Action buttons -->
            <div class="topic-actions">
              <!-- Open post for review -->
              <RouterLink :to="`/${role}/comments/${t.id}`" class="link">
                Review
              </RouterLink>

              <!-- Approve post -->
              <button class="ghost" type="button" @click="onApprove(t)">
                Approve
              </button>

              <!-- Delete post -->
              <button class="ghost" type="button" @click="onDelete(t)">
                Delete
              </button>
            </div>
          </li>

          <!-- Message when none exist -->
          <li v-if="flagged.length === 0" class="topic-row">
            <span class="topic-title"><em>No flagged posts.</em></span>
          </li>
        </ul>
      </section>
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
// Used for calculated values
import { computed, onMounted } from 'vue'
// Page routing
import { useRoute, RouterLink } from 'vue-router'
// App data access
import { useDiscussionStore } from '@/stores/discussion'

// Page name
defineOptions({ name: 'FlaggedPostsPage' })

// Current page info
const route = useRoute()
// Access app data
const discussion = useDiscussionStore()

// Allowed user roles
const allowed = ['guest', 'user', 'mod', 'admin']

// Figure out user role
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'mod'
})

// Sidebar title
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// Page title text
const title = computed(() =>
  role.value === 'admin' ? 'Admin - Flagged Posts' : 'Moderator - Flagged Posts'
)

// Flagged posts list
const flagged = computed(() => discussion.flaggedTopics || [])
// Loading status
const loading = computed(() => discussion.loading)
// Error message
const error = computed(() => discussion.error)

// Load flagged posts on page open
onMounted(async () => {
  try {
    await discussion.fetchFlaggedTopics(true)
  } catch {
    // Errors handled elsewhere
  }
})

async function onApprove(t) {
  // Get post ID
  const id = Number(t?.id)
  if (!Number.isFinite(id) || id <= 0) return

  try {
    // Approve the post
    await discussion.approveTopic(id)
  } catch {
    // Errors handled elsewhere
  }
}

async function onDelete(t) {
  // Get post ID
  const id = Number(t?.id)
  if (!Number.isFinite(id) || id <= 0) return

  // Ask before deleting
  const ok = window.confirm('Delete this post?')
  if (!ok) return

  try {
    // Delete the post
    await discussion.deleteTopic(id)
  } catch {
    // Errors handled elsewhere
  }
}
</script>
