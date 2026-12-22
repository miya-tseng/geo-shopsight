<script setup lang="ts">
import type { HealthCheck, HealthCheckSummary } from '#shared/types'
import { PLATFORMS, platformLabel } from '#shared/rules/labels'

const props = defineProps<{ check: HealthCheck; previous: HealthCheckSummary | null }>()

const problems = computed(() => uniqueProblems(props.check))
const highCount = computed(() => countBySeverity(problems.value).high)
const ranking = computed(() => visibilityRanking(props.check))
const you = computed(() => ranking.value.find((shop) => shop.isYou) ?? null)
const previousVisibility = computed(() => props.previous?.ranking.find((shop) => shop.name === props.check.shopName)?.visibility ?? null)

const checkedAt = computed(() => new Date(props.check.createdAt).toLocaleString('zh-TW', { dateStyle: 'medium', timeStyle: 'short' }))

const headline = computed(() => conclusion(props.check, PLATFORMS.map((platform) => platform.value), platformLabel))

function change(current: number | null | undefined, before: number | null | undefined): { text: string; tone: string } | null {
  if (current === null || current === undefined || before === null || before === undefined) {
    return null
  }
  const difference = current - before
  return { text: `比上次 ${difference > 0 ? '+' : ''}${difference}%`, tone: difference > 0 ? 'text-teal' : difference < 0 ? 'text-rose' : 'muted' }
}

const visibilityChange = computed(() => change(you.value?.visibility, previousVisibility.value))
const accuracyChange = computed(() => change(props.check.accuracyRate, props.previous?.accuracyRate))
</script>

<template>
  <section class="report-hero" :class="{ 'report-hero--ok': problems.length === 0 }">
    <div class="report-hero-main">
      <span class="report-hero-meta">{{ checkedAt }} 健檢・在{{ check.location }}提問</span>
      <h2>{{ headline }}</h2>
      <p class="muted">{{ problems.length === 0 ? '建議每個月重新健檢一次，或改了店家資料後再檢查。' : `共 ${problems.length} 項要修正${highCount > 0 ? `，其中 ${highCount} 項會讓客人白跑` : ''}。修正清單會告訴你要改哪篇文章、改成什麼。` }}</p>
      <NuxtLink v-if="problems.length > 0" to="/fix" class="btn btn-dark">開始修正<i class="ph ph-arrow-right" aria-hidden="true" /></NuxtLink>
    </div>
    <dl class="report-hero-stats">
      <div>
        <dt>能見度</dt>
        <dd>{{ you?.visibility ?? 0 }}<small>%</small></dd>
        <span v-if="visibilityChange" :class="visibilityChange.tone">{{ visibilityChange.text }}</span>
        <span v-else class="muted">客人沒指名你時，AI 提到你的比例</span>
      </div>
      <div>
        <dt>能見度排名</dt>
        <dd>#{{ you?.rank ?? '—' }}<small> / {{ ranking.length }} 家</small></dd>
        <span class="muted">和 AI 推薦的其他店家比</span>
      </div>
      <div>
        <dt>講對率</dt>
        <dd>{{ check.accuracyRate ?? '—' }}<small>%</small></dd>
        <span v-if="accuracyChange" :class="accuracyChange.tone">{{ accuracyChange.text }}</span>
        <span v-else class="muted">客人指名問你時，AI 完全講對的比例</span>
      </div>
    </dl>
    <RecommendationMatrix :check="check" />
  </section>
</template>
