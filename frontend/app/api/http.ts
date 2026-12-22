import type { AnswerReference, CheckQuestion, CheckResult, FactField, Finding, FixTask, HealthCheck, HealthCheckSummary, Platform, QuestionKind, Session, Severity, Shop, ShopInput, SourceStance, SourceType } from '#shared/types'
import { summarize, toTasks } from '~/utils/health'
import { ApiError, type ShopSightApi } from './types'

type BackendShop = Omit<Shop, 'ownerId'> & { isDemo: boolean }

interface BackendProblem {
  field: string
  claimed: string
  truth: string
  severity: Severity
}

interface BackendReference {
  title: string
  link: string
  source: string
}

interface BackendResult {
  platform: Platform
  question: { kind: QuestionKind; branded: boolean; text: string }
  answer: string
  mentionsShop: boolean
  problems: BackendProblem[]
  rivals?: string[]
  references?: BackendReference[]
}

interface BackendHealthCheck {
  id: string
  shopId: string
  createdAt: string
  visibilityRate: number
  accuracyRate: number
  results: BackendResult[]
}

interface ProblemDetails {
  detail?: string
  field?: string
}

const SELECTED_SHOP_KEY = 'shopsight-selected-shop'
const DONE_TASKS_KEY = 'shopsight-done-tasks'

const QUESTION_INFO: Record<QuestionKind, Pick<CheckQuestion, 'funnel' | 'persona' | 'label'>> = {
  scenario: { funnel: 'awareness', persona: '找地方聚餐的人', label: '找聚餐的餐廳' },
  open_now: { funnel: 'awareness', persona: '臨時找店的人', label: '臨時找還有開的店' },
  compare: { funnel: 'consideration', persona: '猶豫中的客人', label: '適不適合家庭聚餐' },
  review: { funnel: 'consideration', persona: '第一次去的客人', label: '評價、適不適合帶長輩' },
  hours: { funnel: 'decision', persona: '準備出發的客人', label: '公休日、幾點關' },
  dining_rules: { funnel: 'decision', persona: '準備出發的客人', label: '價位、用餐限時' },
  reservation: { funnel: 'decision', persona: '約朋友的客人', label: '需要訂位嗎' },
}

const FIELDS: Record<string, FactField> = {
  visibility: 'visibility',
  status: 'description',
  closedDays: 'closed_day',
  closeTime: 'hours',
  reservation: 'reservation',
  priceRange: 'price',
  timeLimitMinutes: 'time_limit',
}

const SOURCE_TYPES: { type: SourceType; hosts: string[] }[] = [
  { type: 'map', hosts: ['google.com/maps', 'maps.google', 'maps.app.goo.gl', 'goo.gl/maps'] },
  { type: 'forum', hosts: ['ptt.cc', 'dcard.tw', 'mobile01.com'] },
  { type: 'review', hosts: ['tripadvisor', 'openrice.com', 'ifoodie.tw'] },
  { type: 'media', hosts: ['udn.com', 'ettoday.net', 'ltn.com.tw', 'setn.com', 'cna.com.tw', 'chinatimes.com', 'tvbs.com.tw', 'cw.com.tw', 'businessweekly.com.tw'] },
]

async function call<T>(url: string, options: Parameters<typeof $fetch>[1] = {}): Promise<T> {
  try {
    return (await $fetch(url, options)) as T
  } catch (error) {
    const { statusCode, data } = error as { statusCode?: number; data?: ProblemDetails }
    if (!statusCode) {
      throw error
    }
    throw new ApiError(statusCode, data?.field && data.detail ? { errors: [{ field: data.field, message: data.detail }] } : {})
  }
}

function readStorage<T>(key: string, fallback: T): T {
  try {
    const saved = sessionStorage.getItem(key)
    return saved ? (JSON.parse(saved) as T) : fallback
  } catch {
    return fallback
  }
}

function writeStorage(key: string, value: unknown) {
  try {
    sessionStorage.setItem(key, JSON.stringify(value))
  } catch {
    return
  }
}

function selectedShopId(): string {
  const id = readStorage<string | null>(SELECTED_SHOP_KEY, null)
  if (!id) {
    throw new ApiError(401)
  }
  return id
}

function toShop(shop: BackendShop): Shop {
  return { ...shop, ownerId: shop.id }
}

function toFinding(problem: BackendProblem): Finding {
  const field = FIELDS[problem.field] ?? 'description'
  return {
    field,
    verdict: 'incorrect',
    severity: problem.severity,
    claimed: problem.claimed,
    truth: problem.truth,
    message: field === 'visibility' ? 'AI 這次沒有推薦你的店' : `AI 說「${problem.claimed}」，其實是「${problem.truth}」`,
  }
}

function sourceType(link: string): SourceType {
  return SOURCE_TYPES.find(({ hosts }) => hosts.some((host) => link.includes(host)))?.type ?? 'blog'
}

function siteName(reference: BackendReference): string {
  if (reference.source) {
    return reference.source
  }
  try {
    return new URL(reference.link).hostname.replace(/^www\./, '')
  } catch {
    return reference.link
  }
}

function stanceOf(result: BackendResult): SourceStance {
  if (result.question.branded) {
    return result.problems.length > 0 ? 'incorrect' : 'correct'
  }
  return result.mentionsShop ? 'correct' : 'missing'
}

