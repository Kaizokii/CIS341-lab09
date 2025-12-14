import { defineStore } from 'pinia'
import { http } from '@/lib/http'

// Make topic fields consistent
function normalizeTopic(raw) {
  // Stop if not an object
  if (!raw || typeof raw !== 'object') return null

  // Read and check id
  const id = Number(raw.id ?? raw.Id)
  if (!Number.isFinite(id) || id <= 0) return null

  // Build a clean topic object
  return {
    id,
    title: raw.title ?? raw.Title ?? '',
    description: raw.description ?? raw.Description ?? '',
    createdAt: raw.createdAt ?? raw.CreatedAt ?? null,
    updatedAt: raw.updatedAt ?? raw.UpdatedAt ?? null,

    authorId: raw.authorId ?? raw.AuthorId ?? '',
    authorName: raw.authorName ?? raw.AuthorName ?? null,

    up: Number(raw.up ?? raw.Up ?? 0),
    down: Number(raw.down ?? raw.Down ?? 0),

    isFlagged: Boolean(raw.isFlagged ?? raw.IsFlagged ?? false),
    flaggedByUserId: raw.flaggedByUserId ?? raw.FlaggedByUserId ?? null,
    flaggedAt: raw.flaggedAt ?? raw.FlaggedAt ?? null,
  }
}

// Clean a list of topics
function normalizeTopicList(data) {
  // Return empty if not list
  if (!Array.isArray(data)) return []
  return data.map(normalizeTopic).filter(Boolean)
}

// Swap updated topic in list
function replaceInList(list, topicId, updated) {
  // Stop if not a list
  if (!Array.isArray(list)) return list

  // Find topic position
  const idx = list.findIndex((t) => Number(t?.id) === Number(topicId))
  if (idx === -1) return list

  // Copy list and replace
  const copy = [...list]
  copy[idx] = { ...copy[idx], ...updated }
  return copy
}

// Make comment fields consistent
function normalizeComment(raw) {
  // Stop if not an object
  if (!raw || typeof raw !== 'object') return null

  // Read and check id
  const id = Number(raw.id ?? raw.Id)
  if (!Number.isFinite(id) || id <= 0) return null

  // Read and check topic id
  const topicId = Number(raw.topicId ?? raw.TopicId)
  if (!Number.isFinite(topicId) || topicId <= 0) return null

  // Read parent comment id
  const parentCommentIdRaw = raw.parentCommentId ?? raw.ParentCommentId
  const parentCommentId =
    parentCommentIdRaw == null ? null : Number(parentCommentIdRaw)

  // Build a clean comment object
  return {
    id,
    topicId,
    parentCommentId: Number.isFinite(parentCommentId) && parentCommentId > 0 ? parentCommentId : null,
    authorId: raw.authorId ?? raw.AuthorId ?? '',
    authorName: raw.authorName ?? raw.AuthorName ?? null,
    content: raw.content ?? raw.Content ?? '',
    createdAt: raw.createdAt ?? raw.CreatedAt ?? null,
    up: Number(raw.up ?? raw.Up ?? 0),
    down: Number(raw.down ?? raw.Down ?? 0),
  }
}

// Clean a list of comments
function normalizeCommentList(data) {
  // Return empty if not list
  if (!Array.isArray(data)) return []
  return data.map(normalizeComment).filter(Boolean)
}

