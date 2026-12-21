import type { FieldError, ShopInput, Weekday } from '../types'
import { isValidArea } from './areas'
import { isValidTime } from './time'

export const LIMITS = {
  nameMax: 40,
  addressMax: 120,
  telephoneMax: 20,
  timeLimitMin: 30,
  timeLimitMax: 480,
} as const

const TELEPHONE_PATTERN = /^[0-9()+\-\s#]*$/

export function validateShopInput(input: Partial<ShopInput>): FieldError[] {
  const errors: FieldError[] = []
  const name = input.name?.trim() ?? ''
  const district = input.district?.trim() ?? ''
  const address = input.address?.trim() ?? ''
  const telephone = input.telephone?.trim() ?? ''

  if (!name) {
    errors.push({ field: 'name', message: '請填寫店名' })
  } else if (name.length > LIMITS.nameMax) {
    errors.push({ field: 'name', message: `店名最多 ${LIMITS.nameMax} 字` })
  }

  if (!input.category?.trim()) {
    errors.push({ field: 'category', message: '請填寫店家類型，例如「台菜餐廳」' })
  }

  if (!isValidArea(input.city ?? '', district)) {
    errors.push({ field: 'district', message: '請選擇縣市與鄉鎮市區' })
  }

  if (!address) {
    errors.push({ field: 'address', message: '請填寫路段與門牌，例如「復興南路一段 50 號」' })
  } else if (address.length > LIMITS.addressMax) {
    errors.push({ field: 'address', message: `地址最多 ${LIMITS.addressMax} 字` })
  }

  if (telephone.length > LIMITS.telephoneMax || !TELEPHONE_PATTERN.test(telephone)) {
    errors.push({ field: 'telephone', message: '電話只能包含數字、空白、括號、+、- 與 #' })
  }

  const openTime = input.openTime ?? ''
  const closeTime = input.closeTime ?? ''
  if (!isValidTime(openTime)) {
    errors.push({ field: 'openTime', message: '開始營業時間格式應為 HH:mm（00:00–23:59）' })
  }
  if (!isValidTime(closeTime)) {
    errors.push({ field: 'closeTime', message: '結束營業時間格式應為 HH:mm（00:00–23:59）' })
  }
  if (isValidTime(openTime) && isValidTime(closeTime) && openTime === closeTime) {
    errors.push({ field: 'closeTime', message: '開始與結束時間不能相同；跨午夜請填隔天的結束時間，例如 17:00 到 02:00' })
  }

  const closedDays = input.closedDays ?? []
  const validDays = closedDays.every((day): day is Weekday => Number.isInteger(day) && day >= 0 && day <= 6)
  if (!Array.isArray(closedDays) || !validDays) {
    errors.push({ field: 'closedDays', message: '公休日格式錯誤' })
  } else if (new Set(closedDays).size === 7) {
    errors.push({ field: 'closedDays', message: '公休日不能是整週' })
  }

  if (!['none', 'phone', 'online'].includes(input.reservation ?? '')) {
    errors.push({ field: 'reservation', message: '請選擇訂位方式' })
  }

  if (!['under_300', '300_600', '600_1000', 'over_1000'].includes(input.priceRange ?? '')) {
    errors.push({ field: 'priceRange', message: '請選擇每人價位' })
  }

  const limit = input.timeLimitMinutes
  if (
    limit !== null &&
    (typeof limit !== 'number' || !Number.isInteger(limit) || limit < LIMITS.timeLimitMin || limit > LIMITS.timeLimitMax)
  ) {
    errors.push({ field: 'timeLimitMinutes', message: `限時請填 ${LIMITS.timeLimitMin}～${LIMITS.timeLimitMax} 分鐘的整數；不限時請選「不限時」` })
  }

  return errors
}
