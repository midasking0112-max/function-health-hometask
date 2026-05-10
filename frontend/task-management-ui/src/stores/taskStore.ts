import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type {
  Task,
  TaskFilter,
  PagedResult,
  CreateTaskRequest,
  UpdateTaskRequest,
  TaskSummary
} from '@/types'
import { TaskItemStatus, TaskSortBy, SortDirection } from '@/types'
import * as taskService from '@/services/taskService'

export const useTaskStore = defineStore('tasks', () => {
  // ── State ──────────────────────────────────────────────────────────────────
  const tasks        = ref<Task[]>([])
  const totalCount   = ref(0)
  const totalPages   = ref(1)
  const loading      = ref(false)
  const summary      = ref<TaskSummary | null>(null)

  const filter = ref<TaskFilter>({
    page:       1,
    pageSize:   12,
    search:     '',
    status:     '',
    priority:   '',
    categoryId: '',
    overdueOnly: false,
    sortBy:     TaskSortBy.CreatedAt,
    sortDir:    SortDirection.Desc
  })

  // ── Computed ───────────────────────────────────────────────────────────────
  const tasksByStatus = computed(() => ({
    [TaskItemStatus.Todo]:       tasks.value.filter(t => t.status === TaskItemStatus.Todo),
    [TaskItemStatus.InProgress]: tasks.value.filter(t => t.status === TaskItemStatus.InProgress),
    [TaskItemStatus.Done]:       tasks.value.filter(t => t.status === TaskItemStatus.Done)
  }))

  // ── Actions ────────────────────────────────────────────────────────────────
  async function fetchTasks(newFilter?: Partial<TaskFilter>): Promise<void> {
    if (newFilter) {
      filter.value = { ...filter.value, ...newFilter }
    }

    loading.value = true
    try {
      const result: PagedResult<Task> = await taskService.getTasks(filter.value)
      tasks.value      = result.items
      totalCount.value = result.totalCount
      totalPages.value = result.totalPages
    } finally {
      loading.value = false
    }
  }

  async function fetchSummary(): Promise<void> {
    summary.value = await taskService.getTaskSummary()
  }

  async function createTask(payload: CreateTaskRequest): Promise<Task> {
    const task = await taskService.createTask(payload)
    // Prepend to list if on first page and no filters block it
    if (filter.value.page === 1) {
      tasks.value.unshift(task)
      if (tasks.value.length > filter.value.pageSize) tasks.value.pop()
    }
    totalCount.value++
    await fetchSummary()
    return task
  }

  async function updateTask(id: string, payload: UpdateTaskRequest): Promise<Task> {
    const updated = await taskService.updateTask(id, payload)
    const idx = tasks.value.findIndex(t => t.id === id)
    if (idx !== -1) tasks.value[idx] = updated
    return updated
  }

  async function updateTaskStatus(id: string, status: TaskItemStatus): Promise<void> {
    await taskService.updateTaskStatus(id, { status })
    const task = tasks.value.find(t => t.id === id)
    if (task) {
      task.status = status
      task.isOverdue = Boolean(
        task.dueDate &&
        new Date(task.dueDate) < new Date() &&
        status !== TaskItemStatus.Done
      )
    }
    await fetchSummary()
  }

  async function deleteTask(id: string): Promise<void> {
    await taskService.deleteTask(id)
    tasks.value      = tasks.value.filter(t => t.id !== id)
    totalCount.value = Math.max(0, totalCount.value - 1)
    await fetchSummary()
  }

  function setPage(page: number): Promise<void> {
    return fetchTasks({ page })
  }

  function resetFilter(): Promise<void> {
    return fetchTasks({
      page: 1, search: '', status: '', priority: '', categoryId: '',
      overdueOnly: false, sortBy: TaskSortBy.CreatedAt, sortDir: SortDirection.Desc
    })
  }

  return {
    tasks,
    totalCount,
    totalPages,
    loading,
    filter,
    summary,
    tasksByStatus,
    fetchTasks,
    fetchSummary,
    createTask,
    updateTask,
    updateTaskStatus,
    deleteTask,
    setPage,
    resetFilter
  }
})
