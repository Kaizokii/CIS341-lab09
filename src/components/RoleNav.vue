<template>
  <!-- Group of navigation buttons -->
  <div class="stack">
    <!-- Link to see all topics -->
    <RouterLink to="/topics" class="btn">Topics</RouterLink>

    <!-- Shows only when logged in -->
    <RouterLink
      v-if="role !== 'guest'"
      to="/myposts"
      class="btn"
    >
      My Posts
    </RouterLink>

    <!-- Button to create a post -->
    <RouterLink
      v-if="role !== 'guest'"
      to="/new"
      class="btn"
    >
      New Post
    </RouterLink>

    <!-- For moderators and admins -->
    <RouterLink
      v-if="role === 'mod' || role === 'admin'"
      to="/mod/flagged"
      class="btn"
    >
      Flagged
    </RouterLink>

    <!-- Admin-only user list -->
    <RouterLink
      v-if="role === 'admin'"
      to="/admin/users"
      class="btn"
    >
      Users
    </RouterLink>

    <!-- Admin activity history -->
    <RouterLink
      v-if="role === 'admin'"
      to="/admin/userlog"
      class="btn"
    >
      User Activity Log
    </RouterLink>

    <!-- Log out button -->
    <RouterLink to="/" class="btn">Log out</RouterLink>
  </div>
</template>

<script setup>
// User role controls buttons
defineProps({
  role: {
    type: String,
    default: 'guest'
  }
})
</script>
