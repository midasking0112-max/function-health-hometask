<template>
  <div class="card p-4 hover:shadow-md transition-shadow group" :class="{ 'border-l-4': true, 'border-l-red-500': task.isOverdue }">
    <div class="flex items-start justify-between gap-2">
      <div class="flex-1 min-w-0">
        <!-- Title row -->
        <div class="flex items-center gap-2 mb-1">
          <h3
            class="text-sm font-semibold text-slate-800 truncate"
            :class="{ 'line-through text-slate-400': task.status === TaskItemStatus.Done }"
          >{{ task.title }}</h3>
          <span v-if="task.isOverdue" class="badge bg-red-100 text-red-600 shrink-0">Overdue</span>
        </div>

        <!-- Description -->
        <p v-if="task.description" class="text-xs text-slate-500 line-clamp-2 mb-2">
          {{ task.description }}
        </p>

        <!-- Metadata row -->
        <div class="flex flex-wrap items-center gap-1.5">
          <PriorityBadge :priority="task.priority" />
          <StatusBadge :status="task.status" />
          <CategoryBadge
            v-if="task.categoryName"
            :name="task.categoryName"
            :color="task.categoryColor ?? '#6366f1'"
          />
          <span v-if="task.dueDate" class="text-xs text-slate-400">
            📅 {{ formatDate(task.dueDate) }}
          </span>
        </div>
      </div>

      <!-- Actions -->
      <div class="flex items-center gap-1 opacity-0 group-hover:opacity-100 transition-opacity shrink-0">
        <button
          class="p-1.5 rounded-lg text-slate-400 hover:text-blue-600 hover:bg-blue-50 transition-colors"
          title="Edit task"
          @click.stop="$emit('edit', task)"
        >✏️</button>
        <button
          class="p-1.5 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-colors"
          title="Delete task"
          @click.stop="$emit('delete', task)"
        >🗑️</button>
      </div>
    </div>

    <!-- Status quick-change -->
    <div class="mt-3 pt-3 border-t border-slate-100 flex gap-1">
      <button
        v-for="s in statuses"
        :key="s.value"
        class="flex-1 text-xs py-1 rounded-md transition-colors font-medium"
        :class="task.status === s.value
          ? 'bg-primary-100 text-primary-700'
          : 'text-slate-400 hover:bg-slate-100'"
        @click="$emit('status-change', task, s.value)"
      >{{ s.label }}</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import type { Task } from '@/types'
import { TaskItemStatus } from '@/types'
import PriorityBadge from './PriorityBadge.vue'
import StatusBadge from './StatusBadge.vue'
import CategoryBadge from './CategoryBadge.vue'

defineProps<{ task: Task }>()
defineEmits<{
  (e: 'edit', task: Task): void
  (e: 'delete', task: Task): void
  (e: 'status-change', task: Task, status: TaskItemStatus): void
}>()

const statuses = [
  { value: TaskItemStatus.Todo,       label: 'To Do' },
  { value: TaskItemStatus.InProgress, label: 'In Progress' },
  { value: TaskItemStatus.Done,       label: 'Done' }
]

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString(undefined, { month: 'short', day: 'numeric', year: 'numeric' })
}
</script>
