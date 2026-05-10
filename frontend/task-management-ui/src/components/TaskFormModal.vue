<template>
  <!-- Backdrop -->
  <Teleport to="body">
    <Transition
      enter-from-class="opacity-0"
      enter-active-class="transition-opacity duration-200"
      leave-active-class="transition-opacity duration-150"
      leave-to-class="opacity-0"
    >
      <div
        v-if="modelValue"
        class="fixed inset-0 z-40 bg-black/50 backdrop-blur-sm"
        @click="$emit('update:modelValue', false)"
      />
    </Transition>

    <!-- Panel -->
    <Transition
      enter-from-class="opacity-0 scale-95"
      enter-active-class="transition-all duration-200 ease-out"
      leave-active-class="transition-all duration-150 ease-in"
      leave-to-class="opacity-0 scale-95"
    >
      <div
        v-if="modelValue"
        class="fixed inset-0 z-50 flex items-center justify-center p-4"
      >
        <div
          class="card w-full max-w-lg max-h-[90vh] overflow-y-auto shadow-2xl"
          @click.stop
        >
          <!-- Header -->
          <div class="flex items-center justify-between px-6 py-4 border-b border-slate-200">
            <h2 class="text-lg font-semibold text-slate-800">
              {{ task ? 'Edit Task' : 'New Task' }}
            </h2>
            <button
              class="text-slate-400 hover:text-slate-600 text-xl leading-none"
              @click="$emit('update:modelValue', false)"
              aria-label="Close"
            >✕</button>
          </div>

          <!-- Form -->
          <form class="px-6 py-5 flex flex-col gap-4" @submit.prevent="handleSubmit">
            <!-- Title -->
            <div>
              <label class="label" for="task-title">Title <span class="text-red-500">*</span></label>
              <input
                id="task-title"
                v-model="form.title"
                class="input"
                :class="{ 'border-red-400': errors.title }"
                placeholder="What needs to be done?"
                autocomplete="off"
                maxlength="200"
              />
              <p v-if="errors.title" class="mt-1 text-xs text-red-500">{{ errors.title }}</p>
            </div>

            <!-- Description -->
            <div>
              <label class="label" for="task-desc">Description</label>
              <textarea
                id="task-desc"
                v-model="form.description"
                class="input resize-none"
                rows="3"
                placeholder="Optional details…"
                maxlength="2000"
              />
            </div>

            <!-- Priority & Category row -->
            <div class="grid grid-cols-2 gap-4">
              <div>
                <label class="label" for="task-priority">Priority</label>
                <select id="task-priority" v-model="form.priority" class="input">
                  <option v-for="p in priorities" :key="p.value" :value="p.value">{{ p.label }}</option>
                </select>
              </div>
              <div>
                <label class="label" for="task-category">Category</label>
                <select id="task-category" v-model="form.categoryId" class="input">
                  <option value="">— None —</option>
                  <option v-for="c in categories" :key="c.id" :value="c.id">{{ c.name }}</option>
                </select>
              </div>
            </div>

            <!-- Due date -->
            <div>
              <label class="label" for="task-due">Due Date</label>
              <input
                id="task-due"
                v-model="form.dueDate"
                type="date"
                class="input"
                :min="todayStr"
              />
            </div>

            <!-- Footer buttons -->
            <div class="flex justify-end gap-3 pt-2 border-t border-slate-100">
              <button
                type="button"
                class="btn-secondary"
                @click="$emit('update:modelValue', false)"
              >Cancel</button>
              <button
                type="submit"
                class="btn-primary"
                :disabled="submitting"
              >
                <span v-if="submitting">Saving…</span>
                <span v-else>{{ task ? 'Save Changes' : 'Create Task' }}</span>
              </button>
            </div>
          </form>
        </div>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { reactive, watch, ref, computed } from 'vue'
import type { Task, CreateTaskRequest, UpdateTaskRequest } from '@/types'
import { Priority } from '@/types'
import { useCategoryStore } from '@/stores/categoryStore'
import { storeToRefs } from 'pinia'

const props = defineProps<{
  modelValue: boolean
  task?: Task | null
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', val: boolean): void
  (e: 'save', payload: CreateTaskRequest | UpdateTaskRequest): void
}>()

const categoryStore = useCategoryStore()
const { categories } = storeToRefs(categoryStore)

const submitting = ref(false)
const errors = reactive({ title: '' })

const todayStr = computed(() => new Date().toISOString().split('T')[0])

const priorities = [
  { value: Priority.Low,      label: 'Low' },
  { value: Priority.Medium,   label: 'Medium' },
  { value: Priority.High,     label: 'High' },
  { value: Priority.Critical, label: 'Critical' }
]

const emptyForm = (): CreateTaskRequest => ({
  title:       '',
  description: '',
  priority:    Priority.Medium,
  dueDate:     '',
  categoryId:  ''
})

const form = reactive<CreateTaskRequest>(emptyForm())

watch(() => props.modelValue, (open) => {
  if (!open) return
  errors.title = ''
  submitting.value = false

  if (props.task) {
    form.title       = props.task.title
    form.description = props.task.description ?? ''
    form.priority    = props.task.priority
    form.dueDate     = props.task.dueDate ? props.task.dueDate.split('T')[0] : ''
    form.categoryId  = props.task.categoryId ?? ''
  } else {
    Object.assign(form, emptyForm())
  }
})

function validate(): boolean {
  errors.title = ''
  if (!form.title.trim()) { errors.title = 'Title is required.'; return false }
  if (form.title.length > 200) { errors.title = 'Title must be under 200 characters.'; return false }
  return true
}

async function handleSubmit(): Promise<void> {
  if (!validate()) return
  submitting.value = true
  try {
    const payload: CreateTaskRequest = {
      title:       form.title.trim(),
      description: form.description?.trim() || undefined,
      priority:    form.priority,
      dueDate:     form.dueDate || undefined,
      categoryId:  form.categoryId || undefined
    }
    emit('save', payload)
  } finally {
    submitting.value = false
  }
}
</script>
