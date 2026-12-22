<script setup lang="ts">
import { PLATFORMS } from '#shared/rules/labels'

const config = useRuntimeConfig()

const route = useRoute()
const router = useRouter()
const health = useHealthStore()
const selectedId = ref<string | null>(null)
const view = ref<'overview' | 'answers'>('overview')
const views: { value: 'overview' | 'answers'; label: string }[] = [
  { value: 'overview', label: '數據總覽' },
  { value: 'answers', label: '逐題看回答' },
]

const rows = computed(() => (health.latest ? groupByQuestion(health.latest) : []))
const selectedRow = computed(() => rows.value.find((row) => row.question.id === selectedId.value) ?? null)

watch(
  rows,
  (current) => {
    if (!current.some((row) => row.question.id === selectedId.value)) {
      selectedId.value = (current.find((row) => row.problemCount > 0) ?? current[0])?.question.id ?? null
    }
  },
  { immediate: true },
)

async function run() {
  selectedId.value = null
  await health.run()
}

onMounted(async () => {
  if (route.query.run) {
    await router.replace({ query: {} })
    await run()
    return
  }
  await health.load()
})
</script>

<template>
  <div>
    <div class="page-header">
      <div>
        <h1>健檢報告</h1>
        <p>用客人常問的問題，分別去問 {{ PLATFORMS.map((platform) => platform.label).join('、') }}，再和店家資料逐項比對。</p>
      </div>
      <div v-if="health.latest || health.running" class="header-actions">
        <button type="button" class="btn btn-primary" :disabled="health.running" @click="run">
          <i class="ph" :class="health.running ? 'ph-circle-notch spin' : 'ph-arrow-clockwise'" aria-hidden="true" />
          {{ health.running ? '正在問 AI…' : '重新健檢' }}
        </button>
      </div>
    </div>

    <div v-if="health.error" class="callout callout-rose" role="alert" style="margin-bottom: 16px">
      <i class="ph ph-warning-circle" aria-hidden="true" />
      <span>{{ health.error }}</span>
    </div>

    <div v-if="health.loading || health.running" class="card">
      <p class="muted" style="margin-bottom: 12px">{{ health.running ? (config.public.apiMode === 'http' ? '正在把每個問題拿去問 AI；示範店幾秒完成，真實店家約需 2～4 分鐘，請不要關閉頁面…' : '正在把每個問題拿去問 4 個 AI，約需幾秒…') : '載入中…' }}</p>
      <div class="skeleton" style="width: 60%" />
      <div class="skeleton" />
      <div class="skeleton" style="width: 80%" />
    </div>

    <section v-else-if="!health.latest" class="card onboarding">
      <h2>開始第一次健檢</h2>
      <p class="muted">看看客人問 AI 時，AI 會不會推薦你的店、有沒有講錯。</p>
      <ol class="onboarding-steps">
        <li>
          <span class="step-num">1</span>
          <div>
            <strong>確認店家資料</strong>
            <p class="muted">營業時間、公休日、訂位、用餐限時、價位，是判斷 AI 有沒有講錯的依據。</p>
          </div>
          <NuxtLink to="/shop" class="btn btn-sm">檢查資料</NuxtLink>
        </li>
        <li>
          <span class="step-num">2</span>
          <div>
            <strong>開始健檢</strong>
            <p class="muted">系統會自動去問 4 個 AI，約需幾秒。</p>
          </div>
          <button type="button" class="btn btn-sm btn-primary" @click="run"><i class="ph ph-magnifying-glass" aria-hidden="true" />開始健檢</button>
        </li>
      </ol>
    </section>

    <template v-else>
      <ReportSummary :check="health.latest" :previous="health.previous" />
      <div class="report-tabs">
        <SegmentedControl v-model="view" :options="views" label="報告檢視" />
      </div>
      <ReportOverview v-if="view === 'overview'" :check="health.latest" :history="health.history" />
      <div v-else class="report-split">
        <QuestionNav v-model:selected-id="selectedId" :rows="rows" />
        <AnswerPanel v-if="selectedRow" :key="selectedRow.question.id" :row="selectedRow" />
      </div>
    </template>
  </div>
</template>
