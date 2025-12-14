<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>{{ pageTitle }}</h1>

      <!-- Loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Error message -->
      <p v-else-if="error" style="color: crimson">{{ error }}</p>

      <!-- Message when no posts -->
      <p v-else-if="!myTopics.length">
        You have not created any posts yet.
      </p>

      <!-- List of your posts -->
      <ul v-else class="topic-list">
        <li v-for="topic in myTopics" :key="topic.id" class="topic-row">
          <!-- Post title -->
          <span class="topic-title">{{ topic.title }}</span>

          <!-- Action buttons -->
          <div class="topic-actions">
            <!-- Open post -->
            <RouterLink :to="`/${role}/comments/${topic.id}`" class="link">
              Open
            </RouterLink>

            <!-- Edit post -->
            <RouterLink :to="`/${role}/edit/${topic.id}`" class="link">
              Edit
            </RouterLink>

            <!-- Delete post -->
            <button class="ghost" type="button" @click="onDelete(topic.id)">
              Delete
            </button>
          </div>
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
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">
            My Posts
          </RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`" class="btn">
            New Post
          </RouterLink>
          <RouterLink v-if="role === 'mod'" to="/mod/flagged" class="btn">
            Flagged
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged" class="btn">
            Flagged
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users" class="btn">
            Users
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog" class="btn">
            User Activity Log
          </RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Used for page logic
import { computed, onMounted, watch } from 'vue'
// Used for page links
import { useRoute, RouterLink } from 'vue-router'
// App data store
import { useDiscussionStore } from '@/stores/discussion'

// Current page info
const route = useRoute()

// Allowed user roles
const allowed = ['guest', 'user', 'mod', 'admin']

// Figure out current role
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'user'
})

// Sidebar title text
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
      ? 'Moderator Dashboard'
      : 'User Dashboard',
)

// Page title text
const pageTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin - My Posts'
    : role.value === 'mod'
      ? 'Moderator - My Posts'
      : 'My Posts',
)

// App data access
const discussion = useDiscussionStore()

// User’s posts
const myTopics = computed(() => discussion.myTopics ?? [])
// Loading status
const loading = computed(() => discussion.loading)
// Error message
const error = computed(() => discussion.error)

// Load user posts
async function loadMine(force = false) {
  try {
    await discussion.fetchMyTopics(force)
  } catch {
    // Errors handled elsewhere
  }
}

// Load posts when page opens
onMounted(async () => {
  await loadMine(true)
})

// Reload if role changes
watch(
  () => role.value,
  async () => {
    await loadMine(true)
  },
)

// Delete a post
async function onDelete(id) {
  // Ask before deleting
  const confirmed = window.confirm('Are you sure you want to delete this post?')
  if (!confirmed) return

  try {
    // Delete the post
    await discussion.deleteTopic(id)
  } catch {
    // Errors handled elsewhere
  }
}
</script>