function noteOf(result: BackendResult, stance: SourceStance): string {
  if (stance === 'incorrect') {
    return `AI 引用這頁時講錯：${result.problems.map((problem) => `「${problem.claimed}」`).join('、')}`
  }
  if (stance === 'missing') {
    return 'AI 引用這頁推薦店家，但沒有提到你'
  }
  return 'AI 引用這頁時講對了你的資訊'
}

function toReference(reference: BackendReference, result: BackendResult): AnswerReference {
  const stance = stanceOf(result)
  return {
    id: `${stance}:${reference.link}`,
    title: reference.title || reference.link,
    link: reference.link,
    site: siteName(reference),
    type: sourceType(reference.link),
    year: null,
    stance,
    note: noteOf(result, stance),
    wrongFields: result.problems.map((problem) => FIELDS[problem.field] ?? 'description').filter((field) => field !== 'visibility'),
    rivals: result.rivals ?? [],
  }
}

function toResult(result: BackendResult, shop: Shop): CheckResult {
  return {
    question: { id: `${shop.id}:${result.question.kind}`, kind: result.question.kind, branded: result.question.branded, text: result.question.text, ...QUESTION_INFO[result.question.kind] },
    platform: result.platform,
    answer: result.answer,
    references: (result.references ?? []).map((reference) => toReference(reference, result)),
    mentions: [...(result.mentionsShop ? [shop.name] : []), ...(result.rivals ?? [])],
    findings: result.problems.map(toFinding),
  }
}

function toHealthCheck(healthCheck: BackendHealthCheck, shop: Shop): HealthCheck {
  return {
    id: healthCheck.id,
    shopName: shop.name,
    createdAt: healthCheck.createdAt,
    location: `${shop.city}${shop.district}`,
    recommendRate: healthCheck.visibilityRate,
    accuracyRate: healthCheck.accuracyRate,
    results: healthCheck.results.map((result) => toResult(result, shop)),
  }
}

async function getShop(): Promise<Shop> {
  return toShop(await call<BackendShop>(`/api/shops/${selectedShopId()}`))
}

async function getSession(): Promise<Session> {
  const shops = await call<BackendShop[]>('/api/shops')
  const demoOwners = shops.map((shop) => ({ id: shop.id, label: `${shop.name}${shop.isDemo ? '（示範・假資料）' : ''} ${shop.category}・${shop.city}${shop.district}` }))
  const id = readStorage<string | null>(SELECTED_SHOP_KEY, null)
  return { owner: demoOwners.find((owner) => owner.id === id) ?? null, demoOwners }
}

async function getLatestHealthCheck(): Promise<HealthCheck | null> {
  const shop = await getShop()
  try {
    return toHealthCheck(await call<BackendHealthCheck>(`/api/shops/${shop.id}/health-checks/latest`), shop)
  } catch (error) {
    if (error instanceof ApiError && error.statusCode === 404) {
      return null
    }
    throw error
  }
}

function doneTasks(): Record<string, string[]> {
  return readStorage<Record<string, string[]>>(DONE_TASKS_KEY, {})
}

function fixedFieldsOf(taskIds: string[]): string[] {
  const fields = taskIds.map((id) => id.split(':')[0])
  return Object.entries(FIELDS)
    .filter(([, field]) => fields.includes(field))
    .map(([backendField]) => backendField)
}

export const httpApi: ShopSightApi = {
  getSession,

  signIn: async (shopId) => {
    writeStorage(SELECTED_SHOP_KEY, shopId)
    return getSession()
  },

  signOut: async () => {
    writeStorage(SELECTED_SHOP_KEY, null)
    return getSession()
  },

  getShop,

  updateShop: async (input: ShopInput) => toShop(await call<BackendShop>(`/api/shops/${selectedShopId()}`, { method: 'PUT', body: input })),

  runHealthCheck: async () => {
    const shop = await getShop()
    const latest = await getLatestHealthCheck()
    const fixedFields = latest ? fixedFieldsOf(doneTasks()[latest.id] ?? []) : []
    return toHealthCheck(await call<BackendHealthCheck>(`/api/shops/${shop.id}/health-checks`, { method: 'POST', body: { fixedFields } }), shop)
  },

  getLatestHealthCheck,

  listHealthChecks: async (): Promise<HealthCheckSummary[]> => {
    const shop = await getShop()
    const all = await call<BackendHealthCheck[]>(`/api/shops/${shop.id}/health-checks`)
    return all.map((healthCheck) => summarize(toHealthCheck(healthCheck, shop)))
  },

  getFixTasks: async (): Promise<FixTask[]> => {
    const latest = await getLatestHealthCheck()
    return latest ? toTasks(latest.results, doneTasks()[latest.id] ?? []) : []
  },

  setFixTaskDone: async (id, done) => {
    const latest = await getLatestHealthCheck()
    const task = latest ? toTasks(latest.results, []).find((item) => item.id === id) : undefined
    if (!latest || !task) {
      throw new ApiError(404)
    }
    const all = doneTasks()
    const doneIds = new Set(all[latest.id] ?? [])
    if (done) {
      doneIds.add(id)
    } else {
      doneIds.delete(id)
    }
    writeStorage(DONE_TASKS_KEY, { ...all, [latest.id]: [...doneIds] })
    return { ...task, done }
  },
}
