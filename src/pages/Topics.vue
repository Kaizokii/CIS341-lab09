<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>{{ pageTitle }}</h1>

      <!-- Show loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="error" style="color:crimson">{{ error }}</p>

      <!-- Show topics list -->
      <TopicList
        v-else
        :role="role"
        :comments-to="`/${role}/comments`"
        :items="topics"
        :can-delete="canDelete"
        @delete="onDelete"
      />
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard heading -->
        <h2 style="margin-top:0">{{ dashboardTitle }}</h2>

        <!-- Navigation buttons -->
        <div class="stack">
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>

          <!-- Only for logged-in users -->
          <RouterLink
            v-if="role !== 'guest'"
            :to="`/${role}/myposts`"
            class="btn"
          >
            My Posts
          </RouterLink>

          <!-- Only for logged-in users -->
          <RouterLink
            v-if="role !== 'guest'"
            :to="`/${role}/new`"
            class="btn"
          >
            New Post
          </RouterLink>

          <!-- Only for moderators -->
          <RouterLink
            v-if="role === 'mod'"
            to="/mod/flagged"
            class="btn"
          >
            Flagged
          </RouterLink>

          <!-- Only for admins -->
          <RouterLink
            v-if="role === 'admin'"
            to="/admin/flagged"
            class="btn"
          >
            Flagged
          </RouterLink>

          <!-- Only for admins -->
          <RouterLink
            v-if="role === 'admin'"
            to="/admin/users"
            class="btn"
          >
            Users
          </RouterLink>

          <!-- Only for admins -->
          <RouterLink
            v-if="role === 'admin'"
            to="/admin/userlog"
            class="btn"
          >
            User Activity Log
          </RouterLink>

          <!-- Log out link -->
          <RouterLink to="/" class="btn">Logout</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Used for page logic
import { computed, onMounted } from 'vue'
// Used for page links
import { useRoute, RouterLink } from 'vue-router'
// Topic list display
import TopicList from '@/components/TopicList.vue'
// App data store
import { useDiscussionStore } from '@/stores/discussion'

// Page name
defineOptions({ name: 'TopicsPage' })

// Current page info
const route = useRoute()

// Allowed role names
const ALLOWED_ROLES = ['guest', 'user', 'mod', 'admin']

// Figure out current role
const role = computed(() => {
  const seg =
    (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return ALLOWED_ROLES.includes(seg) ? seg : 'guest'
})

// Only mods and admins delete
const canDelete = computed(() => role.value === 'mod' || role.value === 'admin')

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
    ? 'Admin — Topics'
    : role.value === 'mod'
      ? 'Moderator — Topics'
      : role.value === 'user'
        ? 'User — Topics'
        : 'Guest — Topics',
)

// App data access
const discussion = useDiscussionStore()
const topics = computed(() => discussion.topics)
const loading = computed(() => discussion.loading)
const error = computed(() => discussion.error)

// Load topics when page opens
onMounted(async () => {
  try {
    await discussion.fetchTopics()
  } catch {
    // Errors handled elsewhere
  }
})

// Delete a topic
async function onDelete(topicId) {
  // Make sure id is valid
  const id = Number(topicId)
  if (!Number.isFinite(id) || id <= 0) return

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
