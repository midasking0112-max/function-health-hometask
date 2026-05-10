import { describe, it, expect, beforeEach, vi } from 'vitest'
import { setActivePinia, createPinia } from 'pinia'
import { useTaskStore } from '@/stores/taskStore'
import * as taskService from '@/services/taskService'
import type { Task, PagedResult, TaskSummary } from '@/types'
import { TaskItemStatus, Priority } from '@/types'

const makeTask = (overrides: Partial<Task> = {}): Task => ({
  id: crypto.randomUUID(),
  title: 'Sample Task',
  status: TaskItemStatus.Todo,
  priority: Priority.Medium,
  createdAt: new Date().toISOString(),
  updatedAt: new Date().toISOString(),
  isOverdue: false,
  ...overrides
})

const makePagedResult = (tasks: Task[]): PagedResult<Task> => ({
  items: tasks,
  totalCount: tasks.length,
  page: 1,
  pageSize: 12,
  totalPages: 1,
  hasPreviousPage: false,
  hasNextPage: false
})

const makeSummary = (): TaskSummary => ({
  total: 1, todo: 1, inProgress: 0, done: 0, overdue: 0
})

describe('taskStore', () => {
  beforeEach(() => {
    setActivePinia(createPinia())
    vi.restoreAllMocks()
  })

  it('fetchTasks populates tasks and totalCount', async () => {
    const task = makeTask({ title: 'Fetched Task' })
    vi.spyOn(taskService, 'getTasks').mockResolvedValue(makePagedResult([task]))
    vi.spyOn(taskService, 'getTaskSummary').mockResolvedValue(makeSummary())

    const store = useTaskStore()
    await store.fetchTasks()

    expect(store.tasks).toHaveLength(1)
    expect(store.tasks[0].title).toBe('Fetched Task')
    expect(store.totalCount).toBe(1)
  })

  it('loading is true during fetch and false after', async () => {
    let resolveFetch!: (v: PagedResult<Task>) => void
    vi.spyOn(taskService, 'getTasks').mockReturnValue(
      new Promise(r => { resolveFetch = r })
    )

    const store = useTaskStore()
    const fetchPromise = store.fetchTasks()
    expect(store.loading).toBe(true)

    resolveFetch(makePagedResult([]))
    await fetchPromise
    expect(store.loading).toBe(false)
  })

  it('deleteTask removes the task from state', async () => {
    const task = makeTask()
    vi.spyOn(taskService, 'getTasks').mockResolvedValue(makePagedResult([task]))
    vi.spyOn(taskService, 'getTaskSummary').mockResolvedValue(makeSummary())
    vi.spyOn(taskService, 'deleteTask').mockResolvedValue()

    const store = useTaskStore()
    await store.fetchTasks()
    await store.deleteTask(task.id)

    expect(store.tasks).toHaveLength(0)
    expect(store.totalCount).toBe(0)
  })

  it('updateTaskStatus updates status in-place', async () => {
    const task = makeTask({ status: TaskItemStatus.Todo })
    vi.spyOn(taskService, 'getTasks').mockResolvedValue(makePagedResult([task]))
    vi.spyOn(taskService, 'getTaskSummary').mockResolvedValue(makeSummary())
    vi.spyOn(taskService, 'updateTaskStatus').mockResolvedValue()

    const store = useTaskStore()
    await store.fetchTasks()
    await store.updateTaskStatus(task.id, TaskItemStatus.Done)

    expect(store.tasks[0].status).toBe(TaskItemStatus.Done)
  })

  it('tasksByStatus groups tasks correctly', async () => {
    const todo       = makeTask({ status: TaskItemStatus.Todo })
    const inProgress = makeTask({ status: TaskItemStatus.InProgress })
    const done       = makeTask({ status: TaskItemStatus.Done })

    vi.spyOn(taskService, 'getTasks').mockResolvedValue(makePagedResult([todo, inProgress, done]))
    vi.spyOn(taskService, 'getTaskSummary').mockResolvedValue(makeSummary())

    const store = useTaskStore()
    await store.fetchTasks()

    expect(store.tasksByStatus[TaskItemStatus.Todo]).toHaveLength(1)
    expect(store.tasksByStatus[TaskItemStatus.InProgress]).toHaveLength(1)
    expect(store.tasksByStatus[TaskItemStatus.Done]).toHaveLength(1)
  })
})
