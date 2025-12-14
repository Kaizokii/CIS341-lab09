<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>New Post</h1>

      <!-- Show page error -->
      <p v-if="error" style="color:crimson">{{ error }}</p>

      <!-- New post form -->
      <form @submit.prevent="onCreate">
        <!-- Title section -->
        <div class="form-row">
          <!-- Title label -->
          <div>
            <label for="title">Title</label>
          </div>

          <!-- Title input box -->
          <div>
            <input
              id="title"
              v-model="form.title"
              type="text"
              maxlength="200"
              @blur="v$.title.$touch()"
              style="width:100%"
            />
          </div>

          <!-- Title error message -->
          <div v-if="v$.title.$error" class="field-error-text">
            Title is required.
          </div>
        </div>

        <!-- Description section -->
        <div class="form-row" style="margin-top:12px">
          <!-- Description label -->
          <div>
            <label for="description">Description</label>
          </div>

          <!-- Description text box -->
          <div>
            <textarea
              id="description"
              v-model="form.description"
              rows="8"
              maxlength="2000"
              @blur="v$.description.$touch()"
              style="width:100%"
            ></textarea>
          </div>

          <!-- Description error message -->
          <div v-if="v$.description.$error" class="field-error-text">
            Description is required.
          </div>
        </div>

        <!-- Form buttons -->
        <div class="reply-row" style="margin-top:12px">
          <!-- Submit post -->
          <button class="ghost" type="submit" :disabled="submitting">
            Post
          </button>

          <!-- Cancel and go back -->
          <RouterLink
            :to="`/${role}/topics`"
            class="ghost"
          >
            Cancel
          </RouterLink>
        </div>
      </form>
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard heading -->
        <h2>{{ dashboardTitle }}</h2>

        <!-- Navigation buttons -->
        <div class="stack">
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">
            My Posts
          </RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`" class="btn">
            New Post
          </RouterLink>
          <RouterLink v-if="role === 'mod'" to="/mod/flagged" class="btn">
            Flagged
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged" class="btn">
            Flagged
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users" class="btn">
            Users
          </RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog" class="btn">
            User Activity Log
          </RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Basic Vue tools
import { reactive, ref, computed } from 'vue'

// Page navigation tools
import { useRoute, useRouter, RouterLink } from 'vue-router'

// App data store
import { useDiscussionStore } from '@/stores/discussion'

// Form checking tools
import useVuelidate from '@vuelidate/core'
import { required, maxLength } from '@vuelidate/validators'

// Page info
const route = useRoute()
const router = useRouter()

// Allowed user roles
const allowedRoles = ['user', 'mod', 'admin']

// Get role from page address
const role = computed(() => {
  const seg = (route.params.role ?? '').toLowerCase()
  return allowedRoles.includes(seg) ? seg : 'user'
})

// Sidebar title
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// App data access
const discussion = useDiscussionStore()

// Form text
const form = reactive({
  title: '',
  description: '',
})

// Rules for form fields
const rules = computed(() => ({
  title: { required, maxLength: maxLength(200) },
  description: { required, maxLength: maxLength(2000) },
}))

// Track form errors
const v$ = useVuelidate(rules, form)

// Page state
const submitting = ref(false)
const error = ref(null)

// Create a new post
async function onCreate() {
  // Clear old error
  error.value = null

  // Check form fields
  v$.value.$touch()

  // Stop if form is wrong
  if (v$.value.$invalid) {
    error.value = 'Fix the form errors.'
    return
  }

  submitting.value = true
  try {
    // Save new post
    await discussion.createTopic({
      title: form.title,
      description: form.description,
    })

    // Go back to topics
    router.push(`/${role.value}/topics`)
  } catch {
    // Show save error
    error.value = 'Failed to create post.'
  } finally {
    // Enable button again
    submitting.value = false
  }
}
</script>
