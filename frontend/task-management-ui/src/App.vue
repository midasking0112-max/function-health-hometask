<template>
  <div class="min-h-screen flex flex-col bg-slate-50">
    <!-- Top nav -->
    <header class="bg-white border-b border-slate-200 shadow-sm">
      <div class="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 h-14 flex items-center justify-between">
        <!-- Brand -->
        <div class="flex items-center gap-2">
          <span class="text-xl">✅</span>
          <span class="text-base font-bold text-slate-800 tracking-tight">Task Manager</span>
        </div>

        <!-- Nav links -->
        <nav class="flex items-center gap-1">
          <RouterLink
            to="/tasks"
            class="px-3 py-1.5 rounded-lg text-sm font-medium transition-colors"
            :class="$route.name === 'tasks' ? 'bg-primary-100 text-primary-700' : 'text-slate-600 hover:bg-slate-100'"
          >📋 List</RouterLink>
          <RouterLink
            to="/kanban"
            class="px-3 py-1.5 rounded-lg text-sm font-medium transition-colors"
            :class="$route.name === 'kanban' ? 'bg-primary-100 text-primary-700' : 'text-slate-600 hover:bg-slate-100'"
          >📌 Kanban</RouterLink>
        </nav>
      </div>
    </header>

    <!-- Main content -->
    <main class="flex-1 max-w-7xl mx-auto w-full px-4 sm:px-6 lg:px-8 py-6">
      <RouterView />
    </main>

    <!-- Global notifications -->
    <NotificationToast />
  </div>
</template>

<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import NotificationToast from '@/components/NotificationToast.vue'
</script>
