<script setup lang="ts">
const config = useRuntimeConfig()
const session = useSessionStore()
const shopStore = useShopStore()

const signingIn = ref('')
const failure = ref('')

async function signIn(ownerId: string) {
  signingIn.value = ownerId
  failure.value = ''
  try {
    await session.signIn(ownerId)
    await shopStore.fetch()
  } catch (error) {
    failure.value = toErrorMessage(error)
  } finally {
    signingIn.value = ''
  }
}
</script>

<template>
  <section class="auth-card">
    <div class="brand" style="padding: 0">
      <BrandMark :size="38" />
      <span>
        <span class="brand-name">ShopSight</span>
        <span class="brand-sub">在地店家 AI 推薦健檢</span>
      </span>
    </div>
    <h1>附近這麼多家，AI 為什麼推薦隔壁？</h1>
    <p>檢查 ChatGPT、Gemini 等 AI 怎麼介紹你的店，找出講錯或缺少的資訊，告訴你去哪改。</p>

    <div v-if="failure" class="callout callout-rose" role="alert" style="margin-top: 16px">
      <i class="ph ph-warning-circle" aria-hidden="true" />
      <span>{{ failure }}</span>
    </div>

    <div class="workspace-options">
      <button
        v-for="owner in session.demoOwners"
        :key="owner.id"
        type="button"
        class="workspace-option"
        :disabled="!!signingIn"
        @click="signIn(owner.id)"
      >
        <span class="workspace-avatar" aria-hidden="true">{{ owner.label.slice(0, 1) }}</span>
        <span class="workspace-info">
          <b>{{ owner.label.split(' ')[0] }}</b>
          <small>{{ signingIn === owner.id ? '登入中…' : owner.label.split(' ').slice(1).join(' ') }}</small>
        </span>
        <i class="ph" :class="signingIn === owner.id ? 'ph-circle-notch spin' : 'ph-caret-right'" aria-hidden="true" />
      </button>
    </div>

    <p class="auth-note">
      <i class="ph ph-shield-check" aria-hidden="true" />
      <span>{{ config.public.apiMode === 'http' ? '店家資料來自 .NET 後端。標「示範」的店用固定假回答，不花額度；其他店會呼叫 SerpApi 取得真實 AI 回答。' : '兩個示範帳號的資料互相隔離。資料皆為虛構。' }}</span>
    </p>
  </section>
</template>