export const useDiscussionStore = defineStore('discussion', {
  state: () => ({
    // All topics list
    topics: [],
    // Only my topics list
    myTopics: [],
    // Flagged topics list
    flaggedTopics: [],

    // Topics loading state
    loading: false,
    // Topics error message
    error: null,
    // Last load time
    lastFetched: null,

    // Current open topic
    current: null,
    // Current topic loading
    currentLoading: false,
    // Current topic error
    currentError: null,

    // Comments grouped by topic
    commentsByTopic: {},
    // Comments loading by topic
    commentsLoading: {},
    // Comments error by topic
    commentsError: {},

    // User votes by topic
    userVotesByTopic: {},
  }),

  getters: {
    // Total topics number
    count: (s) => (s.topics || []).length,

    // Find topic in list
    topicById: (s) => (id) =>
      (s.topics || []).find((t) => Number(t?.id) === Number(id)),

    // Comments for one topic
    commentsFor: (s) => (topicId) =>
      s.commentsByTopic?.[Number(topicId)] ?? [],

    // Check comments loading
    isCommentsLoading: (s) => (topicId) =>
      Boolean(s.commentsLoading?.[Number(topicId)]),

    // Read comments error
    commentsErrFor: (s) => (topicId) =>
      s.commentsError?.[Number(topicId)] ?? null,

    // Read my vote value
    userVoteFor: (s) => (topicId) =>
      s.userVotesByTopic?.[Number(topicId)] ?? 0,
  },

  actions: {
    async fetchTopics(force = false) {
      // Skip if already loaded
      if (!force && this.topics.length > 0 && !this.error) return

      // Start loading state
      this.loading = true
      this.error = null

      try {
        // Get topics from server
        const { data } = await http.get('/topics')
        this.topics = normalizeTopicList(data)
        this.lastFetched = new Date().toISOString()
      } catch {
        // Save topics error
        this.error = 'Failed to load topics.'
        this.topics = []
      } finally {
        // Stop loading state
        this.loading = false
      }
    },

    async fetchMyTopics(force = false) {
      // Skip if already loaded
      if (!force && this.myTopics.length > 0 && !this.error) return

      // Start loading state
      this.loading = true
      this.error = null

      try {
        // Get my topics from server
        const { data } = await http.get('/topics/mine')
        this.myTopics = normalizeTopicList(data)
      } catch {
        // Save my topics error
        this.error = 'Failed to load your posts.'
        this.myTopics = []
      } finally {
        // Stop loading state
        this.loading = false
      }
    },

    async fetchFlaggedTopics(force = false) {
      // Skip if already loaded
      if (!force && this.flaggedTopics.length > 0 && !this.error) return

      // Start loading state
      this.loading = true
      this.error = null

      try {
        // Get flagged topics from server
        const { data } = await http.get('/topics/flagged')
        this.flaggedTopics = normalizeTopicList(data)
      } catch {
        // Save flagged error
        this.error = 'Failed to load flagged posts.'
        this.flaggedTopics = []
      } finally {
        // Stop loading state
        this.loading = false
      }
    },

    async fetchTopic(id) {
      const topicId = Number(id)

      // Stop for bad id
      if (!Number.isFinite(topicId) || topicId <= 0) {
        this.current = null
        this.currentError = 'Invalid topic id.'
        return
      }

      // Use topic if cached
      const cached = this.topicById(topicId)
      if (cached) {
        this.current = cached
        this.currentError = null
        return
      }

      // Start topic loading
      this.currentLoading = true
      this.currentError = null

      try {
        // Get one topic from server
        const { data } = await http.get(`/topics/${topicId}`)
        const t = normalizeTopic(data)
        this.current = t
        if (!t) this.currentError = 'Topic does not exist.'
      } catch {
        // Show not found error
        this.current = null
        this.currentError = 'Topic does not exist.'
      } finally {
        // Stop topic loading
        this.currentLoading = false
      }
    },

    async fetchCommentsFor(topicId, force = false) {
      const id = Number(topicId)

      // Stop for bad id
      if (!Number.isFinite(id) || id <= 0) return

      // Skip if already loaded
      if (!force && this.commentsByTopic[id] && !this.commentsError[id]) return

      // Start comments loading
      this.commentsLoading[id] = true
      this.commentsError[id] = null

      try {
        // Get comments from server
        const { data } = await http.get('/comments', { params: { topicId: id } })
        this.commentsByTopic[id] = normalizeCommentList(data)
      } catch {
        // Save comments error
        this.commentsError[id] = 'Failed to load comments.'
        this.commentsByTopic[id] = []
      } finally {
        // Stop comments loading
        this.commentsLoading[id] = false
      }
    },

    async createComment(topicId, content, parentCommentId = null) {
      const id = Number(topicId)

      // Stop for bad topic id
      if (!Number.isFinite(id) || id <= 0) throw new Error('Invalid topic id.')

      // Clean and check comment
      const body = String(content ?? '').trim()
      if (!body) throw new Error('Comment is required.')
      if (body.length > 2000) throw new Error('Comment must be 2000 characters or less.')

      // Build comment request
      const payload = {
        topicId: id,
        content: body,
        parentCommentId,
      }

      // Send comment to server
      const { data } = await http.post('/comments', payload)

      // Clean returned comment
      const created = normalizeComment(data)
      if (!created) throw new Error('Invalid comment returned from server.')

      // Add comment to cache
      const existing = Array.isArray(this.commentsByTopic[id]) ? this.commentsByTopic[id] : []
      const exists = existing.some((c) => Number(c?.id) === Number(created.id))
      this.commentsByTopic[id] = exists ? existing : [...existing, created]

      return created
    },

    async createTopic(payload) {
      // Send new topic to server
      const { data } = await http.post('/topics', {
        title: payload.title,
        description: payload.description,
      })

      // Clean returned topic
      const topic = normalizeTopic(data)
      if (!topic) throw new Error('Invalid topic returned from server.')

      // Add topic to lists
      this.topics = Array.isArray(this.topics) ? this.topics : []
      this.myTopics = Array.isArray(this.myTopics) ? this.myTopics : []
      this.topics.push(topic)
      this.myTopics.push(topic)

      return topic
    },

    async updateTopic(id, payload) {
      const topicId = Number(id)

      // Stop for bad topic id
      if (!Number.isFinite(topicId) || topicId <= 0) throw new Error('Invalid topic id.')

      // Send update to server
      const { data } = await http.put(`/topics/${topicId}`, {
        title: payload.title,
        description: payload.description,
      })

      // Clean returned topic
      const topic = normalizeTopic(data)
      if (!topic) throw new Error('Invalid topic returned from server.')

      // Update topic in lists
      this.topics = replaceInList(this.topics, topicId, topic)
      this.myTopics = replaceInList(this.myTopics, topicId, topic)
      this.flaggedTopics = replaceInList(this.flaggedTopics, topicId, topic)

      // Update open topic too
      if (this.current && Number(this.current.id) === topicId) {
        this.current = { ...this.current, ...topic }
      }

      return topic
    },

    async deleteTopic(id) {
      const topicId = Number(id)

      // Stop for bad topic id
      if (!Number.isFinite(topicId) || topicId <= 0) return

      // Send delete to server
      this.error = null
      await http.delete(`/topics/${topicId}`)

      // Remove topic from lists
      const keep = (t) => Number(t?.id) !== topicId
      this.topics = (this.topics || []).filter(keep)
      this.myTopics = (this.myTopics || []).filter(keep)
      this.flaggedTopics = (this.flaggedTopics || []).filter(keep)

      // Clear open topic
      if (this.current && Number(this.current.id) === topicId) {
        this.current = null
      }

      // Forget the vote info
      if (this.userVotesByTopic?.[topicId] != null) {
        delete this.userVotesByTopic[topicId]
      }

      // Forget comment lists
      if (this.commentsByTopic?.[topicId] != null) {
        delete this.commentsByTopic[topicId]
      }
      if (this.commentsLoading?.[topicId] != null) {
        delete this.commentsLoading[topicId]
      }
      if (this.commentsError?.[topicId] != null) {
        delete this.commentsError[topicId]
      }
    },

    async voteTopic(id, isUpvote) {
      const topicId = Number(id)

      // Stop for bad topic id
      if (!Number.isFinite(topicId) || topicId <= 0) return

      // Send vote to server
      this.error = null
      const { data } = await http.post(`/topics/${topicId}/vote`, { isUpvote })

      // Clean returned topic
      const topic = normalizeTopic(data)
      if (!topic) throw new Error('Invalid topic returned from server.')

      // Update topic in lists
      this.topics = replaceInList(this.topics, topicId, topic)
      this.myTopics = replaceInList(this.myTopics, topicId, topic)
      this.flaggedTopics = replaceInList(this.flaggedTopics, topicId, topic)

      // Update open topic too
      if (this.current && Number(this.current.id) === topicId) {
        this.current = { ...this.current, ...topic }
      }

      // Save my vote value
      this.userVotesByTopic[topicId] = isUpvote ? 1 : -1

      return topic
    },

    async toggleFlagTopic(id) {
      const topicId = Number(id)

      // Stop for bad topic id
      if (!Number.isFinite(topicId) || topicId <= 0) return

      // Send flag toggle
      this.error = null
      const { data } = await http.post(`/topics/${topicId}/flag`)

      // Clean returned topic
      const topic = normalizeTopic(data)
      if (!topic) throw new Error('Invalid topic returned from server.')

      // Update topic in lists
      this.topics = replaceInList(this.topics, topicId, topic)
      this.myTopics = replaceInList(this.myTopics, topicId, topic)

      // Update open topic too
      if (this.current && Number(this.current.id) === topicId) {
        this.current = { ...this.current, ...topic }
      }

      // Keep flagged list updated
      if (topic.isFlagged) {
        const exists = (this.flaggedTopics || []).some((t) => Number(t?.id) === topicId)
        if (!exists) {
          this.flaggedTopics = Array.isArray(this.flaggedTopics)
            ? [...this.flaggedTopics, topic]
            : [topic]
        } else {
          this.flaggedTopics = replaceInList(this.flaggedTopics, topicId, topic)
        }
      } else {
        this.flaggedTopics = (this.flaggedTopics || []).filter((t) => Number(t?.id) !== topicId)
      }

      return topic
    },

    async approveTopic(id) {
      const topicId = Number(id)

      // Stop for bad topic id
      if (!Number.isFinite(topicId) || topicId <= 0) return

      // Send approve request
      this.error = null
      const { data } = await http.post(`/topics/${topicId}/approve`)

      // Clean returned topic
      const topic = normalizeTopic(data)
      if (!topic) throw new Error('Invalid topic returned from server.')

      // Update topic in lists
      this.topics = replaceInList(this.topics, topicId, topic)
      this.myTopics = replaceInList(this.myTopics, topicId, topic)

      // Update open topic too
      if (this.current && Number(this.current.id) === topicId) {
        this.current = { ...this.current, ...topic }
      }

      // Remove from flagged list
      this.flaggedTopics = (this.flaggedTopics || []).filter((t) => Number(t?.id) !== topicId)

      return topic
    },
  },
})
