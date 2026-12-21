<script setup lang="ts">
import type { Severity } from '#shared/types'

const props = defineProps<{ severity: Severity | null }>()

const styles: Record<Severity | 'ok', { label: string; tone: string; icon: string }> = {
  high: { label: '高', tone: 'pill-rose', icon: 'ph-warning-octagon' },
  medium: { label: '中', tone: 'pill-amber', icon: 'ph-warning' },
  low: { label: '低', tone: 'pill-indigo', icon: 'ph-info' },
  ok: { label: '正確', tone: 'pill-teal', icon: 'ph-check-circle' },
}

const style = computed(() => styles[props.severity ?? 'ok'])
</script>

<template>
  <span class="pill" :class="style.tone">
    <i class="ph" :class="style.icon" aria-hidden="true" />
    {{ severity ? `嚴重度 ${style.label}` : style.label }}
  </span>
</template>
