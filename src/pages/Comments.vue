<template>
  <!-- Main page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page heading -->
      <h1>Topic Details</h1>

      <!-- Show loading message -->
      <p v-if="currentLoading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="currentError" class="error">{{ currentError }}</p>

      <!-- Show topic content -->
      <section v-else-if="topic">
        <!-- Topic title -->
        <div class="detail-header">
          <h2>{{ topic.title }}</h2>
        </div>

        <!-- Topic description -->
        <div class="detail-body">
          <p v-if="topic.description">{{ topic.description }}</p>
          <p v-else class="muted">
            As the title says, can i get some of your guys thoughts?
          </p>
        </div>

        <!-- Comments area -->
        <section class="comments-section">
          <!-- Comments heading -->
          <h3>Comments</h3>

          <!-- Loading comments -->
          <p v-if="commentsLoading">Loading comments…</p>

          <!-- Comments error -->
          <p v-else-if="commentsError" class="error">{{ commentsError }}</p>

          <!-- List of comments -->
          <ul v-else-if="comments.length > 0" class="comment-list">
            <Comment
              v-for="c in comments"
              :key="c.id"
              :comment="c"
            />
          </ul>

          <!-- No comments message -->
          <p v-else class="muted">
            <em>No comments yet.</em>
          </p>
        </section>
      </section>

      <!-- Topic not found -->
      <p v-else>No topic found.</p>
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard title -->
        <h2>{{ dashboardTitle }}</h2>

        <!-- Navigation buttons -->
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
// Page helpers
import { computed, onMounted, watch } from 'vue'
// Page routing tools
import { useRoute, RouterLink } from 'vue-router'
// App data store
import { useDiscussionStore } from '@/stores/discussion'
// Single comment display
import Comment from '@/components/Comment.vue'

// Page name
defineOptions({ name: 'TopicDetailsPage' })

// Current page info
const route = useRoute()

// Figure out user role
const allowed = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route?.params?.role ?? route?.path?.split?.('/')[1] ?? '').toLowerCase()
  return allowed.includes(seg) ? seg : 'guest'
})

// Sidebar title text
const dashboardTitle = computed(() =>
  role.value === 'admin'
    ? 'Admin Dashboard'
    : role.value === 'mod'
    ? 'Moderator Dashboard'
    : 'User Dashboard'
)

// App data access
const discussion = useDiscussionStore()

// Topic ID from URL
const topicId = computed(() => Number(route?.params?.topicId))

// Topic display data
const topic          = computed(() => discussion.current)
const currentLoading = computed(() => discussion.currentLoading)
const currentError   = computed(() => discussion.currentError)

// Comment display data
const comments        = computed(() => discussion.commentsFor(topicId.value))
const commentsLoading = computed(() => discussion.isCommentsLoading(topicId.value))
const commentsError   = computed(() => discussion.commentsErrFor(topicId.value))

// Load topic and comments
const load = async (id) => {
  if (!Number.isFinite(id)) return
  try {
    await Promise.all([
      discussion.fetchTopic(id),
      discussion.fetchCommentsFor(id),
    ])
  } catch {
    // Errors handled elsewhere
  }
}

// Load when page opens
onMounted(() => load(topicId.value))

// Reload if topic changes
watch(topicId, (id) => load(id))
</script>
