import { defineStore } from 'pinia'
import { http } from '@/lib/http'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    user: null,
    loading: false,
    error: null,
  }),

  getters: {
    // true if logged in
    isAuthenticated: (s) => !!s.user,

    // guest, user, mod, admin
    role: (s) => {
      if (!s.user) return 'guest'

      const roles = s.user.roles || []
      if (roles.length === 0) return 'user'

      const raw = String(roles[0]).toLowerCase()

      if (raw === 'user' || raw === 'registered') return 'user'
      if (raw === 'moderator' || raw === 'mod') return 'mod'
      if (raw === 'admin') return 'admin'

      return 'user'
    },
  },

  actions: {
    async fetchCurrentUser() {
      this.loading = true
      this.error = null

      try {
        const { data } = await http.get('/auth/me', {
          withCredentials: true,
        })

        if (!data.isAuthenticated) {
          this.user = null
        } else {
          this.user = {
            username: data.username,
            email: data.email,
            roles: data.roles ?? [],
          }
        }
      } catch {
        this.error = 'Failed to load user.'
        this.user = null
      } finally {
        this.loading = false
      }
    },

    // Login with Username + Password
    async login(username, password) {
      this.loading = true
      this.error = null

      try {
        const payload = {
          userName: username,
          password,
        }

        await http.post('/auth/login', payload, {
          withCredentials: true,
        })

        // Mark user as logged in on the frontend as a regular "user"
        this.user = {
          username,
          email: null,
          roles: ['user'],
        }
      } catch (err) {
        this.error = 'Login failed.'
        throw err
      } finally {
        this.loading = false
      }
    },

    async logout() {
      try {
        await http.post(
          '/auth/logout',
          {},
          { withCredentials: true },
        )
      } finally {
        this.user = null
      }
    },
  },
})
