<template>
  <Teleport to="body">
    <Transition enter-from-class="opacity-0" enter-active-class="transition-opacity duration-150" leave-to-class="opacity-0" leave-active-class="transition-opacity duration-150">
      <div v-if="modelValue" class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm">
        <div class="card w-full max-w-sm p-6 shadow-2xl" @click.stop>
          <h3 class="text-base font-semibold text-slate-800 mb-2">{{ title }}</h3>
          <p class="text-sm text-slate-500 mb-5">{{ message }}</p>
          <div class="flex justify-end gap-3">
            <button class="btn-secondary" @click="$emit('update:modelValue', false)">Cancel</button>
            <button class="btn-danger" :disabled="loading" @click="$emit('confirm')">
              <span v-if="loading">Deleting…</span>
              <span v-else>{{ confirmLabel ?? 'Delete' }}</span>
            </button>
          </div>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
defineProps<{
  modelValue: boolean
  title: string
  message: string
  confirmLabel?: string
  loading?: boolean
}>()

defineEmits<{
  (e: 'update:modelValue', val: boolean): void
  (e: 'confirm'): void
}>()
</script>
