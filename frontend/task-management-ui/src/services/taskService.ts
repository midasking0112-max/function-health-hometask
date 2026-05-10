import api from './api'
import type {
  Task,
  TaskFilter,
  PagedResult,
  CreateTaskRequest,
  UpdateTaskRequest,
  UpdateTaskStatusRequest,
  TaskSummary
} from '@/types'

const BASE = '/api/v1/tasks'

function buildParams(filter: TaskFilter): Record<string, string | number | boolean> {
  const params: Record<string, string | number | boolean> = {
    page: filter.page,
    pageSize: filter.pageSize
  }
  if (filter.search)      params.search      = filter.search
  if (filter.status)      params.status      = filter.status
  if (filter.priority)    params.priority    = filter.priority
  if (filter.categoryId)  params.categoryId  = filter.categoryId
  if (filter.overdueOnly) params.overdueOnly = true
  if (filter.sortBy)      params.sortBy      = filter.sortBy
  if (filter.sortDir)     params.sortDir     = filter.sortDir
  return params
}

export async function getTasks(filter: TaskFilter): Promise<PagedResult<Task>> {
  const { data } = await api.get<PagedResult<Task>>(BASE, { params: buildParams(filter) })
  return data
}

export async function getTaskSummary(): Promise<TaskSummary> {
  const { data } = await api.get<TaskSummary>(`${BASE}/summary`)
  return data
}

export async function getTask(id: string): Promise<Task> {
  const { data } = await api.get<Task>(`${BASE}/${id}`)
  return data
}

export async function createTask(payload: CreateTaskRequest): Promise<Task> {
  const { data } = await api.post<Task>(BASE, payload)
  return data
}

export async function updateTask(id: string, payload: UpdateTaskRequest): Promise<Task> {
  const { data } = await api.put<Task>(`${BASE}/${id}`, payload)
  return data
}

export async function updateTaskStatus(id: string, payload: UpdateTaskStatusRequest): Promise<void> {
  await api.patch(`${BASE}/${id}/status`, payload)
}

export async function deleteTask(id: string): Promise<void> {
  await api.delete(`${BASE}/${id}`)
}
