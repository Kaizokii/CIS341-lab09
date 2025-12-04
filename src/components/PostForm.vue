<template>
  <!-- Post form -->
  <form @submit.prevent="onPost">
    <div>
      <!-- Title input -->
      <input
        v-model="title"
        placeholder="Title"
        required
      />
    </div>

    <div>
      <!-- Post content -->
      <textarea
        v-model="body"
        placeholder="Write your post..."
        rows="4"
        required
      ></textarea>
    </div>

    <div>
      <!-- Cancel button -->
      <button type="button" @click="onCancel">Cancel</button>
      <!-- Submit button -->
      <button type="submit">Post</button>
    </div>

    <!-- Simple error message -->
    <p v-if="submitError" class="error-text">
      {{ submitError }}
    </p>
  </form>
</template>

<script setup>
// Imports
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useDiscussionStore } from '@/stores/discussion'

// Props for navigation targets
const props = defineProps({
  cancelTo: { type: String, required: true },
  afterTo: { type: String, default: '' },
})

// Router instance
const router = useRouter()

// Store instance
const discussion = useDiscussionStore()

// Form data
const title = ref('')
const body = ref('')
const submitError = ref('')

// Cancel action
function onCancel() {
  router.push(props.cancelTo)
}

// Post action
async function onPost() {
  submitError.value = ''

  try {
    await discussion.createTopic({
      title: title.value,
      description: body.value,
    })

    // After successful create, go to afterTo or cancelTo
    const target = props.afterTo || props.cancelTo
    router.push(target)
  } catch {
    submitError.value = 'Could not create the post. Please try again.'
  }
}
</script>
