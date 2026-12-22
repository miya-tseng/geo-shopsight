import type { FieldError } from '#shared/types'

interface ApiErrorShape {
  statusCode?: number
  data?: { errors?: FieldError[] }
}

const STATUS_MESSAGES: Record<number, string> = {
  400: '資料格式錯誤',
  401: '登入已過期，請重新選擇示範帳號',
  404: '找不到這筆資料，或你沒有權限查看',
  413: '送出的內容太大',
  422: '資料有誤，請依提示修正',
  429: '同一家店 10 分鐘內只能健檢一次，請稍後再試',
  503: '目前無法取得 AI 回答，請稍後再試',
}

export function toFieldErrors(error: unknown): FieldError[] {
  return (error as ApiErrorShape)?.data?.errors ?? []
}

export function toErrorMessage(error: unknown): string {
  const statusCode = (error as ApiErrorShape)?.statusCode
  return (statusCode && STATUS_MESSAGES[statusCode]) || '連線失敗，請稍後再試'
}

export function errorFor(errors: FieldError[], field: string): string | undefined {
  return errors.find((error) => error.field === field)?.message
}
