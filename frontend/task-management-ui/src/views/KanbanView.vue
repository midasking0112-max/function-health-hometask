<template>
  <div>
    <!-- Summary strip -->
    <SummaryCards :summary="taskStore.summary" class="mb-6" />

    <!-- Header row -->
    <div class="flex items-center justify-between mb-6">
      <h2 class="text-lg font-semibold text-slate-800">Kanban Board</h2>
      <button class="btn-primary" @click="openCreate">+ New Task</button>
    </div>

    <!-- Columns -->
    <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
      <KanbanColumn
        v-for="col in columns"
        :key="col.status"
        :title="col.title"
        :color="col.color"
        :tasks="taskStore.tasksByStatus[col.status]"
        :loading="taskStore.loading"
        @edit="openEdit"
        @delete="openDelete"
        @status-change="handleStatusChange"
      />
    </div>

    <!-- Modals -->
    <TaskFormModal v-model="showFormModal" :task="editingTask" @save="handleSave" />
    <ConfirmDialog
      v-model="showDeleteModal"
      title="Delete Task"
      :message="`Delete '${deletingTask?.title}'?`"
      :loading="deleting"
      @confirm="handleDelete"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import type { Task, CreateTaskRequest, UpdateTaskRequest } from '@/types'
import { TaskItemStatus } from '@/types'
import { useTaskStore } from '@/stores/taskStore'
import { useCategoryStore } from '@/stores/categoryStore'
import { useNotificationStore } from '@/stores/notificationStore'
import SummaryCards from '@/components/SummaryCards.vue'
import KanbanColumn from '@/components/KanbanColumn.vue'
import TaskFormModal from '@/components/TaskFormModal.vue'
import ConfirmDialog from '@/components/ConfirmDialog.vue'

const taskStore         = useTaskStore()
const categoryStore     = useCategoryStore()
const notificationStore = useNotificationStore()

const showFormModal   = ref(false)
const showDeleteModal = ref(false)
const editingTask     = ref<Task | null>(null)
const deletingTask    = ref<Task | null>(null)
const deleting        = ref(false)

const columns = [
  { status: TaskItemStatus.Todo,       title: 'To Do',       color: 'border-slate-400' },
  { status: TaskItemStatus.InProgress, title: 'In Progress', color: 'border-blue-400' },
  { status: TaskItemStatus.Done,       title: 'Done',        color: 'border-green-400' }
]

onMounted(async () => {
  await Promise.all([
    // Fetch all tasks (no pagination — Kanban shows everything)
    taskStore.fetchTasks({ pageSize: 100, page: 1, search: '', status: '', priority: '', categoryId: '' }),
    taskStore.fetchSummary(),
    categoryStore.fetchCategories()
  ])
})

function openCreate(): void { editingTask.value = null; showFormModal.value = true }
function openEdit(task: Task): void { editingTask.value = task; showFormModal.value = true }
function openDelete(task: Task): void { deletingTask.value = task; showDeleteModal.value = true }

async function handleSave(payload: CreateTaskRequest | UpdateTaskRequest): Promise<void> {
  try {
    if (editingTask.value) {
      await taskStore.updateTask(editingTask.value.id, payload as UpdateTaskRequest)
      notificationStore.success('Task updated.')
    } else {
      await taskStore.createTask(payload as CreateTaskRequest)
      notificationStore.success('Task created.')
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
    notificationStore.error((err as Error).message ?? 'Failed to delete.')
  } finally {
    deleting.value = false
  }
}

async function handleStatusChange(task: Task, status: TaskItemStatus): Promise<void> {
  if (task.status === status) return
  try {
    await taskStore.updateTaskStatus(task.id, status)
    notificationStore.success(`Moved to ${status}.`)
  } catch (err: unknown) {
    notificationStore.error((err as Error).message ?? 'Failed to update status.')
  }
}
</script>
