import type { Weekday } from '../types'

export const WEEKDAY_LABELS: Record<Weekday, string> = {
  0: '日',
  1: '一',
  2: '二',
  3: '三',
  4: '四',
  5: '五',
  6: '六',
}

const TIME_PATTERN = /^([01]\d|2[0-3]):([0-5]\d)$/

export function isValidTime(value: string): boolean {
  return TIME_PATTERN.test(value)
}

export function toMinutes(value: string): number {
  const match = TIME_PATTERN.exec(value)
  if (!match) {
    throw new Error(`invalid time: ${value}`)
  }
  return Number(match[1]) * 60 + Number(match[2])
}

export function crossesMidnight(openTime: string, closeTime: string): boolean {
  return toMinutes(closeTime) <= toMinutes(openTime)
}

export function formatHours(openTime: string, closeTime: string): string {
  const suffix = crossesMidnight(openTime, closeTime) ? '（隔天）' : ''
  return `${openTime}–${closeTime}${suffix}`
}

export function formatWeekdays(days: Weekday[]): string {
  if (days.length === 0) {
    return '全年無休'
  }
  return [...days].sort((a, b) => a - b).map((day) => `週${WEEKDAY_LABELS[day]}`).join('、')
}
