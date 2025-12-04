<template>
  <section>
    <!-- Section title -->
    <h2>Topics</h2>

    <!-- List of topics styled like My Posts -->
    <ul class="topic-list">
      <li
        v-for="topic in sortedItems"
        :key="topic.id"
        class="topic-row"
      >
        <!-- Title -->
        <span class="topic-title">
          {{ topic.title ?? `Topic ${topic.id}` }}
        </span>

        <!-- Right-side actions -->
        <div class="topic-actions">
          <!-- Role-specific actions -->
          <button v-if="roleNow === 'user'" class="ghost">Flag</button>
          <button
            v-else-if="roleNow === 'mod' || roleNow === 'admin'"
            class="ghost"
          >
            Delete
          </button>

          <!-- Open link -->
          <RouterLink
            :to="`${commentsTo}/${topic.id}`"
            class="link"
          >
            Open
          </RouterLink>

          <!-- Votes with score (↑ N ↓) -->
          <VoteGroup :up="upOf(topic)" :down="downOf(topic)" />
        </div>
      </li>

      <!-- Empty state -->
      <li v-if="sortedItems.length === 0" class="topic-row">
        <span class="topic-title">
          <em>No topics yet.</em>
        </span>
      </li>
    </ul>
  </section>
</template>

<script setup>
// Imports
import { computed } from 'vue'
import { RouterLink } from 'vue-router'
import VoteGroup from '@/components/VoteGroup.vue'

// Props
const props = defineProps({
  commentsTo: { type: String, required: true },
  role: { type: String, default: 'guest' },
  items: { type: Array, default: () =>[] },
})

// Allowed roles
const ROLES = ['guest', 'user', 'mod', 'admin']

// Normalized role
const roleNow = computed(() =>{
  const seg = props.role?.toLowerCase?.() ?? 'guest'
  return ROLES.includes(seg) ? seg : 'guest'
})

// Score helper
function scoreOf(t) {
  const up = Number(t?.votes?.up ?? t?.up ?? t?.likes ?? 0)
  const down = Number(t?.votes?.down ?? t?.down ?? t?.dislikes ?? 0)
  const score = up - down
  return Number.isFinite(score) ? score : Number(t?.score ?? 0) || 0
}

// Up/down helpers for VoteGroup
function upOf(t) {
  return Number(t?.votes?.up ?? t?.up ?? t?.likes ?? 0)
}
function downOf(t) {
  return Number(t?.votes?.down ?? t?.down ?? t?.dislikes ?? 0)
}

// Sort by score (desc), then by id (asc)
const sortedItems = computed(() => {
  return [...(props.items ?? [])].sort((a, b) => {
    const sa = scoreOf(a)
    const sb = scoreOf(b)
    if (sb !== sa) return sb - sa
    return (a?.id ?? 0) - (b?.id ?? 0)
  })
})
</script>
