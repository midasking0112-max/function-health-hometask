// ─── Enums ────────────────────────────────────────────────────────────────────
// Must match the server-side enum names exactly (JsonStringEnumConverter)

export enum TaskItemStatus {
  Todo = 'Todo',
  InProgress = 'InProgress',
  Done = 'Done'
}

export enum Priority {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

// ─── Domain DTOs ──────────────────────────────────────────────────────────────

export interface Task {
  id: string
  title: string
  description?: string
  status: TaskItemStatus
  priority: Priority
  dueDate?: string
  categoryId?: string
  categoryName?: string
  categoryColor?: string
  createdAt: string
  updatedAt: string
  isOverdue: boolean
}

export interface Category {
  id: string
  name: string
  color: string
  taskCount: number
  createdAt: string
}

// ─── Request payloads ─────────────────────────────────────────────────────────

export interface CreateTaskRequest {
  title: string
  description?: string
  priority: Priority
  dueDate?: string
  categoryId?: string
}

export interface UpdateTaskRequest {
  title: string
  description?: string
  priority: Priority
  dueDate?: string
  categoryId?: string
}

export interface UpdateTaskStatusRequest {
  status: TaskItemStatus
}

export interface CreateCategoryRequest {
  name: string
  color: string
}

export enum TaskSortBy {
  CreatedAt = 'CreatedAt',
  DueDate   = 'DueDate',
  Priority  = 'Priority',
  Title     = 'Title'
}

export enum SortDirection {
  Asc  = 'Asc',
  Desc = 'Desc'
}

// ─── Pagination ───────────────────────────────────────────────────────────────

export interface PagedResult<T> {
  items: T[]
  totalCount: number
  page: number
  pageSize: number
  totalPages: number
  hasPreviousPage: boolean
  hasNextPage: boolean
}

export interface TaskFilter {
  search?: string
  status?: TaskItemStatus | ''
  priority?: Priority | ''
  categoryId?: string
  overdueOnly?: boolean
  sortBy?: TaskSortBy
  sortDir?: SortDirection
  page: number
  pageSize: number
}

// ─── UI helpers ───────────────────────────────────────────────────────────────

export interface Notification {
  id: string
  type: 'success' | 'error' | 'warning' | 'info'
  message: string
}

export interface TaskSummary {
  total: number
  todo: number
  inProgress: number
  done: number
  overdue: number
}
