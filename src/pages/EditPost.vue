<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ pageTitle }}</h1>

      <!-- Edit post form -->
      <PostForm
        :cancel-to="`/${role}/myposts`"
        :after-to="`/${role}/myposts`"
        :initial-title="initialTitle"
        :initial-content="initialContent"
      />
    </section>

    <!-- Navigation sidebar -->
    <aside class="sidebar">
      <div class="panel">
        <h2>{{ dashboardTitle }}</h2>
        <div class="stack">
          <RouterLink :to="`/${role}/topics`"  class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`"     class="btn">New Post</RouterLink>
          <RouterLink v-if="role === 'mod'"   to="/mod/flagged"         class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged"       class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users"         class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog"       class="btn">User Activity Log</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Imports
import { computed } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import PostForm from '@/components/PostForm.vue'

defineOptions({ name: 'EditPostPage' })

// Route
const route = useRoute()

// Role from URL
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'user'
})

// Sidebar title
const dashboardTitle = computed(() => {
  const map = {
    admin: 'Admin Dashboard',
    mod: 'Moderator Dashboard',
    user: 'User Dashboard',
    guest: 'User Dashboard',
  }
  return map[role.value]
})

// Page title
const pageTitle = computed(() => {
  const map = {
    admin: 'Admin - Edit Post',
    mod: 'Moderator - Edit Post',
    user: 'Edit Post',
    guest: 'Edit Post',
  }
  return map[role.value]
})

// Initial values (demo; replace with real data later)
const initialTitle = 'Sample Title'
const initialContent = 'Sample body text...'
</script>
