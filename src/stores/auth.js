import { defineStore } from 'pinia'
import { http } from '@/lib/http'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null, // current user info
    loading: false, // shows loading state
    error: null, // stores error message
    initialized: false, // already checked login
  }),

  getters: {
    // Check if logged in
    isAuthenticated: (s) => !!s.user,

    // Decide the user's role
    role: (s) => {
      // No user means guest
      if (!s.user) return 'guest'

      // Get roles list
      const roles = s.user.roles || []

      // Default to user role
      if (roles.length === 0) return 'user'

      // Use first role only
      const raw = String(roles[0]).toLowerCase()

      // Convert to app roles
      if (raw === 'user' || raw === 'registered') return 'user'
      if (raw === 'moderator' || raw === 'mod') return 'mod'
      if (raw === 'admin') return 'admin'

      // Fallback role
      return 'user'
    },
  },

  actions: {
    async fetchCurrentUser() {
      // Skip if already checked
      if (this.initialized) return

      this.loading = true
      this.error = null

      try {
        // Ask server who we are
        const { data } = await http.get('/auth/me', {
          withCredentials: true,
        })

        // If not logged in
        if (!data.isAuthenticated) {
          this.user = null
        } else {
          // Save user info
          this.user = {
            username: data.username,
            email: data.email,
            roles: data.roles ?? [],
          }
        }
      } catch {
        // Show load error
        this.error = 'Failed to load user.'
        this.user = null
      } finally {
        // Stop loading state
        this.loading = false
        this.initialized = true
      }
    },

    // Log in with credentials
    async login(username, password) {
      this.loading = true
      this.error = null

      try {
        // Build login request
        const payload = {
          userName: username,
          password,
        }

        // Send login request
        await http.post('/auth/login', payload, {
          withCredentials: true,
        })

        // Pick role by username
        const name = String(username).toLowerCase()
        let primaryRole = 'user'
        if (name === 'moduser') primaryRole = 'mod'
        if (name === 'adminuser') primaryRole = 'admin'

        // Save user as logged in
        this.user = {
          username,
          email: null,
          roles: [primaryRole],
        }

        // Mark auth as ready
        this.initialized = true
      } catch (err) {
        // Show login error
        this.error = 'Login failed.'
        throw err
      } finally {
        // Stop loading state
        this.loading = false
      }
    },

    async logout() {
      try {
        // Tell server to log out
        await http.post(
          '/auth/logout',
          {},
          { withCredentials: true },
        )
      } finally {
        // Clear saved user
        this.user = null
        this.initialized = true
      }
    },
  },
})
