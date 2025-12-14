<!-- Login page -->
<template>
  <!-- Login page layout -->
  <main class="login-page">
    <section class="login-center">
      <div class="login-card">
        <!-- Page title -->
        <h1 class="login-title">Login</h1>

        <!-- Page description -->
        <p class="login-card-label">Sign in to view topics</p>

        <!-- Login error message -->
        <p v-if="errorMsg" class="error" aria-live="polite">
          {{ errorMsg }}
        </p>

        <!-- Login form -->
        <form class="login-form" @submit.prevent="handleLogin">
          <!-- Username field -->
          <div class="login-form-row">
            <label for="username">Username</label>
            <input
              id="username"
              v-model.trim="username"
              type="text"
              autocomplete="username"
              @blur="v$.username.$touch()"
            />
            <!-- Username errors -->
            <p v-if="v$.username.$error" class="error">
              <span v-if="!v$.username.required">Username is required.</span>
              <span v-else-if="!v$.username.maxLength">Username is too long.</span>
            </p>
          </div>

          <!-- Password field -->
          <div class="login-form-row">
            <label for="password">Password</label>
            <input
              id="password"
              v-model="password"
              type="password"
              autocomplete="current-password"
              @blur="v$.password.$touch()"
            />
            <!-- Password errors -->
            <p v-if="v$.password.$error" class="error">
              <span v-if="!v$.password.required">Password is required.</span>
              <span v-else-if="!v$.password.minLength">Password is too short.</span>
              <span v-else-if="!v$.password.maxLength">Password is too long.</span>
            </p>
          </div>

          <!-- Login buttons -->
          <div class="login-actions">
            <!-- Login button -->
            <button type="submit" :disabled="submitting">
              {{ submitting ? 'Logging in...' : 'Login' }}
            </button>

            <!-- Continue as guest -->
            <RouterLink to="/guest/topics" class="login-guest-btn">
              Guest
            </RouterLink>
          </div>
        </form>
      </div>
    </section>
  </main>
</template>

<script setup>
// Used to store text
import { ref } from 'vue'
// Used to change pages
import { useRouter, RouterLink } from 'vue-router'
// User login data
import { useAuthStore } from '@/stores/auth'
// Form checking tool
import useVuelidate from '@vuelidate/core'
// Form rules
import { required, minLength, maxLength } from '@vuelidate/validators'

// Page name
defineOptions({ name: 'LoginPage' })

// Username input
const username = ref('')
// Password input
const password = ref('')
// Error message text
const errorMsg = ref('')
// Button loading state
const submitting = ref(false)

// Page navigation
const router = useRouter()
// Login store
const auth = useAuthStore()

// Form rules
const rules = {
  username: { required, maxLength: maxLength(50) },
  password: { required, minLength: minLength(6), maxLength: maxLength(200) },
}

// Track form errors
const v$ = useVuelidate(rules, { username, password })

function getHomePathForRole(role) {
  // Choose home page
  if (role === 'admin') return '/admin/topics'
  if (role === 'mod') return '/mod/topics'
  if (role === 'user') return '/user/topics'
  return '/guest/topics'
}

const handleLogin = async () => {
  // Clear old errors
  errorMsg.value = ''

  // Check form fields
  const ok = await v$.value.$validate()
  if (!ok) {
    errorMsg.value = 'Please fix the errors and try again.'
    return
  }

  // Disable button
  submitting.value = true

  try {
    // Try logging in
    await auth.login(username.value, password.value)

    // Go to home page
    const home = getHomePathForRole(auth.role)
    await router.push(home)
  } catch {
    // Show login error
    errorMsg.value = auth.error || 'Login failed. Check your credentials.'
  } finally {
    // Re-enable button
    submitting.value = false
  }
}
</script>
