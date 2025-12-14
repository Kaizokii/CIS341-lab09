<template>
  <!-- List of comments -->
  <ul class="comment-list">
    <!-- Show each comment -->
    <CommentItem
      v-for="comment in items"
      :key="comment.id"
      :comment="comment"
    />

    <!-- Message when empty -->
    <li v-if="items.length === 0" class="comment-item">
      <em>No comments yet.</em>
    </li>
  </ul>
</template>

<script setup>
// Single comment display
import CommentItem from './CommentItem.vue'

// Comments passed in
defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>
