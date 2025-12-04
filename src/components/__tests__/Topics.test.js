import { describe, it, expect } from 'vitest'
import { mount } from '@vue/test-utils'
import { createPinia, setActivePinia } from 'pinia'
import { createRouter, createWebHistory } from 'vue-router'
import Topics from '@/pages/Topics.vue'
import { useDiscussionStore } from '@/stores/discussion'

// Helper to mount Topics with a router and a prepared store
async function mountTopics(initialState) {
  const pinia = createPinia()
  setActivePinia(pinia)

  const store = useDiscussionStore()

  // Arrange: base state plus custom overrides
  Object.assign(store, {
    topics: [],
    loading: false,
    error: null,
    lastFetched: null,
    current: null,
    currentLoading: false,
    currentError: null,
    commentsByTopic: {},
    commentsLoading: {},
    commentsError: {},
    ...initialState,
  })

  // Stub fetchTopics so onMounted does not change loading/error
  store.fetchTopics = vi.fn()

  const router = createRouter({
    history: createWebHistory(),
    routes: [
      {
        path: '/:role/topics',
        component: Topics,
      },
    ],
  })

  await router.push('/guest/topics')
  await router.isReady()

  const wrapper = mount(Topics, {
    global: {
      plugins: [pinia, router],
    },
  })

  return wrapper
}

describe('Topics.vue', () => {
  it('shows an error message when the store has an error', async () => {
    // Arrange
    const wrapper = await mountTopics({
      loading: false,
      error: 'Failed to load topics.',
      topics: [],
    })

    // Act
    const text = wrapper.text()

    // Assert
    expect(text).toContain('Failed to load topics.')
  })

  it('renders topic titles when the store has data', async () => {
    // Arrange
    const wrapper = await mountTopics({
      loading: false,
      error: null,
      topics: [
        {
          id: 1,
          title: 'First topic',
          description: 'Description 1',
          createdAt: '2024-01-01T00:00:00Z',
          updatedAt: '2024-01-01T00:00:00Z',
          up: 2,
          down: 0,
        },
        {
          id: 2,
          title: 'Second topic',
          description: 'Description 2',
          createdAt: '2024-01-02T00:00:00Z',
          updatedAt: '2024-01-02T00:00:00Z',
          up: 1,
          down: 0,
        },
      ],
    })

    // Act
    const text = wrapper.text()

    // Assert
    expect(text).toContain('First topic')
    expect(text).toContain('Second topic')
  })
})
