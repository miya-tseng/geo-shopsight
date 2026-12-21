import { defineStore } from 'pinia'
import type { HealthCheck, HealthCheckSummary } from '#shared/types'
import { useApi } from '~/api'

export const useHealthStore = defineStore('health', {
  state: () => ({
    latest: null as HealthCheck | null,
    history: [] as HealthCheckSummary[],
    loading: false,
    running: false,
    error: '',
  }),
  getters: {
    previous: (state) => state.history[1] ?? null,
  },
  actions: {
    async load() {
      this.loading = true
      this.error = ''
      try {
        const api = useApi()
        ;[this.latest, this.history] = await Promise.all([api.getLatestHealthCheck(), api.listHealthChecks()])
      } catch (error) {
        this.error = toErrorMessage(error)
      } finally {
        this.loading = false
      }
    },
    async run() {
      this.running = true
      this.error = ''
      try {
        this.latest = await useApi().runHealthCheck()
        this.history = await useApi().listHealthChecks()
      } catch (error) {
        this.error = toErrorMessage(error)
      } finally {
        this.running = false
      }
    },
    reset() {
      this.latest = null
      this.history = []
    },
  },
})
