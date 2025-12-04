<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ pageTitle }}</h1>

      <!-- Loading / error states from store -->
      <p v-if="loading">Loading…</p>
      <p v-else-if="error" style="color:crimson">{{ error }}</p>

      <!-- List of topics for the current role -->
      <TopicList
        v-else
        :role="role"
        :comments-to="`/${role}/comments`"
        :items="topics"
      />
    </section>

    <!-- Right sidebar actions (role-specific nav + dynamic title) -->
    <aside class="sidebar">
      <div class="panel">
        <h2 style="margin-top:0">{{ dashboardTitle }}</h2>
        <div class="stack">
          <RouterLink :to="`/${role}/topics`"  class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`"     class="btn">New Post</RouterLink>
          <RouterLink v-if="role === 'mod'"   to="/mod/flagged"        class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged"      class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users"        class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog"      class="btn">User Activity Log</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
import { computed, onMounted } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import TopicList from '@/components/TopicList.vue'
import { useDiscussionStore } from '@/stores/discussion'

defineOptions({ name: 'TopicsPage' })

// Current route
const route = useRoute()

// Allowed roles
const ALLOWED_ROLES = ['guest', 'user', 'mod', 'admin']

// Determine role from route or default to guest
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return ALLOWED_ROLES.includes(seg) ? seg : 'guest'
})

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin' ? 'Admin Dashboard'
  : role.value === 'mod' ? 'Moderator Dashboard'
  : 'User Dashboard'
)

// Page title based on role
const pageTitle = computed(() =>
  role.value === 'admin' ? 'Admin — Topics'
  : role.value === 'mod' ? 'Moderator — Topics'
  : role.value === 'user' ? 'User — Topics'
  : 'Guest — Topics'
)

// Store instance and derived state
const discussion = useDiscussionStore()
const topics  = computed(() => discussion.topics)
const loading = computed(() => discussion.loading)
const error   = computed(() => discussion.error)

// Fetch topics on mount
onMounted(async () => {
  try {
    await discussion.fetchTopics()
  } catch {
    // Store handles error
  }
})
</script>
