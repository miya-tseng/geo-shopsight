import { defineStore } from 'pinia'
import type { Shop, ShopInput } from '#shared/types'
import { useApi } from '~/api'

export const useShopStore = defineStore('shop', {
  state: () => ({
    shop: null as Shop | null,
    loading: false,
    error: '',
  }),
  actions: {
    async fetch() {
      this.loading = true
      this.error = ''
      try {
        this.shop = await useApi().getShop()
      } catch (error) {
        this.error = toErrorMessage(error)
      } finally {
        this.loading = false
      }
    },
    async update(input: ShopInput) {
      this.shop = await useApi().updateShop(input)
      return this.shop
    },
    async resetDemo() {
      this.shop = await useApi().resetDemoShop()
      return this.shop
    },
    reset() {
      this.shop = null
    },
  },
})
