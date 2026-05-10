<template>
  <div class="fixed bottom-4 right-4 z-50 flex flex-col gap-2 pointer-events-none">
    <TransitionGroup
      enter-from-class="translate-x-full opacity-0"
      enter-active-class="transition-all duration-300 ease-out"
      leave-active-class="transition-all duration-200 ease-in"
      leave-to-class="translate-x-full opacity-0"
    >
      <div
        v-for="n in notifications"
        :key="n.id"
        class="pointer-events-auto flex items-start gap-3 rounded-xl px-4 py-3 shadow-lg max-w-sm w-full"
        :class="colorMap[n.type]"
      >
        <span class="text-lg shrink-0">{{ iconMap[n.type] }}</span>
        <p class="text-sm font-medium flex-1">{{ n.message }}</p>
        <button
          class="shrink-0 opacity-60 hover:opacity-100 transition-opacity"
          @click="store.remove(n.id)"
          aria-label="Dismiss"
        >✕</button>
      </div>
    </TransitionGroup>
  </div>
</template>

<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useNotificationStore } from '@/stores/notificationStore'

const store = useNotificationStore()
const { notifications } = storeToRefs(store)

const colorMap = {
  success: 'bg-green-600 text-white',
  error:   'bg-red-600 text-white',
  warning: 'bg-amber-500 text-white',
  info:    'bg-blue-600 text-white'
}

const iconMap = {
  success: '✓',
  error:   '✕',
  warning: '⚠',
  info:    'ℹ'
}
</script>
