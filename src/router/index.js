<<<<<<< HEAD
// Router setup
=======
>>>>>>> b7a2893c17e9d885d2d7f11892aff2b00aecab88
import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

// Page screens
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

// Create the router
const router = createRouter({
  history: createWebHistory(),
  routes: [
    // Start at login
    { path: '/', redirect: '/login' },

    // Login screen
    { path: '/login', name: 'login', component: Login },

    // Topics list for any role
    {
      path: '/:role/topics',
      name: 'topics',
      component: Topics,
      meta: {
        requiresAuth: false, // can be public
        allowedRoles: ['guest', 'user', 'mod', 'admin'], // allowed role layouts
      },
    },

    // Topic details for any role
    {
      path: '/:role/comments/:topicId',
      name: 'topic-details',
      component: TopicDetails,
      meta: {
        requiresAuth: false, // can be public
        allowedRoles: ['guest', 'user', 'mod', 'admin'], // allowed role layouts
      },
    },

<<<<<<< HEAD
    // Personal posts page
=======
    // Registered user
>>>>>>> b7a2893c17e9d885d2d7f11892aff2b00aecab88
    {
      path: '/:role/myposts',
      name: 'myposts',
      component: MyPosts,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['user', 'mod', 'admin'], // only these roles
      },
    },

    // Create new post
    {
      path: '/:role/new',
      name: 'newpost',
      component: NewPost,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['user', 'mod', 'admin'], // only these roles
      },
    },

    // Edit a post
    {
      path: '/:role/edit/:topicId',
      name: 'editpost',
      component: EditPost,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['user', 'mod', 'admin'], // only these roles
      },
    },

    // Flagged posts screen
    {
      path: '/:role/flagged',
      name: 'flagged',
      component: Flagged,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['mod', 'admin'], // mod or admin only
      },
    },

<<<<<<< HEAD
    // Admin users screen
=======
    // Admin-only routes
>>>>>>> b7a2893c17e9d885d2d7f11892aff2b00aecab88
    {
      path: '/admin/users',
      name: 'users',
      component: Users,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['admin'], // admin only
      },
    },

    // Admin log screen
    {
      path: '/admin/userlog',
      name: 'userlog',
      component: UserActivityLog,
      meta: {
        requiresAuth: true, // must be logged in
        allowedRoles: ['admin'], // admin only
      },
    },

    // Forbidden screen
    {
      path: '/forbidden',
      name: 'forbidden',
      component: Forbidden,
    },
  ],
})

// Check access before each page
router.beforeEach(async (to, from, next) => {
  const auth = useAuthStore()

  // Try to restore login after refresh
  if (!auth.initialized) {
    try {
      await auth.fetchCurrentUser()
    } catch {
      // Treat as not logged in
    }
  }

  // Read route rules
  const requiresAuth = to.meta.requiresAuth === true
  const allowedRoles = to.meta.allowedRoles || []

<<<<<<< HEAD
  // Read current user state
  const isLoggedIn = auth.isAuthenticated
  const userRole = auth.role // current role

  // Read the role in the URL
  const rawRouteRole = to.params.role
  const routeRole = typeof rawRouteRole === 'string' ? rawRouteRole.toLowerCase() : ''

  // Always allow login page
  if (to.name === 'login') {
    return next()
  }

  // Enforce role in URL
  if (routeRole) {
    // Guest pages are viewable
    if (routeRole === 'guest') {
      // no extra checks
    } else {
      // Non-guest pages require login
      if (!isLoggedIn) {
        return next({
          name: 'login',
          replace: true,
        })
      }

      // Role must match the URL
      if (routeRole !== userRole) {
        return next({
          name: 'forbidden',
          replace: true,
        })
      }
    }
  }

  // Block private pages when logged out
=======
  // Needs auth but user not logged in -> login
>>>>>>> b7a2893c17e9d885d2d7f11892aff2b00aecab88
  if (requiresAuth && !isLoggedIn) {
    return next({
      name: 'login',
      replace: true,
    })
  }

<<<<<<< HEAD
  // Block wrong roles from private pages
=======
  // Needs auth + certain roles -> forbid if role not allowed
>>>>>>> b7a2893c17e9d885d2d7f11892aff2b00aecab88
  if (requiresAuth && allowedRoles.length > 0 && !allowedRoles.includes(userRole)) {
    return next({
      name: 'forbidden',
      replace: true,
    })
  }

  // Allow the page
  return next()
})

export default router
