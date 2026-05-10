<template>
  <div class="grid grid-cols-2 gap-4 sm:grid-cols-5">
    <div
      v-for="item in items"
      :key="item.label"
      class="card p-4 flex flex-col gap-1"
      :class="item.accent"
    >
      <span class="text-2xl font-bold">{{ summary?.[item.key] ?? '—' }}</span>
      <span class="text-xs font-medium text-slate-500 uppercase tracking-wide">{{ item.label }}</span>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { TaskSummary } from '@/types'

defineProps<{ summary: TaskSummary | null }>()

const items: { key: keyof TaskSummary; label: string; accent: string }[] = [
  { key: 'total',      label: 'Total',       accent: '' },
  { key: 'todo',       label: 'To Do',       accent: '' },
  { key: 'inProgress', label: 'In Progress', accent: '' },
  { key: 'done',       label: 'Done',        accent: '' },
  { key: 'overdue',    label: 'Overdue',     accent: 'border-l-4 border-l-red-400' }
]
</script>
