import type { Funnel, Platform, PriceRange, ReservationPolicy, SourceStance, SourceType } from '../types'

export const PLATFORMS: { value: Platform; label: string }[] = [
  { value: 'chatgpt', label: 'ChatGPT' },
  { value: 'gemini', label: 'Gemini' },
  { value: 'google_ai_overview', label: 'AI Overviews' },
  { value: 'google_ai_mode', label: 'AI Mode' },
]

export const PRICE_LABELS: Record<PriceRange, string> = {
  under_300: '300 元以下',
  '300_600': '300～600 元',
  '600_1000': '600～1,000 元',
  over_1000: '1,000 元以上',
}

export const RESERVATION_LABELS: Record<ReservationPolicy, string> = {
  none: '不接受訂位',
  phone: '電話訂位',
  online: '線上訂位',
}

export const SOURCE_TYPE_LABELS: Record<SourceType, string> = {
  media: '媒體',
  blog: '部落客',
  forum: '論壇',
  review: '評論網站',
  map: '地圖',
  official: '自家',
}

export const SOURCE_STANCE_LABELS: Record<SourceStance, string> = {
  correct: '有寫你，正確',
  incorrect: '寫錯了',
  missing: '沒寫到你',
}

export const FUNNEL_LABELS: Record<Funnel, string> = {
  awareness: '認知・找店',
  consideration: '考慮・比較',
  decision: '決策・出發前',
}

export function platformLabel(platform: Platform): string {
  return PLATFORMS.find((item) => item.value === platform)?.label ?? platform
}

export function formatTimeLimit(minutes: number | null): string {
  if (minutes === null) {
    return '不限時'
  }
  return minutes % 60 === 0 ? `限時 ${minutes / 60} 小時` : `限時 ${minutes} 分鐘`
}
