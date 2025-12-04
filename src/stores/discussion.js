// src/stores/discussion.js
import { defineStore } from 'pinia'
import { http } from '@/lib/http'

export const useDiscussionStore = defineStore('discussion', {
  // State
  state: () => ({
    // Topics list
    topics: [],
    loading: false,
    error: null,
    lastFetched: null,

    // Single topic
    current: null,
    currentLoading: false,
    currentError: null,

    // Comments keyed by topicId
    commentsByTopic: {},
    commentsLoading: {},
    commentsError: {},
  }),

  // Getters
  getters: {
    // Total topic count
    count: (s) => s.topics.length,

    // Find topic by id
    topicById: (s) => (id) =>
      s.topics.find((t) => t?.id === Number(id)),

    // Comments for topic
    commentsFor: (s) => (topicId) =>
      s.commentsByTopic?.[topicId] ?? [],

    // Loading state for comments
    isCommentsLoading: (s) => (topicId) =>
      Boolean(s.commentsLoading?.[topicId]),

    // Error state for comments
    commentsErrFor: (s) => (topicId) =>
      s.commentsError?.[topicId] ?? null,
  },

  // Actions
  actions: {
    // Create topic
    async createTopic(payload) {
      try {
        const { data } = await http.post('/topics', {
          title: payload.title,
          description: payload.description,
        })

        if (Array.isArray(this.topics)) {
          this.topics.push(data)
        } else {
          this.topics = [data]
        }

        return data
      } catch (err) {
        // Rethrow so the component can show a message
        throw err
      }
    },

    // Fetch topics
    async fetchTopics(force = false) {
      if (!force && this.topics.length > 0 && !this.error) return

      this.loading = true
      this.error = null

      try {
        const { data } = await http.get('/topics')
        this.topics = Array.isArray(data) ? data : []
        this.lastFetched = new Date().toISOString()
      } catch {
        this.error = 'Failed to load topics.'
        this.topics = []
      } finally {
        this.loading = false
      }
    },

    // Fetch single topic
    async fetchTopic(id) {
      const num = Number(id)
      const cached = this.topicById(num)

      if (cached) {
        this.current = cached
        this.currentError = null
        return
      }

      this.currentLoading = true
      this.currentError = null

      try {
        const { data } = await http.get(`/topics/${num}`)
        this.current = data ?? null
      } catch {
        this.currentError = 'Failed to load topic.'
        this.current = null
      } finally {
        this.currentLoading = false
      }
    },

    // Fetch comments for topic
    async fetchCommentsFor(topicId) {
      const id = Number(topicId)
      if (!Number.isFinite(id)) return

      if (this.commentsByTopic[id] && !this.commentsError[id]) return

      this.commentsLoading[id] = true
      this.commentsError[id] = null

      try {
        // topicId first
        let { data } = await http.get('/comments', {
          params: { topicId: id },
        })

        // Fallback for older schemas
        if (!Array.isArray(data) || data.length === 0) {
          const fb = await http.get('/comments', {
            params: { questionId: id },
          })
          data = fb?.data
        }

        this.commentsByTopic[id] = Array.isArray(data) ? data : []
      } catch {
        this.commentsError[id] = 'Failed to load comments.'
        this.commentsByTopic[id] = []
      } finally {
        this.commentsLoading[id] = false
      }
    },
  },
})
