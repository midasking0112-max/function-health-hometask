<template>
  <div class="flex flex-wrap items-end gap-3">
    <!-- Search -->
    <div class="flex-1 min-w-[200px]">
      <label class="label">Search</label>
      <div class="relative">
        <span class="absolute left-3 top-1/2 -translate-y-1/2 text-slate-400">🔍</span>
        <input
          :value="filter.search"
          class="input pl-9"
          placeholder="Search tasks…"
          @input="update('search', ($event.target as HTMLInputElement).value)"
        />
      </div>
    </div>

    <!-- Status -->
    <div class="w-36">
      <label class="label">Status</label>
      <select
        :value="filter.status"
        class="input"
        @change="update('status', ($event.target as HTMLSelectElement).value)"
      >
        <option value="">All statuses</option>
        <option value="Todo">To Do</option>
        <option value="InProgress">In Progress</option>
        <option value="Done">Done</option>
      </select>
    </div>

    <!-- Priority -->
    <div class="w-36">
      <label class="label">Priority</label>
      <select
        :value="filter.priority"
        class="input"
        @change="update('priority', ($event.target as HTMLSelectElement).value)"
      >
        <option value="">All priorities</option>
        <option value="Low">Low</option>
        <option value="Medium">Medium</option>
        <option value="High">High</option>
        <option value="Critical">Critical</option>
      </select>
    </div>

    <!-- Category -->
    <div class="w-40">
      <label class="label">Category</label>
      <select
        :value="filter.categoryId"
        class="input"
        @change="update('categoryId', ($event.target as HTMLSelectElement).value)"
      >
        <option value="">All categories</option>
        <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
      </select>
    </div>

    <!-- Reset -->
    <button class="btn-secondary h-[38px]" @click="$emit('reset')">Reset</button>
  </div>
</template>

<script setup lang="ts">
import type { TaskFilter, Category } from '@/types'

defineProps<{
  filter: TaskFilter
  categories: Category[]
}>()

const emit = defineEmits<{
  (e: 'update:filter', val: Partial<TaskFilter>): void
  (e: 'reset'): void
}>()

function update(key: keyof TaskFilter, value: string): void {
  emit('update:filter', { [key]: value, page: 1 })
}
</script>
