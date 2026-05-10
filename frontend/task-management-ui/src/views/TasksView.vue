<template>
  <div>
    <!-- Summary -->
    <SummaryCards :summary="taskStore.summary" class="mb-6" />

    <!-- Toolbar -->
    <div class="flex flex-col sm:flex-row sm:items-center justify-between gap-4 mb-4">
      <FilterBar
        :filter="taskStore.filter"
        :categories="categoryStore.categories"
        @update:filter="taskStore.fetchTasks($event)"
        @reset="taskStore.resetFilter()"
      />
      <div class="flex gap-2 shrink-0">
        <button class="btn-secondary text-xs" @click="showCategoryModal = true">+ Category</button>
        <button class="btn-primary" @click="openCreate">+ New Task</button>
      </div>
    </div>

    <!-- Loading -->
    <div v-if="taskStore.loading" class="flex justify-center py-16 text-slate-400 text-sm">
      Loading tasks…
    </div>

    <!-- Empty state -->
    <div
      v-else-if="taskStore.tasks.length === 0"
      class="card p-12 text-center text-slate-400"
    >
      <p class="text-4xl mb-3">📋</p>
      <p class="font-medium">No tasks found.</p>
      <p class="text-sm mt-1">Create your first task or adjust the filters.</p>
    </div>

    <!-- Task grid -->
    <TransitionGroup
      v-else
      tag="div"
      class="grid gap-4 sm:grid-cols-2 lg:grid-cols-3"
      enter-from-class="opacity-0 scale-95"
      enter-active-class="transition-all duration-200"
      leave-active-class="transition-all duration-150"
      leave-to-class="opacity-0 scale-95"
    >
      <TaskCard
        v-for="task in taskStore.tasks"
        :key="task.id"
        :task="task"
        @edit="openEdit"
        @delete="openDelete"
        @status-change="handleStatusChange"
      />
    </TransitionGroup>

    <!-- Pagination -->
    <div v-if="taskStore.totalPages > 1" class="mt-6">
      <PaginationBar
        :page="taskStore.filter.page"
        :page-size="taskStore.filter.pageSize"
        :total-count="taskStore.totalCount"
        :total-pages="taskStore.totalPages"
        @change="taskStore.setPage($event)"
      />
    </div>

    <!-- Modals -->
    <TaskFormModal
      v-model="showFormModal"
      :task="editingTask"
      @save="handleSave"
    />

    <ConfirmDialog
      v-model="showDeleteModal"
      title="Delete Task"
      :message="`Are you sure you want to delete '${deletingTask?.title}'? This action cannot be undone.`"
      :loading="deleting"
      @confirm="handleDelete"
    />

    <CategoryFormModal
      v-model="showCategoryModal"
      @save="handleCreateCategory"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import type { Task, CreateTaskRequest, UpdateTaskRequest, CreateCategoryRequest } from '@/types'
import { TaskItemStatus } from '@/types'
import { useTaskStore } from '@/stores/taskStore'
import { useCategoryStore } from '@/stores/categoryStore'
import { useNotificationStore } from '@/stores/notificationStore'
import SummaryCards from '@/components/SummaryCards.vue'
import FilterBar from '@/components/FilterBar.vue'
import TaskCard from '@/components/TaskCard.vue'
import TaskFormModal from '@/components/TaskFormModal.vue'
import ConfirmDialog from '@/components/ConfirmDialog.vue'
import PaginationBar from '@/components/PaginationBar.vue'
import CategoryFormModal from '@/components/CategoryFormModal.vue'

const taskStore         = useTaskStore()
const categoryStore     = useCategoryStore()
const notificationStore = useNotificationStore()

const showFormModal     = ref(false)
const showDeleteModal   = ref(false)
const showCategoryModal = ref(false)
const editingTask       = ref<Task | null>(null)
const deletingTask      = ref<Task | null>(null)
const deleting          = ref(false)

onMounted(async () => {
  await Promise.all([
    taskStore.fetchTasks(),
    taskStore.fetchSummary(),
    categoryStore.fetchCategories()
  ])
})

function openCreate(): void {
  editingTask.value = null
  showFormModal.value = true
}

function openEdit(task: Task): void {
  editingTask.value = task
  showFormModal.value = true
}

function openDelete(task: Task): void {
  deletingTask.value = task
  showDeleteModal.value = true
}

async function handleSave(payload: CreateTaskRequest | UpdateTaskRequest): Promise<void> {
  try {
    if (editingTask.value) {
      await taskStore.updateTask(editingTask.value.id, payload as UpdateTaskRequest)
      notificationStore.success('Task updated successfully.')
    } else {
      await taskStore.createTask(payload as CreateTaskRequest)
      notificationStore.success('Task created successfully.')
    }
    showFormModal.value = false
    await taskStore.fetchSummary()
  } catch (err: unknown) {
    notificationStore.error((err as Error).message ?? 'Failed to save task.')
  }
}

async function handleDelete(): Promise<void> {
  if (!deletingTask.value) return
  deleting.value = true
  try {
    await taskStore.deleteTask(deletingTask.value.id)
    notificationStore.success('Task deleted.')
    showDeleteModal.value = false
  } catch (err: unknown) {
    notificationStore.error((err as Error).message ?? 'Failed to delete task.')
  } finally {
    deleting.value = false
  }
}

async function handleStatusChange(task: Task, status: TaskItemStatus): Promise<void> {
  if (task.status === status) return
  try {
    await taskStore.updateTaskStatus(task.id, status)
    notificationStore.success(`Task moved to ${status}.`)
  } catch (err: unknown) {
    notificationStore.error((err as Error).message ?? 'Failed to update status.')
  }
}

async function handleCreateCategory(payload: CreateCategoryRequest): Promise<void> {
  try {
    await categoryStore.createCategory(payload)
    notificationStore.success(`Category '${payload.name}' created.`)
    showCategoryModal.value = false
  } catch (err: unknown) {
    notificationStore.error((err as Error).message ?? 'Failed to create category.')
  }
}
</script>
