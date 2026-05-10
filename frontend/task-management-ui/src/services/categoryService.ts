import api from './api'
import type { Category, CreateCategoryRequest } from '@/types'

const BASE = '/api/v1/categories'

export async function getCategories(): Promise<Category[]> {
  const { data } = await api.get<Category[]>(BASE)
  return data
}

export async function getCategory(id: string): Promise<Category> {
  const { data } = await api.get<Category>(`${BASE}/${id}`)
  return data
}

export async function createCategory(payload: CreateCategoryRequest): Promise<Category> {
  const { data } = await api.post<Category>(BASE, payload)
  return data
}
