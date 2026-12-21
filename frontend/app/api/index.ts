import { httpApi } from './http'
import { mockApi } from './mock'
import type { ShopSightApi } from './types'

export function useApi(): ShopSightApi {
  return useRuntimeConfig().public.apiMode === 'http' ? httpApi : mockApi
}
