<script setup lang="ts">
definePageMeta({ title: '健檢報告' })

const session = useSessionStore()
</script>

<template>
  <div v-if="!session.signedIn" class="auth-page">
    <SignInCard />
  </div>
  <HealthReport v-else />
</template>
