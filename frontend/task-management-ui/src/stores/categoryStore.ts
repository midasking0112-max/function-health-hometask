import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Category, CreateCategoryRequest } from '@/types'
import * as categoryService from '@/services/categoryService'

export const useCategoryStore = defineStore('categories', () => {
  const categories = ref<Category[]>([])
  const loading    = ref(false)

  async function fetchCategories(): Promise<void> {
    loading.value = true
    try {
      categories.value = await categoryService.getCategories()
    } finally {
      loading.value = false
    }
  }

  async function createCategory(payload: CreateCategoryRequest): Promise<Category> {
    const category = await categoryService.createCategory(payload)
    categories.value.push(category)
    categories.value.sort((a, b) => a.name.localeCompare(b.name))
    return category
  }

  return { categories, loading, fetchCategories, createCategory }
})
