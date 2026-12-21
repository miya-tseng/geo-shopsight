<script setup lang="ts">
defineProps<{ label: string; value: number; highlight?: boolean; tone?: 'teal' | 'rose' | 'amber' | 'gray'; hint?: string }>()
</script>

<template>
  <div class="share-bar" :title="hint ?? `${label}：${value}%`">
    <span class="share-bar-label" :class="{ 'is-highlight': highlight }">{{ label }}</span>
    <span class="share-bar-track">
      <span class="share-bar-fill" :class="[`share-bar-fill--${tone ?? (highlight ? 'teal' : 'gray')}`]" :style="{ width: `${value}%` }" />
    </span>
    <span class="share-bar-value">{{ value }}%</span>
  </div>
</template>
