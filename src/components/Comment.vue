<template>
  <!-- One comment item -->
  <li class="comment-item">
    <!-- Comment text -->
    <div>{{ comment.content }}</div>

    <!-- Author and time -->
    <div class="comment-meta">
      <span>by user {{ comment.authorId }}</span>
      <span>•</span>
      <span>{{ when }}</span>
    </div>

    <!-- Voting and reply -->
    <div class="reply-row">
      <VoteGroup :up="up" :down="down" />
      <button class="ghost">Reply</button>
    </div>
  </li>
</template>

<script setup>
// Used for calculated values
import { computed } from 'vue'
// Voting buttons
import VoteGroup from '@/components/VoteGroup.vue'

// Comment data
const props = defineProps({
  comment: { type: Object, required: true }
})

// Number of upvotes
const up = computed(() =>
  Number(props.comment?.votes?.up ?? props.comment?.up ?? 0)
)

// Number of downvotes
const down = computed(() =>
  Number(props.comment?.votes?.down ?? props.comment?.down ?? 0)
)

// Date and time shown
const when = computed(() => {
  try {
    return props.comment?.createdAt
      ? new Date(props.comment.createdAt).toLocaleString()
      : ''
  } catch {
    return ''
  }
})
</script>
