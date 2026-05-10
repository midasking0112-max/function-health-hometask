<template>
  <span class="badge" :class="cls">{{ label }}</span>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { TaskItemStatus } from '@/types'

const props = defineProps<{ status: TaskItemStatus }>()

const map: Record<TaskItemStatus, { cls: string; label: string }> = {
  [TaskItemStatus.Todo]:       { cls: 'bg-slate-100 text-slate-700',  label: 'To Do' },
  [TaskItemStatus.InProgress]: { cls: 'bg-blue-100 text-blue-700',    label: 'In Progress' },
  [TaskItemStatus.Done]:       { cls: 'bg-green-100 text-green-700',  label: 'Done' }
}

const cls   = computed(() => map[props.status]?.cls   ?? 'bg-slate-100 text-slate-700')
const label = computed(() => map[props.status]?.label ?? props.status)
</script>
