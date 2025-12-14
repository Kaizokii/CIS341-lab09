<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>Access denied</h1>

      <!-- Permission message -->
      <p>You do not have permission to view this page.</p>

      <!-- Instruction text -->
      <p class="forbidden-hint">
        Press the button below to go to your topics page.
      </p>

      <!-- Go back button -->
      <button type="button" @click="goToMyTopics">
        Go to my topics
      </button>
    </section>
  </main>
</template>

<script setup>
// Used to change pages
import { useRouter } from 'vue-router'
// Used to check user role
import { useAuthStore } from '@/stores/auth'

// Page navigation
const router = useRouter()
// Logged-in user info
const auth = useAuthStore()

function goToMyTopics() {
  // Get current role
  const role = auth.role || 'guest'

  // Send user to correct topics page
  if (role === 'admin') {
    router.push('/admin/topics')
  } else if (role === 'mod') {
    router.push('/mod/topics')
  } else if (role === 'user') {
    router.push('/user/topics')
  } else {
    router.push('/guest/topics')
  }
}
</script>
