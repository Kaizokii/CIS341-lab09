<template>
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>Users</h1>

      <!-- Total users -->
      <p class="section-subtitle">Total Users: {{ userCount }}</p>

      <!-- List of users with action buttons -->
      <ul class="topic-list">
        <li v-for="u in users" :key="u" class="topic-row">
          <span class="topic-title">User {{ u }}</span>
          <div class="topic-actions">
            <button class="ghost" @click="goUserLog">Edit</button>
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
          <!-- Common -->
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>

          <!-- Authenticated (user, mod, admin) -->
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`" class="btn">New Post</RouterLink>

          <!-- Moderator-only -->
          <RouterLink v-if="role === 'mod'" to="/mod/flagged" class="btn">Flagged</RouterLink>

          <!-- Admin-only -->
          <RouterLink v-if="role === 'admin'" to="/admin/flagged" class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users" class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog" class="btn">User Activity Log</RouterLink>

          <!-- Log out -->
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>

        <!-- Total users -->
        <div class="meta">Total Users: {{ userCount }}</div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Imports
import { computed } from 'vue'
import { useRouter, useRoute, RouterLink } from 'vue-router'

// Router + role
const router = useRouter()
const route = useRoute()
const allowedRoles = ['guest', 'user', 'mod', 'admin']

const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowedRoles.includes(seg) ? seg : 'admin'
})

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// Demo data
const users = computed(() => Array.from({ length: 4 }, (_, i) => i + 1))
const userCount = computed(() => users.value.length)

// Go to user log page
const goUserLog = async () => {
  try {
    await router.push('/admin/userlog')
  } catch {
    alert('Navigation failed.')
  }
}
</script>
