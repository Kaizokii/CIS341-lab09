<template>
  <!-- Comment list wrapper -->
  <ul class="comment-list">
    <!-- Single comment item -->
    <CommentItem
      v-for="comment in items"
      :key="comment.id"
      :comment="comment"
    />

    <!-- Empty state when there are no comments -->
    <li v-if="items.length === 0" class="comment-item">
      <em>No comments yet.</em>
    </li>
  </ul>
</template>

<script setup>
// Imports
import CommentItem from './CommentItem.vue'

// Props
defineProps({
  items: {
    type: Array,
    default: () => []
  }
})
</script>
