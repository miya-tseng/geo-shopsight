import { defineStore } from 'pinia'
import type { Session } from '#shared/types'
import { useApi } from '~/api'

export const useSessionStore = defineStore('session', {
  state: (): Session & { loaded: boolean } => ({
    owner: null,
    demoOwners: [],
    loaded: false,
  }),
  getters: {
    signedIn: (state) => state.owner !== null,
  },
  actions: {
    apply(session: Session) {
      this.owner = session.owner
      this.demoOwners = session.demoOwners
      this.loaded = true
    },
    async load() {
      this.apply(await useApi().getSession())
    },
    async signIn(ownerId: string) {
      this.apply(await useApi().signIn(ownerId))
    },
    async signOut() {
      this.apply(await useApi().signOut())
    },
  },
})
