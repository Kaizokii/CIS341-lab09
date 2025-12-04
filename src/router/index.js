import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

// Pages
import Login from '@/pages/Login.vue'
import Topics from '@/pages/Topics.vue'
import MyPosts from '@/pages/MyPosts.vue'
import NewPost from '@/pages/NewPost.vue'
import Flagged from '@/pages/Flagged.vue'
import Users from '@/pages/Users.vue'
import UserActivityLog from '@/pages/UserLog.vue'
import TopicDetails from '@/pages/TopicDetails.vue'
import EditPost from '@/pages/EditPost.vue'
import Forbidden from '@/pages/Forbidden.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    // Default route -> Login
    { path: '/', redirect: '/login' },

    // Login page
    { path: '/login', name: 'login', component: Login },

    // Public topics + topic details
    {
      path: '/:role/topics',
      name: 'topics',
      component: Topics,
      meta: {
        requiresAuth: false,
        allowedRoles: ['guest', 'user', 'mod', 'admin'],
      },
    },
    {
      path: '/:role/comments/:topicId',
      name: 'topic-details',
      component: TopicDetails,
      meta: {
        requiresAuth: false,
        allowedRoles: ['guest', 'user', 'mod', 'admin'],
      },
    },

    // Registered user + above
    {
      path: '/:role/myposts',
      name: 'myposts',
      component: MyPosts,
      meta: {
        requiresAuth: true,
        allowedRoles: ['user', 'mod', 'admin'],
      },
    },
    {
      path: '/:role/new',
      name: 'newpost',
      component: NewPost,
      meta: {
        requiresAuth: true,
        allowedRoles: ['user', 'mod', 'admin'],
      },
    },
    {
      path: '/:role/edit',
      name: 'editpost',
      component: EditPost,
      meta: {
        requiresAuth: true,
        allowedRoles: ['user', 'mod', 'admin'],
      },
    },

    // Moderator + admin
    {
      path: '/:role/flagged',
      name: 'flagged',
      component: Flagged,
      meta: {
        requiresAuth: true,
        allowedRoles: ['mod', 'admin'],
      },
    },

    // Admin-only routes
    {
      path: '/admin/users',
      name: 'users',
      component: Users,
      meta: {
        requiresAuth: true,
        allowedRoles: ['admin'],
      },
    },
    {
      path: '/admin/userlog',
      name: 'userlog',
      component: UserActivityLog,
      meta: {
        requiresAuth: true,
        allowedRoles: ['admin'],
      },
    },

    // Forbidden page
    {
      path: '/forbidden',
      name: 'forbidden',
      component: Forbidden,
    },
  ],
})

// Global navigation guard
router.beforeEach(async (to, from, next) => {
  const auth = useAuthStore()

  const requiresAuth = to.meta.requiresAuth === true
  const allowedRoles = to.meta.allowedRoles || []
  const isLoggedIn = auth.isAuthenticated
  const userRole = auth.role // 'guest', 'user', 'mod', 'admin'

  // Needs auth but user not logged in
  if (requiresAuth && !isLoggedIn) {
    return next({
      name: 'login',
      query: { redirect: to.fullPath },
    })
  }

  // Needs auth + certain roles. forbid if role not allowed
  if (requiresAuth && allowedRoles.length > 0 && !allowedRoles.includes(userRole)) {
    return next({ name: 'forbidden' })
  }

  return next()
})

export default router
