<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ pageTitle }}</h1>

      <!-- Post form with dynamic cancel and redirect paths -->
      <PostForm :cancel-to="`/${role}/topics`" :after-to="afterTo" />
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

defineOptions({ name: 'CreatePostPage' })

// Current route
const route = useRoute()

// Role from route or default to guest
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'guest'
})

// Sidebar title based on role
const dashboardTitle = computed(() => {
  const map = {
    admin: 'Admin Dashboard',
    mod: 'Moderator Dashboard',
    user: 'User Dashboard',
    guest: 'User Dashboard',
  }
  return map[role.value]
})

// After posting, go to myposts for user/mod/admin; otherwise back to topics
const afterTo = computed(() => {
  const map = {
    admin: '/admin/myposts',
    mod: '/mod/myposts',
    user: '/user/myposts',
    guest: '/guest/topics',
  }
  return map[role.value]
})

// Title changes based on role
const pageTitle = computed(() => {
  const map = {
    admin: 'Admin - Create Post',
    mod: 'Moderator - Create Post',
    user: 'User - Create Post',
    guest: 'Create Post',
  }
  return map[role.value]
})
</script>
