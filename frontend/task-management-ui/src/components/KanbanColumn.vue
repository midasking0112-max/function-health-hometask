<template>
  <div class="flex flex-col h-full">
    <!-- Column header -->
    <div
      class="flex items-center justify-between mb-3 pb-3 border-b-2"
      :class="color"
    >
      <h3 class="font-semibold text-slate-700">{{ title }}</h3>
      <span class="badge bg-slate-100 text-slate-600">{{ tasks.length }}</span>
    </div>

    <!-- Skeleton -->
    <div v-if="loading" class="space-y-3">
      <div v-for="i in 3" :key="i" class="card p-4 animate-pulse h-24" />
    </div>

    <!-- Cards -->
    <TransitionGroup
      v-else
      tag="div"
      class="flex flex-col gap-3 min-h-[120px]"
      enter-from-class="opacity-0 -translate-y-2"
      enter-active-class="transition-all duration-200"
      leave-to-class="opacity-0"
      leave-active-class="transition-all duration-150"
    >
      <TaskCard
        v-for="task in tasks"
        :key="task.id"
        :task="task"
        @edit="$emit('edit', task)"
        @delete="$emit('delete', task)"
        @status-change="(t, s) => $emit('status-change', t, s)"
      />
    </TransitionGroup>

    <p v-if="!loading && tasks.length === 0" class="text-sm text-center text-slate-400 py-6">
      No tasks here.
    </p>
  </div>
</template>

<script setup lang="ts">
import type { Task } from '@/types'
import { TaskItemStatus } from '@/types'
import TaskCard from './TaskCard.vue'

defineProps<{
  title: string
  color: string
  tasks: Task[]
  loading: boolean
}>()

defineEmits<{
  (e: 'edit', task: Task): void
  (e: 'delete', task: Task): void
  (e: 'status-change', task: Task, status: TaskItemStatus): void
}>()
</script>
