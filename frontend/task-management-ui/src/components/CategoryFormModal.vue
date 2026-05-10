<template>
  <Teleport to="body">
    <Transition enter-from-class="opacity-0" enter-active-class="transition-opacity duration-150" leave-to-class="opacity-0" leave-active-class="transition-opacity duration-150">
      <div v-if="modelValue" class="fixed inset-0 z-50 flex items-end sm:items-center justify-center p-4 bg-black/50 backdrop-blur-sm">
        <div class="card w-full max-w-sm p-6 shadow-2xl" @click.stop>
          <h3 class="text-base font-semibold text-slate-800 mb-4">New Category</h3>
          <form @submit.prevent="handleSubmit" class="flex flex-col gap-4">
            <div>
              <label class="label" for="cat-name">Name <span class="text-red-500">*</span></label>
              <input id="cat-name" v-model="form.name" class="input" :class="{ 'border-red-400': errors.name }" maxlength="100" />
              <p v-if="errors.name" class="mt-1 text-xs text-red-500">{{ errors.name }}</p>
            </div>
            <div>
              <label class="label" for="cat-color">Color</label>
              <div class="flex gap-3 items-center">
                <input id="cat-color" v-model="form.color" type="color" class="h-9 w-16 rounded-lg border border-slate-300 cursor-pointer p-1" />
                <span class="text-sm text-slate-500 font-mono">{{ form.color }}</span>
              </div>
            </div>
            <div class="flex justify-end gap-3 pt-2 border-t border-slate-100">
              <button type="button" class="btn-secondary" @click="$emit('update:modelValue', false)">Cancel</button>
              <button type="submit" class="btn-primary" :disabled="submitting">
                {{ submitting ? 'Saving…' : 'Create' }}
              </button>
            </div>
          </form>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { reactive, ref, watch } from 'vue'
import type { CreateCategoryRequest } from '@/types'

defineProps<{ modelValue: boolean }>()

const emit = defineEmits<{
  (e: 'update:modelValue', val: boolean): void
  (e: 'save', payload: CreateCategoryRequest): void
}>()

const submitting = ref(false)
const errors = reactive({ name: '' })
const form = reactive<CreateCategoryRequest>({ name: '', color: '#6366f1' })

watch(() => form, () => {}, { deep: true })

function validate(): boolean {
  errors.name = ''
  if (!form.name.trim()) { errors.name = 'Name is required.'; return false }
  return true
}

async function handleSubmit(): Promise<void> {
  if (!validate()) return
  submitting.value = true
  try {
    emit('save', { name: form.name.trim(), color: form.color })
  } finally {
    submitting.value = false
  }
}
</script>
