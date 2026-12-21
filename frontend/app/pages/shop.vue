<script setup lang="ts">
definePageMeta({ title: '店家資料' })

const shopStore = useShopStore()
</script>

<template>
  <div>
    <div class="page-header">
      <div>
        <h1>店家資料</h1>
        <p>AI 的回答會拿這份資料逐項比對，請以店內實際狀況為準。</p>
      </div>
    </div>

    <div v-if="shopStore.loading" class="card">
      <div class="skeleton" style="width: 40%" />
      <div class="skeleton" />
    </div>
    <div v-else-if="shopStore.error" class="callout callout-rose" role="alert">
      <i class="ph ph-warning-circle" aria-hidden="true" />
      <span>{{ shopStore.error }}</span>
      <button type="button" class="btn btn-sm" style="margin-left: auto" @click="shopStore.fetch()">重試</button>
    </div>
    <ShopForm v-else-if="shopStore.shop" :key="shopStore.shop.id" :shop="shopStore.shop" />
  </div>
</template>
