<template>
  <main>
    <!-- Page title -->
    <h1>Login</h1>

    <!-- Error message -->
    <p v-if="errorMsg" class="error" aria-live="polite">
      {{ errorMsg }}
    </p>

    <!-- Login form -->
    <form class="login-form" @submit.prevent="handleLogin">
      <div class="login-form-row">
        <label for="username">Username</label>
        <input id="username" v-model.trim="username" type="text" autocomplete="username" />
      </div>

      <div class="login-form-row">
        <label for="password">Password</label>
        <input
          id="password"
          v-model.trim="password"
          type="password"
          autocomplete="current-password"
        />
      </div>

      <button type="submit" :disabled="submitting">
        {{ submitting ? 'Logging in...' : 'Log In' }}
      </button>
    </form>

    <!-- Test user info for instructor -->
    <section class="hint">
      <h2>Test user account</h2>
      <p>Username: <code>testuser</code></p>
      <p>Password: <code>Password123!</code></p>
    </section>

    <!-- Quick links to enter as different roles -->
    <ul>
      <li><RouterLink to="/guest/topics">Enter as Guest</RouterLink></li>
      <li><RouterLink to="/mod/topics">Enter as Moderator</RouterLink></li>
      <li><RouterLink to="/admin/topics">Enter as Admin</RouterLink></li>
    </ul>
  </main>
</template>

<script setup>
import { ref } from 'vue'
import { useRoute, useRouter, RouterLink } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

defineOptions({ name: 'LoginPage' })

const username = ref('')
const password = ref('')
const errorMsg = ref('')
const submitting = ref(false)

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()

const handleLogin = async () => {
  if (!username.value || !password.value) {
    errorMsg.value = 'Please enter username and password.'
    return
  }

  errorMsg.value = ''
  submitting.value = true

  try {
    await auth.login(username.value, password.value)

    // If they were trying to go somewhere protected, send them back there
    const redirect = route.query.redirect
    if (redirect) {
      await router.push(redirect)
    } else {
      // Otherwise, go to the normal user topics dashboard
      await router.push('/user/topics')
    }
  } catch {
    errorMsg.value = auth.error || 'Login failed. Check your credentials.'
  } finally {
    submitting.value = false
  }
}
</script>
