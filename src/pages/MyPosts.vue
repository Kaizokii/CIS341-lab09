<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ pageTitle }}</h1>

      <!-- List of user's posts -->
      <ul class="topic-list">
        <li v-for="n in 4" :key="n" class="topic-row">
          <span class="topic-title">My Topic {{ n }}</span>
          <div class="topic-actions">
            <RouterLink :to="`/${role}/comments/${n}`" class="link">Open</RouterLink>
            <RouterLink :to="`/${role}/edit`" class="link">Edit</RouterLink>
            <button class="ghost">Delete</button>
          </div>
        </li>
      </ul>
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

// Current route
const route = useRoute()

// Get role from route
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'user'
})

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin' ? 'Admin Dashboard'
  : role.value === 'mod' ? 'Moderator Dashboard'
  : 'User Dashboard'
)

// Page title based on role
const pageTitle = computed(() =>
  role.value === 'admin' ? 'Admin - My Posts'
  : role.value === 'mod' ? 'Moderator - My Posts'
  : 'My Posts'
)
</script>
