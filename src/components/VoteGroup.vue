<template>
  <!-- Vote control group -->
  <div class="vote-group">
    <!-- Upvote button -->
    <button class="ghost" aria-label="Upvote">↑</button>

    <!-- Net score display -->
    <span class="vote-score">{{ score }}</span>

    <!-- Downvote button -->
    <button class="ghost" aria-label="Downvote">↓</button>
  </div>
</template>

<script setup>
// Imports
import { computed } from 'vue'

// Props: incoming up and down vote counts
const props = defineProps({
  up: { type: Number, default: 0 },
  down: { type: Number, default: 0 }
})

// Score: calculate net votes (up - down)
const score = computed(() => props.up - props.down)
</script>
