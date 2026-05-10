<template>
  <span
    class="badge"
    :class="cls"
  >{{ label }}</span>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { Priority } from '@/types'

const props = defineProps<{ priority: Priority }>()

const map: Record<Priority, { cls: string; label: string }> = {
  [Priority.Low]:      { cls: 'bg-slate-100 text-slate-600',  label: 'Low' },
  [Priority.Medium]:   { cls: 'bg-blue-100 text-blue-700',    label: 'Medium' },
  [Priority.High]:     { cls: 'bg-amber-100 text-amber-700',  label: 'High' },
  [Priority.Critical]: { cls: 'bg-red-100 text-red-700',      label: 'Critical' }
}

const cls   = computed(() => map[props.priority]?.cls   ?? 'bg-slate-100 text-slate-600')
const label = computed(() => map[props.priority]?.label ?? props.priority)
</script>
