<script setup lang="ts">
const session = useSessionStore()
const shopStore = useShopStore()
const fixStore = useFixStore()
const health = useHealthStore()
const route = useRoute()
const router = useRouter()

const config = useRuntimeConfig()
const pageTitle = computed(() => (route.meta.title as string | undefined) ?? '')
const shopInitial = computed(() => shopStore.shop?.name.slice(0, 1) ?? '')
watch(
  () => session.signedIn,
  (signedIn) => {
    if (signedIn) {
      if (!shopStore.shop) {
        shopStore.fetch()
      }
    }
  },
  { immediate: true },
)

const resetState = ref<'idle' | 'confirming' | 'resetting'>('idle')
const resetError = ref('')
let confirmTimer: ReturnType<typeof setTimeout> | undefined

async function resetDemoShop() {
  resetError.value = ''
  if (resetState.value === 'idle') {
    resetState.value = 'confirming'
    confirmTimer = setTimeout(() => (resetState.value = 'idle'), 4000)
    return
  }
  if (resetState.value !== 'confirming') {
    return
  }
  clearTimeout(confirmTimer)
  resetState.value = 'resetting'
  try {
    await shopStore.resetDemo()
    health.reset()
    fixStore.reset()
    if (route.path === '/') {
      await health.load()
    } else {
      await router.push('/')
    }
  } catch (error) {
    resetError.value = toErrorMessage(error)
  } finally {
    resetState.value = 'idle'
  }
}

async function switchAccount() {
  await session.signOut()
  shopStore.reset()
  health.reset()
  fixStore.reset()
  await router.push('/')
}
</script>

<template>
  <div v-if="session.signedIn" class="app-shell">
    <aside class="sidebar">
      <NuxtLink to="/" class="brand" aria-label="ShopSight 首頁">
        <BrandMark />
        <span>
          <span class="brand-name">ShopSight</span>
          <span class="brand-sub">在地店家 AI 推薦健檢</span>
        </span>
      </NuxtLink>

      <div class="workspace-box">
        <span class="workspace-avatar" aria-hidden="true">{{ shopInitial }}</span>
        <span class="workspace-info">
          <b>{{ shopStore.shop?.name }}</b>
          <small>{{ shopStore.shop?.category }}・{{ shopStore.shop?.district }}</small>
        </span>
      </div>

      <nav aria-label="主選單">
        <div class="nav-section-label">工作區</div>
        <ul class="nav-list">
          <li>
            <NuxtLink to="/" class="nav-item">
              <span class="nav-item-left"><i class="ph ph-chart-bar nav-icon" aria-hidden="true" />健檢報告</span>
            </NuxtLink>
          </li>
          <li>
            <NuxtLink to="/sources" class="nav-item">
              <span class="nav-item-left"><i class="ph ph-link nav-icon" aria-hidden="true" />來源分析</span>
            </NuxtLink>
          </li>
          <li>
            <NuxtLink to="/fix" class="nav-item">
              <span class="nav-item-left"><i class="ph ph-wrench nav-icon" aria-hidden="true" />修正清單</span>
            </NuxtLink>
          </li>
          <li>
            <NuxtLink to="/shop" class="nav-item">
              <span class="nav-item-left"><i class="ph ph-storefront nav-icon" aria-hidden="true" />店家資料</span>
            </NuxtLink>
          </li>
        </ul>
      </nav>

      <div class="sidebar-footer">
        <button
          v-if="shopStore.shop?.isDemo"
          type="button"
          class="btn btn-sm"
          :disabled="resetState === 'resetting'"
          title="刪除示範店的所有健檢紀錄，店家資料回到預設值"
          @click="resetDemoShop"
        >
          <i class="ph ph-arrow-counter-clockwise" aria-hidden="true" />{{ resetState === 'confirming' ? '再按一次確認重設' : resetState === 'resetting' ? '重設中…' : '重設示範店' }}
        </button>
        <span v-if="resetError" class="footer-note" role="alert">{{ resetError }}</span>
        <button type="button" class="btn btn-sm" @click="switchAccount">
          <i class="ph ph-arrows-left-right" aria-hidden="true" />切換帳號
        </button>
        <span class="footer-note">{{ config.public.apiMode === 'http' ? 'Prototype：示範店為假資料，其他店家為真實 AI 回答。' : 'Prototype：資料皆為虛構。' }}</span>
      </div>
    </aside>

    <div class="main-wrap">
      <header class="topbar">
        <div class="breadcrumb">
          <span>{{ shopStore.shop?.name }}</span>
          <span>/</span>
          <strong>{{ pageTitle }}</strong>
        </div>
        <div class="topbar-right">
          <span class="pill pill-gray"><i class="ph ph-flask" aria-hidden="true" />{{ config.public.apiMode === 'mock' ? 'Mock API' : '.NET API' }}</span>
        </div>
      </header>
      <main class="page-content">
        <NuxtPage />
      </main>
    </div>
  </div>

  <NuxtPage v-else />
</template>
