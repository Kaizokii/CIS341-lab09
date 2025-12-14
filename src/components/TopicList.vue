<template>
  <!-- Section for topics -->
  <section>
    <h2>Topics</h2>

    <!-- List of topics -->
    <ul class="topic-list">
      <li v-for="topic in sortedItems" :key="topicKey(topic)" class="topic-row">
        <!-- Topic title -->
        <span class="topic-title">
          {{ topicTitle(topic) }}
        </span>

        <!-- Buttons and actions -->
        <div class="topic-actions">
          <!-- User can flag topic -->
          <button
            v-if="roleNow === 'user'"
            class="ghost"
            type="button"
            @click="onToggleFlag(topic)"
          >
            {{ topicIsFlagged(topic) ? 'Unflag' : 'Flag' }}
          </button>

          <!-- Mods/admins can delete -->
          <button
            v-if="canDeleteNow"
            class="ghost"
            type="button"
            @click="onDelete(topic)"
          >
            Delete
          </button>

          <!-- Open topic page -->
          <RouterLink :to="openTo(topic)" class="link">
            Open
          </RouterLink>

          <!-- Voting buttons -->
          <VoteGroup
            :topic-id="topicId(topic)"
            :role="roleNow"
            :up="upOf(topic)"
            :down="downOf(topic)"
          />
        </div>
      </li>

      <!-- Message when no topics -->
      <li v-if="sortedItems.length === 0" class="topic-row">
        <span class="topic-title"><em>No topics yet.</em></span>
      </li>
    </ul>
  </section>
</template>

<script setup>
// Used for calculated values
import { computed } from 'vue'
// Used for page links
import { RouterLink } from 'vue-router'
// Voting buttons
import VoteGroup from '@/components/VoteGroup.vue'
// App data store
import { useDiscussionStore } from '@/stores/discussion'

// Send delete action upward
const emit = defineEmits(['delete'])

// Information passed in
const props = defineProps({
  commentsTo: { type: String, required: true },
  role: { type: String, default: 'guest' },
  items: { type: Array, default: () => [] },

  // Optional delete permission
  canDelete: { type: Boolean, default: undefined },
})

// Access shared data
const discussion = useDiscussionStore()

// Allowed role names
const ROLES = ['guest', 'user', 'mod', 'admin']

// Figure out current role
const roleNow = computed(() => {
  const seg = props.role?.toLowerCase?.() ?? 'guest'
  return ROLES.includes(seg) ? seg : 'guest'
})

// Decide if delete shows
const canDeleteNow = computed(() => {
  if (typeof props.canDelete === 'boolean') return props.canDelete
  return roleNow.value === 'mod' || roleNow.value === 'admin'
})

function topicId(t) {
  // Get topic ID number
  const id = Number(t?.id ?? t?.Id)
  return Number.isFinite(id) && id > 0 ? id : 0
}

function topicKey(t) {
  // Unique ID for list
  const id = topicId(t)
  return id || `${t?.title ?? t?.Title ?? 'topic'}-${Math.random()}`
}

function topicTitle(t) {
  // Show topic title
  return t?.title ?? t?.Title ?? `Topic ${topicId(t)}`
}

function topicIsFlagged(t) {
  // Check if flagged
  return Boolean(t?.isFlagged ?? t?.IsFlagged ?? false)
}

function upOf(t) {
  // Number of upvotes
  return Number(t?.up ?? t?.Up ?? 0)
}

function downOf(t) {
  // Number of downvotes
  return Number(t?.down ?? t?.Down ?? 0)
}

function scoreOf(t) {
  // Total vote score
  const score = upOf(t) - downOf(t)
  return Number.isFinite(score) ? score : 0
}

// Sort topics by votes
const sortedItems = computed(() => {
  return [...(props.items ?? [])].sort((a, b) => {
    const sa = scoreOf(a)
    const sb = scoreOf(b)
    if (sb !== sa) return sb - sa
    return topicId(a) - topicId(b)
  })
})

function openTo(topic) {
  // Build topic link
  const id = topicId(topic)
  if (!id) return props.commentsTo
  return `${props.commentsTo}/${id}`
}

async function onToggleFlag(topic) {
  // Flag or unflag topic
  const id = topicId(topic)
  if (!id) return

  try {
    await discussion.toggleFlagTopic(id)
  } catch {
    // Ignore errors
  }
}

function onDelete(topic) {
  // Ask parent to delete
  const id = topicId(topic)
  if (!id) return

  emit('delete', id)
}
</script>
