<script setup lang="ts">
import type { HealthCheck, HealthCheckSummary, SourceStance } from '#shared/types'
import { PLATFORMS, SOURCE_STANCE_LABELS, SOURCE_TYPE_LABELS, platformLabel } from '#shared/rules/labels'

const props = defineProps<{ check: HealthCheck; history: HealthCheckSummary[] }>()

const ranking = computed(() => visibilityRanking(props.check))
const previous = computed(() => props.history[1] ?? null)
const platforms = computed(() => platformStats(props.check, PLATFORMS.map((platform) => platform.value)))
const bestPlatform = computed(() => [...platforms.value].sort((a, b) => (b.mentionRate ?? -1) - (a.mentionRate ?? -1))[0] ?? null)
const byType = computed(() => citationShares(props.check, (reference) => reference.type))
const byStance = computed(() => citationShares(props.check, (reference) => reference.stance))
const trend = computed(() =>
  [...props.history].reverse().map((summary) => ({
    label: new Date(summary.createdAt).toLocaleString('zh-TW', { month: 'numeric', day: 'numeric', hour: '2-digit', minute: '2-digit', hour12: false }),
    value: summary.ranking.find((shop) => shop.name === props.check.shopName)?.visibility ?? 0,
  })),
)

const STANCE_TONES: Record<SourceStance, 'teal' | 'rose' | 'amber'> = { correct: 'teal', incorrect: 'rose', missing: 'amber' }

function change(name: string, current: number): number | null {
  const before = previous.value?.ranking.find((shop) => shop.name === name)
  return before ? current - before.visibility : null
}

function changeText(value: number | null): string {
  return value === null ? '—' : `${value > 0 ? '▲ +' : value < 0 ? '▼ ' : ''}${value}%`
}

function changeTone(value: number | null): string {
  return value === null || value === 0 ? 'muted' : value > 0 ? 'text-teal' : 'text-rose'
}

function cell(value: number | null): string {
  return value === null ? '—' : `${value}%`
}
</script>

<template>
  <div class="overview-grid">
    <section class="card">
      <div class="card-head">
        <div>
          <div class="card-title">能見度排名</div>
          <div class="card-sub">客人沒指名店家時，AI 回答中提到各店的比例</div>
        </div>
      </div>
      <ol class="rank-list">
        <li v-for="shop in ranking" :key="shop.name" :class="{ 'is-you': shop.isYou }">
          <span class="rank-num">{{ shop.rank }}</span>
          <span class="rank-name">{{ shop.name }}<span v-if="shop.isYou" class="pill pill-teal">你</span></span>
          <span class="share-bar-track"><span class="share-bar-fill" :class="shop.isYou ? 'share-bar-fill--teal' : 'share-bar-fill--gray'" :style="{ width: `${shop.visibility}%` }" /></span>
          <span class="rank-value">{{ shop.visibility }}%</span>
          <span class="rank-change" :class="changeTone(change(shop.name, shop.visibility))">{{ changeText(change(shop.name, shop.visibility)) }}</span>
        </li>
      </ol>
    </section>

    <section class="card">
      <div class="card-head">
        <div>
          <div class="card-title">能見度趨勢</div>
          <div class="card-sub">每次健檢一個點；照修正清單改完後重新健檢，看有沒有上升</div>
        </div>
      </div>
      <TrendChart v-if="trend.length > 1" :points="trend" unit="%" />
      <div v-else class="trend-empty">
        <i class="ph ph-chart-line-up" aria-hidden="true" />
        <span>健檢兩次以上才會出現趨勢。<br>照修正清單改完後，回來按「重新健檢」。</span>
      </div>
    </section>

    <section class="card">
      <div class="card-head">
        <div>
          <div class="card-title">各 AI 平台表現</div>
          <div class="card-sub">每個平台分開計算，找出最該優先處理的平台</div>
        </div>
        <div v-if="bestPlatform" class="card-head-note">
          <span class="muted">最常推薦你</span>
          <strong>{{ platformLabel(bestPlatform.platform) }}</strong>
        </div>
      </div>
      <table class="data-table">
        <thead>
          <tr>
            <th scope="col">平台</th>
            <th scope="col" title="客人沒指名你時，AI 提到你的比例">能見度</th>
            <th scope="col" title="客人指名問你時，AI 完全講對的比例">講對率</th>
            <th scope="col" title="回答有引用你的 Google 地圖或 IG 的比例">引用自家</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="stat in platforms" :key="stat.platform">
            <th scope="row">{{ platformLabel(stat.platform) }}</th>
            <td :class="{ 'text-rose': stat.mentionRate === 0 }">{{ cell(stat.mentionRate) }}</td>
            <td>{{ cell(stat.accuracyRate) }}</td>
            <td>{{ cell(stat.ownCitationRate) }}</td>
          </tr>
        </tbody>
      </table>
    </section>

    <section class="card">
      <div class="card-head">
        <div>
          <div class="card-title">AI 引用的來源</div>
          <div class="card-sub">所有回答引用的網頁，依類型與內容加總</div>
        </div>
        <NuxtLink to="/sources" class="btn btn-sm">看是哪些文章<i class="ph ph-arrow-right" aria-hidden="true" /></NuxtLink>
      </div>
      <div class="source-split">
        <div>
          <div class="section-mini">哪類網站</div>
          <div class="share-list">
            <ShareBar v-for="item in byType" :key="item.key" :label="SOURCE_TYPE_LABELS[item.key]" :value="item.percent" tone="gray" :hint="`${SOURCE_TYPE_LABELS[item.key]}：${item.count} 次引用，占 ${item.percent}%`" />
          </div>
        </div>
        <div>
          <div class="section-mini">怎麼寫你</div>
          <div class="share-list">
            <ShareBar v-for="item in byStance" :key="item.key" :label="SOURCE_STANCE_LABELS[item.key]" :value="item.percent" :tone="STANCE_TONES[item.key]" :hint="`${SOURCE_STANCE_LABELS[item.key]}：${item.count} 次引用，占 ${item.percent}%`" />
          </div>
        </div>
      </div>
    </section>
  </div>
</template>
