<template>
  <!-- Voting buttons area -->
  <div class="vote-group">
    <!-- Upvote button -->
    <button
      class="ghost"
      type="button"
      aria-label="Upvote"
      :disabled="!canVote"
      :class="{ active: myVote === 1 }"
      @click="onUp"
    >
      ↑
    </button>

    <!-- Total vote score -->
    <span class="vote-score">{{ score }}</span>

    <!-- Downvote button -->
    <button
      class="ghost"
      type="button"
      aria-label="Downvote"
      :disabled="!canVote"
      :class="{ active: myVote === -1 }"
      @click="onDown"
    >
      ↓
    </button>
  </div>
</template>

<script setup>
// Used for calculated values
import { computed } from 'vue'
// App voting actions
import { useDiscussionStore } from '@/stores/discussion'

// Information passed in
const props = defineProps({
  topicId: { type: Number, required: true },
  role: { type: String, default: 'guest' },
  up: { type: Number, default: 0 },
  down: { type: Number, default: 0 },
})

// Access shared app data
const discussion = useDiscussionStore()

// Only logged-in users vote
const canVote = computed(() => (props.role ?? 'guest') !== 'guest')

// Show upvotes minus downvotes
const score = computed(() => Number(props.up) - Number(props.down))

// Remember user's vote
const myVote = computed(() => discussion.userVoteFor(props.topicId))

async function onUp() {
  // Stop guests voting
  if (!canVote.value) return
  try {
    // Add upvote
    await discussion.voteTopic(props.topicId, true)
  } catch {
    // Errors handled elsewhere
  }
}

async function onDown() {
  // Stop guests voting
  if (!canVote.value) return
  try {
    // Add downvote
    await discussion.voteTopic(props.topicId, false)
  } catch {
    // Errors handled elsewhere
  }
}
</script>
