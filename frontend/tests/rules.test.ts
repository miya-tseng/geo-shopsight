import { describe, expect, it } from 'vitest'
import { formatTimeLimit, platformLabel } from '../shared/rules/labels'
import { crossesMidnight, formatHours, isValidTime } from '../shared/rules/time'
import { validateShopInput } from '../shared/rules/validation'

const valid = {
  name: '巷口小館',
  category: '台菜餐廳',
  city: '臺北市',
  district: '信義區',
  address: '松仁路 100 號',
  telephone: '02-0000-0009',
  openTime: '10:00',
  closeTime: '20:00',
  closedDays: [],
  reservation: 'phone' as const,
  timeLimitMinutes: null,
  priceRange: '300_600' as const,
}

describe('表單即時提示', () => {
  it('營業時間格式與跨午夜', () => {
    expect(isValidTime('23:59')).toBe(true)
    expect(isValidTime('25:00')).toBe(false)
    expect(crossesMidnight('17:00', '02:00')).toBe(true)
    expect(formatHours('17:00', '02:00')).toBe('17:00–02:00（隔天）')
  })

  it('正確資料沒有錯誤', () => {
    expect(validateShopInput(valid)).toEqual([])
  })

  it('營業時間格式錯誤、整週公休、限時超出範圍要提示', () => {
    const fields = validateShopInput({ ...valid, closeTime: '25:00', closedDays: [0, 1, 2, 3, 4, 5, 6], timeLimitMinutes: 10 }).map((error) => error.field)
    expect(fields).toEqual(['closeTime', 'closedDays', 'timeLimitMinutes'])
  })
})

describe('顯示文字', () => {
  it('限時、平台名稱', () => {
    expect(formatTimeLimit(null)).toBe('不限時')
    expect(formatTimeLimit(120)).toBe('限時 2 小時')
    expect(platformLabel('google_ai_mode')).toBe('AI Mode')
  })
})
