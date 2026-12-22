<script setup lang="ts">
import { SOURCE_TYPE_LABELS } from '#shared/rules/labels'

definePageMeta({ title: '來源分析' })

const health = useHealthStore()

const impacts = computed(() => (health.latest ? sourceImpacts(health.latest) : []))
const sections = computed(() => [
  {
    key: 'incorrect',
    title: '寫錯你的來源',
    description: 'AI 引用了這些網頁，才會講錯。請作者更新，或在你能改的地方寫清楚正確資訊。',
    action: '請作者更新內容；同時在 Google 地圖、IG 寫上正確資訊',
    items: impacts.value.filter((impact) => impact.reference.stance === 'incorrect'),
  },
  {
    key: 'missing',
    title: '只推競品的來源',
    description: 'AI 推薦店家時引用了這些網頁，但裡面沒有你，只有競品。',
    action: '爭取被收錄：提供店家資訊給作者，或邀請來店體驗',
    items: impacts.value.filter((impact) => impact.reference.stance === 'missing'),
  },
  {
    key: 'correct',
    title: '寫對你的來源',
    description: '這些網頁資訊正確，記得持續更新。',
    action: '',
    items: impacts.value.filter((impact) => impact.reference.stance === 'correct'),
  },
])

onMounted(() => health.load())
</script>

<template>
  <div>
    <div class="page-header">
      <div>
        <h1>來源分析</h1>
        <p>AI 回答時引用了哪些網頁，這些網頁怎麼寫你。影響越多題的排越前面，處理一次效果最大。</p>
      </div>
    </div>

    <div v-if="health.loading" class="card">
      <div class="skeleton" style="width: 50%" />
      <div class="skeleton" />
    </div>
    <section v-else-if="!health.latest" class="card empty-state">
      <i class="ph ph-link" aria-hidden="true" />
      <strong>還沒有健檢資料</strong>
      <NuxtLink to="/" class="btn btn-sm" style="margin-top: 8px">前往健檢報告</NuxtLink>
    </section>
    <template v-else>
      <section v-for="section in sections" :key="section.key" class="card source-section">
        <div class="card-head">
          <div>
            <div class="card-title">{{ section.title }}<span class="muted">（{{ section.items.length }}）</span></div>
            <div class="card-sub">{{ section.description }}</div>
          </div>
        </div>
        <p v-if="section.items.length === 0" class="muted">沒有</p>
        <ul v-else class="source-list">
          <li v-for="impact in section.items" :key="impact.reference.id" class="source-row" :class="`source-row--${section.key}`">
            <div class="source-main">
              <div class="source-title">
                <span class="pill pill-gray">{{ SOURCE_TYPE_LABELS[impact.reference.type] }}</span>
                <strong>{{ impact.reference.site }}</strong>
                <a :href="impact.reference.link" target="_blank" rel="noopener noreferrer">{{ impact.reference.title }}</a>
                <span v-if="impact.reference.year" class="muted">{{ impact.reference.year }}</span>
              </div>
              <p class="source-note">
                {{ impact.reference.note }}
                <template v-if="section.key === 'missing'">・推薦了 {{ impact.reference.rivals.join('、') }}</template>
              </p>
              <p v-if="section.action" class="source-action"><i class="ph ph-arrow-bend-down-right" aria-hidden="true" />{{ section.action }}</p>
            </div>
            <div class="source-impact">
              <strong>影響 {{ impact.questions.length }} 題</strong>
              <span class="muted">{{ impact.questions.map((question) => question.label).join('、') }}</span>
            </div>
          </li>
        </ul>
      </section>
      <div class="form-actions" style="border: 0">
        <NuxtLink to="/fix" class="btn btn-dark">開始修正<i class="ph ph-arrow-right" aria-hidden="true" /></NuxtLink>
      </div>
    </template>
  </div>
</template>
