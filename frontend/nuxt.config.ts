const apiBase = (globalThis as { process?: { env: Record<string, string | undefined> } }).process?.env.SHOPSIGHT_API_URL ?? 'http://localhost:5180'

export default defineNuxtConfig({
  compatibilityDate: '2026-12-01',
  devtools: { enabled: false },
  ssr: false,
  modules: ['@pinia/nuxt'],
  css: ['@phosphor-icons/web/regular', '@phosphor-icons/web/fill', '~/assets/main.css'],
  app: {
    head: {
      htmlAttrs: { lang: 'zh-Hant-TW' },
      title: 'ShopSight｜在地店家 AI 推薦健檢',
      link: [{ rel: 'icon', type: 'image/svg+xml', href: '/favicon.svg' }],
      meta: [
        { name: 'viewport', content: 'width=device-width, initial-scale=1' },
        { name: 'description', content: '附近這麼多家，AI 為什麼推薦隔壁？檢查 AI 怎麼介紹你的店，告訴你去哪個平台改。' },
      ],
    },
  },
  runtimeConfig: {
    public: {
      apiMode: 'mock',
    },
  },
  routeRules: {
    '/api/**': {
      proxy: `${apiBase}/api/**`,
    },
    '/**': {
      headers: {
        'X-Content-Type-Options': 'nosniff',
        'X-Frame-Options': 'DENY',
        'Referrer-Policy': 'strict-origin-when-cross-origin',
      },
    },
  },
  typescript: {
    strict: true,
  },
})
