<script setup lang="ts">
withDefaults(defineProps<{ size?: number }>(), { size: 34 })

const gradientId = `ss-bg-${useId()}`
</script>

<template>
  <svg :width="size" :height="size" viewBox="0 0 48 48" fill="none" aria-hidden="true" class="brand-mark">
    <defs>
      <linearGradient :id="gradientId" x1="6" y1="4" x2="42" y2="46" gradientUnits="userSpaceOnUse">
        <stop offset="0" stop-color="#4fb19d" />
        <stop offset="1" stop-color="#1f5f53" />
      </linearGradient>
    </defs>
    <rect width="48" height="48" rx="13" :fill="`url(#${gradientId})`" />
    <path
      d="M23 10.5c-6.35 0-11.5 4.98-11.5 11.2 0 7.9 9.5 16.4 10.6 17.35a1.4 1.4 0 0 0 1.8 0C25 38.1 34.5 29.6 34.5 21.7c0-6.22-5.15-11.2-11.5-11.2z"
      fill="#fff"
    />
    <circle cx="23" cy="21.6" r="5.4" fill="#2d7d6d" />
    <circle cx="24.9" cy="19.7" r="1.7" fill="#fff" />
    <path d="M36.5 6.5l1.15 3.1 3.1 1.15-3.1 1.15-1.15 3.1-1.15-3.1-3.1-1.15 3.1-1.15z" fill="#fff" />
  </svg>
</template>
