<template>
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>Topic Details</h1>

      <!-- Loading / error for the single topic -->
      <p v-if="currentLoading">Loading…</p>
      <p v-else-if="currentError" class="error">{{ currentError }}</p>

      <!-- Topic details -->
      <section v-else-if="topic">
        <!-- Section title -->
        <div class="detail-header">
          <h2>{{ topic.title }}</h2>
        </div>

        <!-- Basic details area -->
        <div class="detail-body">
          <p v-if="topic.description">{{ topic.description }}</p>
          <p v-else class="muted">
            As the title says, can i get some of your guys thoughts?
          </p>
        </div>

        <!-- Comments list -->
        <section class="comments-section">
          <!-- Section title -->
          <h3>Comments</h3>

          <!-- Loading / error states for comments -->
          <p v-if="commentsLoading">Loading comments…</p>
          <p v-else-if="commentsError" class="error">{{ commentsError }}</p>

          <!-- List of comments -->
          <ul v-else-if="comments.length > 0" class="comment-list">
            <Comment
              v-for="c in comments"
              :key="c.id"
              :comment="c"
            />
          </ul>

          <!-- Empty state -->
          <p v-else class="muted">
            <em>No comments yet.</em>
          </p>
        </section>
      </section>

      <!-- Fallback if not found -->
      <p v-else>No topic found.</p>
    </section>

    <!-- Navigation sidebar -->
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
import Comment from '@/components/Comment.vue'

defineOptions({ name: 'TopicDetailsPage' })

// Get current route
const route = useRoute()

// Role for sidebar links
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'guest'
})

// Sidebar title based on role
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// Store instance and derived state
const discussion = useDiscussionStore()
const topicId = computed(() => Number(route?.params?.topicId))

// Topic state
const topic          = computed(() => discussion.current)
const currentLoading = computed(() => discussion.currentLoading)
const currentError   = computed(() => discussion.currentError)

// Comments state
const comments        = computed(() => discussion.commentsFor(topicId.value))
const commentsLoading = computed(() => discussion.isCommentsLoading(topicId.value))
const commentsError   = computed(() => discussion.commentsErrFor(topicId.value))

// Fetch topic + comments
const load = async (id) => {
  if (!Number.isFinite(id)) return
  try {
    await Promise.all([
      discussion.fetchTopic(id),
      discussion.fetchCommentsFor(id),
    ])
  } catch {
    /* handled in store state */
  }
}

// Fetch on mount / id change
onMounted(() => load(topicId.value))
watch(topicId, (id) => load(id))
</script>
