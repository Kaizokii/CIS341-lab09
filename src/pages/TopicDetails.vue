<template>
  <!-- Page layout -->
  <main class="layout">
    <section class="panel">
      <!-- Page title -->
      <h1>Topic Details</h1>

      <!-- Show loading message -->
      <p v-if="currentLoading">Loading…</p>

      <!-- Show error message -->
      <p v-else-if="currentError">{{ currentError }}</p>

      <!-- Show topic details -->
      <section v-else-if="topic">
        <!-- Topic title -->
        <div class="detail-header">
          <h2>{{ topic.title }}</h2>
        </div>

        <!-- Topic description -->
        <div class="detail-body">
          <p v-if="topic.description">{{ topic.description }}</p>
          <p v-else class="muted">No description for this topic.</p>
        </div>

        <!-- Reply box area -->
        <section v-if="canComment">
          <h3>Reply</h3>

          <!-- Reply error message -->
          <p v-if="postError" style="color:crimson">{{ postError }}</p>

          <!-- New comment box -->
          <textarea
            v-model="newComment"
            class="reply-box"
            rows="8"
            maxlength="2000"
            placeholder="Write a comment…"
          ></textarea>

          <!-- Post button -->
          <div class="reply-row">
            <button
              class="ghost"
              type="button"
              :disabled="postDisabled"
              @click="onPostTopLevel"
            >
              Post
            </button>
          </div>
        </section>

        <!-- Message for guests -->
        <section v-else>
          <p class="muted">Log in as a user to reply.</p>
        </section>

        <!-- Comments area -->
        <section>
          <h3>Comments</h3>

          <!-- Loading comments -->
          <p v-if="commentsLoading">Loading comments…</p>

          <!-- Comments error -->
          <p v-else-if="commentsError">{{ commentsError }}</p>

          <!-- Comments list -->
          <ul v-else class="comment-list">
            <li v-for="c in topLevelComments" :key="c.id" class="comment-item">
              <!-- Comment text -->
              <div>{{ c.content }}</div>

              <!-- Who and when -->
              <div class="comment-meta">
                <span v-if="c.authorName">by {{ c.authorName }}</span>
                <span v-else>by user {{ c.authorId }}</span>
                <span>•</span>
                <span>{{ formatDate(c.createdAt) }}</span>
              </div>

              <!-- Vote and reply row -->
              <div class="reply-row">
                <!-- Upvote button -->
                <button class="ghost" aria-label="Upvote">↑</button>

                <!-- Vote total -->
                <span class="vote-score">{{ scoreOf(c) }}</span>

                <!-- Downvote button -->
                <button class="ghost" aria-label="Downvote">↓</button>

                <!-- Reply button -->
                <button
                  v-if="canComment"
                  class="ghost"
                  type="button"
                  @click="openReply(c.id)"
                >
                  Reply
                </button>
              </div>

              <!-- Reply input area -->
              <section v-if="replyingToId === c.id">
                <!-- Reply error message -->
                <p v-if="replyError" style="color:crimson">{{ replyError }}</p>

                <!-- Reply text box -->
                <textarea
                  v-model="replyText"
                  class="reply-box"
                  rows="4"
                  maxlength="2000"
                  placeholder="Write a reply…"
                ></textarea>

                <!-- Reply buttons -->
                <div class="reply-row">
                  <!-- Post reply -->
                  <button
                    class="ghost"
                    type="button"
                    :disabled="replyDisabled"
                    @click="postReply(c.id)"
                  >
                    Post
                  </button>

                  <!-- Cancel reply -->
                  <button
                    class="ghost"
                    type="button"
                    @click="cancelReply"
                  >
                    Cancel
                  </button>
                </div>
              </section>

              <!-- Replies list -->
              <ul v-if="repliesFor(c.id).length" class="comment-list">
                <li v-for="r in repliesFor(c.id)" :key="r.id" class="comment-item">
                  <!-- Reply text -->
                  <div>{{ r.content }}</div>

                  <!-- Who and when -->
                  <div class="comment-meta">
                    <span v-if="r.authorName">by {{ r.authorName }}</span>
                    <span v-else>by user {{ r.authorId }}</span>
                    <span>•</span>
                    <span>{{ formatDate(r.createdAt) }}</span>
                  </div>

                  <!-- Vote row -->
                  <div class="reply-row">
                    <button class="ghost" aria-label="Upvote">↑</button>
                    <span class="vote-score">{{ scoreOf(r) }}</span>
                    <button class="ghost" aria-label="Downvote">↓</button>
                  </div>
                </li>
              </ul>
            </li>

            <!-- Message when empty -->
            <li v-if="comments.length === 0" class="comment-item">
              <em>No comments yet.</em>
            </li>
          </ul>
        </section>
      </section>

      <!-- Message when missing -->
      <p v-else>Topic not found.</p>
    </section>

    <!-- Side navigation -->
    <aside class="sidebar">
      <div class="panel">
        <!-- Dashboard heading -->
        <h2>{{ dashboardTitle }}</h2>

        <!-- Navigation buttons -->
        <div class="stack">
          <RouterLink :to="`/${role}/topics`" class="btn">Topics</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/myposts`" class="btn">My Posts</RouterLink>
          <RouterLink v-if="role !== 'guest'" :to="`/${role}/new`" class="btn">New Post</RouterLink>
          <RouterLink v-if="role === 'mod'" to="/mod/flagged" class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/flagged" class="btn">Flagged</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/users" class="btn">Users</RouterLink>
          <RouterLink v-if="role === 'admin'" to="/admin/userlog" class="btn">User Activity Log</RouterLink>
          <RouterLink to="/" class="btn">Log out</RouterLink>
        </div>
      </div>
    </aside>
  </main>
</template>

<script setup>
// Page tools
import { computed, onMounted, ref, watch } from 'vue'
// Page links and route info
import { useRoute, RouterLink } from 'vue-router'
// App data store
import { useDiscussionStore } from '@/stores/discussion'

// Current page info
const route = useRoute()

// Figure out user role
const allowedRoles = ['guest', 'user', 'mod', 'admin']
const role = computed(() => {
  const seg = (route.params.role ?? route.path.split('/')[1] ?? 'guest').toLowerCase()
  return allowedRoles.includes(seg) ? seg : 'guest'
})

// Sidebar title text
const dashboardTitle = computed(() =>
  role.value === 'admin' ? 'Admin Dashboard'
  : role.value === 'mod' ? 'Moderator Dashboard'
  : 'User Dashboard'
)

// App data access
const discussion = useDiscussionStore()

// Topic ID from page address
const topicId = computed(() => Number(route.params.topicId))

// Topic display info
const topic = computed(() => discussion.current)
const currentLoading = computed(() => discussion.currentLoading)
const currentError = computed(() => discussion.currentError)

// Comments display info
const comments = computed(() => discussion.commentsFor(topicId.value))
const commentsLoading = computed(() => discussion.isCommentsLoading(topicId.value))
const commentsError = computed(() => discussion.commentsErrFor(topicId.value))

// New comment text
const newComment = ref('')
// New comment error
const postError = ref(null)
// New comment loading
const posting = ref(false)

// Reply box state
const replyingToId = ref(null)
// Reply text
const replyText = ref('')
// Reply error
const replyError = ref(null)
// Reply loading
const replying = ref(false)

// Max comment length
const maxLen = 2000

// Guests cannot comment
const canComment = computed(() => role.value !== 'guest')

// Disable post button
const postDisabled = computed(() => {
  const text = newComment.value.trim()
  if (posting.value) return true
  if (!text) return true
  if (text.length > maxLen) return true
  return false
})

// Disable reply button
const replyDisabled = computed(() => {
  const text = replyText.value.trim()
  if (replying.value) return true
  if (!text) return true
  if (text.length > maxLen) return true
  return false
})

// Group replies under parents
const repliesByParentId = computed(() => {
  const map = new Map()
  for (const c of comments.value || []) {
    const pid = c?.parentCommentId ?? null
    if (pid == null) continue
    if (!map.has(pid)) map.set(pid, [])
    map.get(pid).push(c)
  }
  return map
})

// Only top comments
const topLevelComments = computed(() => {
  return (comments.value || []).filter((c) => (c?.parentCommentId ?? null) == null)
})

// Find replies for comment
function repliesFor(parentId) {
  const list = repliesByParentId.value.get(parentId) || []
  return [...list].sort((a, b) => Number(a?.id) - Number(b?.id))
}

// Load topic and comments
function load(id) {
  if (!Number.isFinite(id) || id <= 0) return
  discussion.fetchTopic(id)
  discussion.fetchCommentsFor(id, true)
  postError.value = null
  replyError.value = null
  cancelReply()
}

// Load when page opens
onMounted(() => load(topicId.value))

// Reload when topic changes
watch(topicId, (id) => load(id))

// Post a new comment
async function onPostTopLevel() {
  if (!canComment.value) return

  const id = Number(topicId.value)
  if (!Number.isFinite(id) || id <= 0) return

  const text = newComment.value.trim()
  postError.value = null

  if (!text) {
    postError.value = 'Please type a comment first.'
    return
  }

  posting.value = true
  try {
    await discussion.createComment(id, text, null)
    newComment.value = ''
    await discussion.fetchCommentsFor(id, true)
  } catch (e) {
    postError.value = e?.message || 'Failed to post comment.'
  } finally {
    posting.value = false
  }
}

// Show reply box
function openReply(commentId) {
  if (!canComment.value) return
  replyingToId.value = Number(commentId)
  replyText.value = ''
  replyError.value = null
}

// Hide reply box
function cancelReply() {
  replyingToId.value = null
  replyText.value = ''
  replyError.value = null
}

// Post a reply comment
async function postReply(parentId) {
  if (!canComment.value) return

  const id = Number(topicId.value)
  if (!Number.isFinite(id) || id <= 0) return

  const pid = Number(parentId)
  if (!Number.isFinite(pid) || pid <= 0) return

  const text = replyText.value.trim()
  replyError.value = null

  if (!text) {
    replyError.value = 'Please type a reply first.'
    return
  }

  replying.value = true
  try {
    await discussion.createComment(id, text, pid)
    cancelReply()
    await discussion.fetchCommentsFor(id, true)
  } catch (e) {
    replyError.value = e?.message || 'Failed to post reply.'
  } finally {
    replying.value = false
  }
}

// Show readable date
function formatDate(iso) {
  try {
    return iso ? new Date(iso).toLocaleString() : ''
  } catch {
    return ''
  }
}

// Calculate vote total
function scoreOf(c) {
  const up = Number(c?.up ?? 0)
  const down = Number(c?.down ?? 0)
  const score = up - down
  return Number.isFinite(score) ? score : 0
}
</script>
