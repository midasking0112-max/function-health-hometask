import { describe, it, expect, beforeEach } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useNotificationStore } from '@/stores/notificationStore'

describe('notificationStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
  })

  it('adds a notification', () => {
    const store = useNotificationStore()
    store.success('Task created.')
    expect(store.notifications).toHaveLength(1)
    expect(store.notifications[0].type).toBe('success')
    expect(store.notifications[0].message).toBe('Task created.')
  })

  it('removes a notification by id', () => {
    const store = useNotificationStore()
    store.success('Hello')
    const id = store.notifications[0].id
    store.remove(id)
    expect(store.notifications).toHaveLength(0)
  })

  it('supports multiple concurrent notifications', () => {
    const store = useNotificationStore()
    store.success('First')
    store.error('Second')
    store.warning('Third')
    expect(store.notifications).toHaveLength(3)
    expect(store.notifications.map(n => n.type)).toEqual(['success', 'error', 'warning'])
  })

  it('remove is a no-op for unknown id', () => {
    const store = useNotificationStore()
    store.success('Keep me')
    store.remove('non-existent-id')
    expect(store.notifications).toHaveLength(1)
  })
})
