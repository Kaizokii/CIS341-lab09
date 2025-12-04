<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>{{ title }}</h1>

      <!-- Flagged posts list -->
      <section>
        <ul class="topic-list">
          <li v-for="n in 4" :key="n" class="topic-row">
            <div class="topic-main">
              <strong class="topic-title">Flagged Post {{ n }}</strong>
              <p class="topic-snippet">
                Lorem ipsum dolor sit amet, consectetur adipiscing elit. Duis nec metus et justo
                porttitor sagittis.
              </p>
            </div>

            <!-- Action buttons -->
            <div class="topic-actions">
              <button class="ghost">Review</button>
              <button class="ghost">Delete</button>
            </div>
          </li>
        </ul>
      </section>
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

defineOptions({ name: 'FlaggedPostsPage' })

// Current route
const route = useRoute()

// Role from route params or path
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'mod'
})

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// Title changes depending on role
const title = computed(() =>
  role.value === 'admin' ? 'Admin - Flagged Posts' : 'Moderator - Flagged Posts'
)
</script>
