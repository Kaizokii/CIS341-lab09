<template>
  <!-- Navigation button group -->
  <div class="stack">
    <!-- Public: topics list -->
    <RouterLink to="/topics" class="btn">Topics</RouterLink>

    <!-- Auth-only: user's own posts -->
    <RouterLink
      v-if="role !== 'guest'"
      to="/myposts"
      class="btn"
    >
      My Posts
    </RouterLink>

    <!-- Auth-only: create new post -->
    <RouterLink
      v-if="role !== 'guest'"
      to="/new"
      class="btn"
    >
      New Post
    </RouterLink>

    <!-- Moderator/Admin: flagged posts -->
    <RouterLink
      v-if="role === 'mod' || role === 'admin'"
      to="/mod/flagged"
      class="btn"
    >
      Flagged
    </RouterLink>

    <!-- Admin-only: user management -->
    <RouterLink
      v-if="role === 'admin'"
      to="/admin/users"
      class="btn"
    >
      Users
    </RouterLink>

    <!-- Admin-only: user activity log -->
    <RouterLink
      v-if="role === 'admin'"
      to="/admin/userlog"
      class="btn"
    >
      User Activity Log
    </RouterLink>

    <!-- All roles: log out -->
    <RouterLink to="/" class="btn">Log out</RouterLink>
  </div>
</template>

<script setup>
// Props: current user's role controls which links are shown
defineProps({
  role: {
    type: String,
    default: 'guest'
  }
})
</script>
