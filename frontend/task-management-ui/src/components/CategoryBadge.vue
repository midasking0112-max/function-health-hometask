<template>
  <span
    class="badge"
    :style="{ backgroundColor: color + '22', color }"
  >{{ name }}</span>
</template>

<script setup lang="ts">
defineProps<{ name: string; color: string }>()
</script>
