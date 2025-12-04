<template>
  <main class="layout">
    <section class="panel">

      <!-- Page title -->
      <h1>Topic Details</h1>

      <!-- Loading / error for the single topic -->
      <p v-if="currentLoading">Loading…</p>
      <p v-else-if="currentError">{{ currentError }}</p>

      <!-- Topic details -->
      <section v-else-if="topic">
        <!-- Topic title -->
        <div class="detail-header">
          <h2>{{ topic.title }}</h2>
        </div>

        <!-- Topic body -->
        <div class="detail-body">
          <p v-if="topic.description">{{ topic.description }}</p>
          <p v-else class="muted">No description for this topic.</p>
        </div>

        <!-- Comments list (for this topic) -->
        <section>
          <!-- Comments title -->
          <h3>Comments</h3>

          <!-- Loading / error states for comments -->
          <p v-if="commentsLoading">Loading comments…</p>
          <p v-else-if="commentsError">{{ commentsError }}</p>

          <!-- List of comments -->
          <ul v-else class="comment-list">
            <li v-for="c in comments" :key="c.id" class="comment-item">
              <div>{{ c.content }}</div>
              <div class="comment-meta">
                <span>by user {{ c.authorId }}</span>
                <span>•</span>
                <span>{{ formatDate(c.createdAt) }}</span>
              </div>
              <div class="reply-row">
                <button class="ghost" aria-label="Upvote">↑</button>
                <span class="vote-score">{{ scoreOf(c) }}</span>
                <button class="ghost" aria-label="Downvote">↓</button>
                <button class="ghost">Reply</button>
              </div>
            </li>
            <li v-if="comments.length === 0" class="comment-item">
              <em>No comments yet.</em>
            </li>
          </ul>
        </section>
      </section>

      <!-- Fallback if not found -->
      <p v-else>Topic not found.</p>
    </section>

    <!-- Right sidebar actions (role-specific nav + dynamic title) -->
    <aside class="sidebar">
      <div class="panel">
        <h2>{{ dashboardTitle }}</h2>
        <div class="stack">
          <RouterLink :to="`/${role}/topics`"  class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`"     class="btn">New Post</RouterLink>
          <RouterLink v-if="role === 'mod'"   to="/mod/flagged"         class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged"       class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users"         class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog"       class="btn">User Activity Log</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Imports
import { computed, onMounted, watch } from 'vue'
import { useRoute, RouterLink } from 'vue-router'
import { useDiscussionStore } from '@/stores/discussion'

// Current route
const route = useRoute()

// Role for sidebar links
const role = computed(() => (route.params.role ?? route.path.split('/')[1]) || 'guest')

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin' ? 'Admin Dashboard'
  : role.value === 'mod' ? 'Moderator Dashboard'
  : 'User Dashboard'
)

// Store instance and topic id
const discussion = useDiscussionStore()
const topicId = computed(() => Number(route.params.topicId))

// Topic state
const topic          = computed(() => discussion.current)
const currentLoading = computed(() => discussion.currentLoading)
const currentError   = computed(() => discussion.currentError)

// Comments state
const comments        = computed(() => discussion.commentsFor(topicId.value))
const commentsLoading = computed(() => discussion.isCommentsLoading(topicId.value))
const commentsError   = computed(() => discussion.commentsErrFor(topicId.value))

// Fetch topic and comments
function load(id) {
  if (!Number.isFinite(id)) return
  discussion.fetchTopic(id)
  discussion.fetchCommentsFor(id)
}

// Fetch on mount / id change
onMounted(() => load(topicId.value))
watch(topicId, (id) => load(id))

// Format date
function formatDate(iso) {
  try {
    return iso ? new Date(iso).toLocaleString() : ''
  } catch {
    return ''
  }
}

// Comment score
function scoreOf(c) {
  const up   = Number(c?.votes?.up   ?? c?.up   ?? 0)
  const down = Number(c?.votes?.down ?? c?.down ?? 0)
  const score = up - down
  return Number.isFinite(score) ? score : 0
}
</script>
