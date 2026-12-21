<script setup lang="ts">
const props = defineProps<{ points: { label: string; value: number }[]; unit: string }>()

const WIDTH = 520
const HEIGHT = 180
const PAD = { top: 12, right: 16, bottom: 26, left: 34 }

const hovered = ref<number | null>(null)

const maxValue = computed(() => Math.max(20, Math.ceil(Math.max(...props.points.map((point) => point.value)) / 10) * 10))
const ticks = computed(() => [0, maxValue.value / 2, maxValue.value])

function x(index: number): number {
  const span = WIDTH - PAD.left - PAD.right
  return props.points.length === 1 ? PAD.left + span / 2 : PAD.left + (span * index) / (props.points.length - 1)
}

function y(value: number): number {
  return PAD.top + (HEIGHT - PAD.top - PAD.bottom) * (1 - value / maxValue.value)
}

function anchor(index: number): 'start' | 'middle' | 'end' {
  if (props.points.length === 1) {
    return 'middle'
  }
  return index === 0 ? 'start' : index === props.points.length - 1 ? 'end' : 'middle'
}

const path = computed(() => props.points.map((point, index) => `${index === 0 ? 'M' : 'L'}${x(index)},${y(point.value)}`).join(' '))
</script>

<template>
  <div class="trend">
    <svg :viewBox="`0 0 ${WIDTH} ${HEIGHT}`" role="img" :aria-label="points.map((point) => `${point.label} ${point.value}${unit}`).join('，')">
      <g v-for="tick in ticks" :key="tick">
        <line class="trend-grid" :x1="PAD.left" :x2="WIDTH - PAD.right" :y1="y(tick)" :y2="y(tick)" />
        <text class="trend-axis" :x="PAD.left - 8" :y="y(tick) + 4" text-anchor="end">{{ tick }}</text>
      </g>
      <path class="trend-line" :d="path" />
      <g v-for="(point, index) in points" :key="index" @mouseenter="hovered = index" @mouseleave="hovered = null">
        <circle class="trend-hit" :cx="x(index)" :cy="y(point.value)" r="14" />
        <circle class="trend-dot" :class="{ 'is-last': index === points.length - 1 }" :cx="x(index)" :cy="y(point.value)" r="4.5" />
        <text class="trend-axis" :x="x(index)" :y="HEIGHT - 6" :text-anchor="anchor(index)">{{ point.label }}</text>
      </g>
    </svg>
    <div v-if="hovered !== null" class="trend-tip" :style="{ left: `${(x(hovered) / WIDTH) * 100}%`, top: `${(y(points[hovered]!.value) / HEIGHT) * 100}%` }">
      {{ points[hovered]!.label }}・{{ points[hovered]!.value }}{{ unit }}
    </div>
  </div>
</template>
