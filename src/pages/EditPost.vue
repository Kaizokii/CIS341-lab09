<template>
  <!-- Page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>Edit Post</h1>

      <!-- Show loading message -->
      <p v-if="loading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="error" style="color:crimson">{{ error }}</p>

      <!-- Edit form -->
      <form v-else @submit.prevent="onSave">
        <!-- Title field -->
        <div class="form-row">
          <!-- Title label -->
          <div>
            <label for="title">Title</label>
          </div>

          <!-- Title input box -->
          <div>
            <input
              id="title"
              v-model="title"
              type="text"
              maxlength="200"
            />
          </div>
        </div>

        <!-- Description field -->
        <div class="form-row" style="margin-top:12px">
          <!-- Description label -->
          <div>
            <label for="description">Description</label>
          </div>

          <!-- Description input box -->
          <div>
            <textarea
              id="description"
              v-model="description"
              rows="8"
              maxlength="2000"
            ></textarea>
          </div>
        </div>

        <!-- Save and cancel buttons -->
        <div class="reply-row" style="margin-top:12px">
          <!-- Save changes -->
          <button class="ghost" type="submit" :disabled="saving">
            Save
          </button>

          <!-- Cancel editing -->
          <RouterLink
            :to="`/${role}/myposts`"
            class="ghost"
          >
            Cancel
          </RouterLink>
        </div>
      </form>
    </section>

    <!-- Side menu -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard title -->
        <h2>{{ dashboardTitle }}</h2>

        <!-- Navigation links -->
        <div class="stack">
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>
          <RouterLink :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink :to="`/${role}/new`" class="btn">New Post</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Page tools
import { ref, computed, onMounted } from 'vue'
// Page navigation
import { useRoute, RouterLink, useRouter } from 'vue-router'
// App data access
import { useDiscussionStore } from '@/stores/discussion'

// Read page info
const route = useRoute()
const router = useRouter()

// Allowed user roles
const allowedRoles = ['user', 'mod', 'admin']

// Get role from page address
const role = computed(() => {
  const seg = (route.params.role ?? '').toLowerCase()
  return allowedRoles.includes(seg) ? seg : 'user'
})

// Sidebar heading
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
      ? 'Moderator Dashboard'
      : 'User Dashboard'
)

// App data store
const discussion = useDiscussionStore()

// Get post ID
const topicId = computed(() => Number(route.params.topicId))

// Form text values
const title = ref('')
const description = ref('')

// Page state flags
const loading = ref(true)
const saving = ref(false)
const error = ref(null)

// Load post data
async function loadTopic() {
  const id = topicId.value

  // Check ID exists
  if (!Number.isFinite(id) || id <= 0) {
    error.value = 'Missing topic id.'
    loading.value = false
    return
  }

  try {
    // Get post data
    await discussion.fetchTopic(id)

    // Check post exists
    if (!discussion.current) {
      error.value = 'Topic not found.'
      return
    }

    // Fill form fields
    title.value = discussion.current.title
    description.value = discussion.current.description
  } catch {
    // Show loading error
    error.value = 'Failed to load topic.'
  } finally {
    // Stop loading message
    loading.value = false
  }
}

// Save edited post
async function onSave() {
  const id = topicId.value

  // Check ID exists
  if (!Number.isFinite(id) || id <= 0) {
    error.value = 'Missing topic id.'
    return
  }

  saving.value = true
  error.value = null

  try {
    // Save updated post
    await discussion.updateTopic(id, {
      title: title.value,
      description: description.value,
    })

    // Go back to posts page
    router.push(`/${role.value}/myposts`)
  } catch {
    // Show save error
    error.value = 'Failed to save changes.'
  } finally {
    // Stop saving state
    saving.value = false
  }
}

// Load page data
onMounted(loadTopic)
</script>
