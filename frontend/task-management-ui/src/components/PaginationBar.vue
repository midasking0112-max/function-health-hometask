<template>
  <div class="flex items-center justify-between">
    <p class="text-sm text-slate-500">
      Showing {{ rangeStart }}–{{ rangeEnd }} of {{ totalCount }} tasks
    </p>
    <div class="flex items-center gap-1">
      <button
        class="btn-secondary px-2 py-1 text-xs disabled:opacity-40"
        :disabled="page <= 1"
        @click="$emit('change', page - 1)"
      >‹ Prev</button>

      <template v-for="p in pages" :key="p">
        <span v-if="p === '…'" class="px-2 text-slate-400">…</span>
        <button
          v-else
          class="px-3 py-1 rounded-lg text-xs font-medium transition-colors"
          :class="p === page ? 'bg-primary-600 text-white' : 'btn-secondary'"
          @click="$emit('change', p as number)"
        >{{ p }}</button>
      </template>

      <button
        class="btn-secondary px-2 py-1 text-xs disabled:opacity-40"
        :disabled="page >= totalPages"
        @click="$emit('change', page + 1)"
      >Next ›</button>
    </div>
  </div>
</template>

<script setup lang="ts">
import { computed } from 'vue'

const props = defineProps<{
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}>()

defineEmits<{ (e: 'change', page: number): void }>()

const rangeStart = computed(() => Math.min((props.page - 1) * props.pageSize + 1, props.totalCount))
const rangeEnd   = computed(() => Math.min(props.page * props.pageSize, props.totalCount))

const pages = computed((): (number | '…')[] => {
  const total = props.totalPages
  const curr  = props.page
  if (total <= 7) return Array.from({ length: total }, (_, i) => i + 1)

  const result: (number | '…')[] = [1]
  if (curr > 3) result.push('…')
  for (let i = Math.max(2, curr - 1); i <= Math.min(total - 1, curr + 1); i++) result.push(i)
  if (curr < total - 2) result.push('…')
  result.push(total)
  return result
})
</script>
