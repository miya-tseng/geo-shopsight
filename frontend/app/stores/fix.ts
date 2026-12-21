import { defineStore } from 'pinia'
import type { FixTask } from '#shared/types'
import { useApi } from '~/api'

export const useFixStore = defineStore('fix', {
  state: () => ({
    tasks: [] as FixTask[],
    loading: false,
    error: '',
  }),
  getters: {
    doneCount: (state) => state.tasks.filter((task) => task.done).length,
    allDone(): boolean {
      return this.tasks.length > 0 && this.doneCount === this.tasks.length
    },
  },
  actions: {
    async load() {
      this.loading = true
      this.error = ''
      try {
        this.tasks = await useApi().getFixTasks()
      } catch (error) {
        this.error = toErrorMessage(error)
      } finally {
        this.loading = false
      }
    },
    async toggle(task: FixTask) {
      const done = !task.done
      task.done = done
      try {
        await useApi().setFixTaskDone(task.id, done)
      } catch (error) {
        task.done = !done
        this.error = toErrorMessage(error)
      }
    },
    reset() {
      this.tasks = []
    },
  },
})
