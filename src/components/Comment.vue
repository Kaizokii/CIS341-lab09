<template>
  <!-- Single comment item -->
  <li class="comment-item">
    <!-- Comment text -->
    <div>{{ comment.content }}</div>

    <!-- Comment meta -->
    <div class="comment-meta">
      <span>by user {{ comment.authorId }}</span>
      <span>•</span>
      <span>{{ when }}</span>
    </div>

    <!-- Reply and votes -->
    <div class="reply-row">
      <VoteGroup :up="up" :down="down" />
      <button class="ghost">Reply</button>
    </div>
  </li>
</template>

<script setup>
// Imports
import { computed } from 'vue'
import VoteGroup from '@/components/VoteGroup.vue'

// Props
const props = defineProps({
  comment: { type: Object, required: true }
})

// Votes
const up = computed(() =>Number(props.comment?.votes?.up ?? props.comment?.up ?? 0))
const down = computed(() =>Number(props.comment?.votes?.down ?? props.comment?.down ?? 0))

// Date label
const when = computed(() =>{
  try {
    return props.comment?.createdAt ? new Date(props.comment.createdAt).toLocaleString() : ''
  } catch {
    return ''
  }
})
</script>
