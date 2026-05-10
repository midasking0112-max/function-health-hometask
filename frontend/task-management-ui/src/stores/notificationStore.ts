import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Notification } from '@/types'

export const useNotificationStore = defineStore('notifications', () => {
  const notifications = ref<Notification[]>([])

  function add(type: Notification['type'], message: string, durationMs = 3500): void {
    const id = crypto.randomUUID()
    notifications.value.push({ id, type, message })
    setTimeout(() => remove(id), durationMs)
  }

  function remove(id: string): void {
    notifications.value = notifications.value.filter(n => n.id !== id)
  }

  const success = (msg: string) => add('success', msg)
  const error   = (msg: string) => add('error', msg, 5000)
  const warning = (msg: string) => add('warning', msg)
  const info    = (msg: string) => add('info', msg)

  return { notifications, add, remove, success, error, warning, info }
})
