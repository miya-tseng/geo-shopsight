import type { ShopSightApi } from './types'

export const httpApi: ShopSightApi = {
  getSession: () => $fetch('/api/session'),
  signIn: (ownerId) => $fetch('/api/session', { method: 'POST', body: { ownerId } }),
  signOut: () => $fetch('/api/session', { method: 'DELETE' }),
  getShop: () => $fetch('/api/shop'),
  updateShop: (input) => $fetch('/api/shop', { method: 'PUT', body: input }),
  runHealthCheck: () => $fetch('/api/health-checks', { method: 'POST' }),
  getLatestHealthCheck: () => $fetch('/api/health-checks/latest'),
  listHealthChecks: () => $fetch('/api/health-checks'),
  getFixTasks: () => $fetch('/api/fix-tasks'),
  setFixTaskDone: (id, done) => $fetch(`/api/fix-tasks/${encodeURIComponent(id)}`, { method: 'PATCH', body: { done } }),
}
