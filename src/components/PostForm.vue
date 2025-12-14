<template>
  <!-- Form to create or edit -->
  <form @submit.prevent="onSubmit" class="new-topic-form">
    <!-- Show error message -->
    <p v-if="submitError" class="error-text">
      {{ submitError }}
    </p>

    <div class="form-row">
      <!-- Title text -->
      <label for="title">Title</label>
      <input
        id="title"
        v-model.trim="title"
        type="text"
        placeholder="Title"
        @blur="v$.title.$touch()"
      />
      <!-- Title error messages -->
      <p v-if="v$.title.$error" class="error-text">
        <span v-if="!v$.title.required">Title is required.</span>
        <span v-else-if="!v$.title.maxLength">Title must be 200 characters or less.</span>
      </p>
    </div>

    <div class="form-row">
      <!-- Description text -->
      <label for="body">Description</label>
      <textarea
        id="body"
        v-model.trim="body"
        placeholder="Write your post..."
        rows="4"
        @blur="v$.body.$touch()"
      ></textarea>
      <!-- Description error messages -->
      <p v-if="v$.body.$error" class="error-text">
        <span v-if="!v$.body.required">Description is required.</span>
        <span v-else-if="!v$.body.maxLength">Description must be 2000 characters or less.</span>
      </p>
    </div>

    <!-- Action buttons -->
    <div class="form-actions">
      <!-- Cancel and leave -->
      <button type="button" @click="onCancel">Cancel</button>
      <!-- Save or post -->
      <button type="submit" :disabled="submitting">
        {{ submitting ? (isEdit ? 'Saving...' : 'Posting...') : (isEdit ? 'Save' : 'Post') }}
      </button>
    </div>
  </form>
</template>

<script setup>
// Basic Vue tools
import { computed, ref, watchEffect } from 'vue'
// Page navigation
import { useRouter } from 'vue-router'
// App data actions
import { useDiscussionStore } from '@/stores/discussion'
// Form checking tool
import useVuelidate from '@vuelidate/core'
// Form rules
import { required, maxLength } from '@vuelidate/validators'

// Information passed in
const props = defineProps({
  cancelTo: { type: String, required: true },
  afterTo: { type: String, default: '' },

  // Create or edit mode
  mode: { type: String, default: 'create' },
  topicId: { type: Number, default: null },
  initialTitle: { type: String, default: '' },
  initialContent: { type: String, default: '' },
})

// Used to change pages
const router = useRouter()
// Used to save data
const discussion = useDiscussionStore()

// Title input
const title = ref('')
// Description input
const body = ref('')
// Error text
const submitError = ref('')
// Button loading state
const submitting = ref(false)

// Check if editing
const isEdit = computed(() => props.mode === 'edit')

watchEffect(() => {
  // Fill form when editing
  if (isEdit.value) {
    title.value = props.initialTitle ?? ''
    body.value = props.initialContent ?? ''
  }
})

// Rules for the form
const rules = {
  title: { required, maxLength: maxLength(200) },
  body: { required, maxLength: maxLength(2000) },
}

// Track form errors
const v$ = useVuelidate(rules, { title, body })

function onCancel() {
  // Go back without saving
  router.push(props.cancelTo)
}

async function onSubmit() {
  // Remove old errors
  submitError.value = ''

  // Check form rules
  const ok = await v$.value.$validate()
  if (!ok) {
    submitError.value = 'Please fix the errors before submitting.'
    return
  }

  // Disable button
  submitting.value = true

  try {
    if (isEdit.value) {
      // Make sure topic exists
      if (!props.topicId) {
        submitError.value = 'Missing topic id for edit.'
        return
      }

      // Save changes
      await discussion.updateTopic(props.topicId, {
        title: title.value,
        description: body.value,
      })
    } else {
      // Create new post
      await discussion.createTopic({
        title: title.value,
        description: body.value,
      })
    }

    // Go to next page
    const target = props.afterTo || props.cancelTo
    router.push(target)
  } catch {
    // Show failure message
    submitError.value = isEdit.value
      ? 'Could not update the post. Please try again.'
      : 'Could not create the post. Please try again.'
  } finally {
    // Re-enable button
    submitting.value = false
  }
}
</script>
