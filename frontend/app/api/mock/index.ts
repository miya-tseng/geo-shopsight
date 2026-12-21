import type { AnswerReference, CheckResult, Finding, FixTask, HealthCheck, HealthCheckSummary, Platform, Session, Severity, Shop } from '#shared/types'
import { PLATFORMS, platformLabel } from '#shared/rules/labels'
import { validateShopInput } from '#shared/rules/validation'
import { rate, visibilityRanking } from '~/utils/health'
import { ApiError, type ShopSightApi } from '../types'
import { ACCURATE_PLATFORMS, CITED_SOURCES, COMPETITORS, DEMO_OWNERS, SHOPS, mockQuestions, mockSources } from './data'

const SEVERITY_ORDER: Record<Severity, number> = { high: 0, medium: 1, low: 2 }
const LATENCY_MS = 300
const HEALTH_CHECK_LATENCY_MS = 2000
const STORAGE_KEY = 'shopsight-mock-v13'

interface MockState {
  ownerId: string | null
  shops: Shop[]
  healthChecks: (HealthCheck & { ownerId: string })[]
  doneTasks: Record<string, string[]>
}

function loadState(): MockState {
  const initial: MockState = { ownerId: null, shops: copy(SHOPS), healthChecks: [], doneTasks: {} }
  try {
    const saved = sessionStorage.getItem(STORAGE_KEY)
    return saved ? (JSON.parse(saved) as MockState) : initial
  } catch {
    return initial
  }
}

const state = loadState()

function persist() {
  try {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(state))
  } catch {
    return
  }
}

function copy<T>(value: T): T {
  return JSON.parse(JSON.stringify(value)) as T
}

function delay<T>(value: T, ms = LATENCY_MS): Promise<T> {
  persist()
  return new Promise((resolve) => setTimeout(() => resolve(copy(value)), ms))
}

function requireOwner(): string {
  if (!state.ownerId) {
    throw new ApiError(401)
  }
  return state.ownerId
}

function ownShop(): Shop {
  const ownerId = requireOwner()
  return state.shops.find((shop) => shop.ownerId === ownerId)!
}

function ownHealthChecks(): HealthCheck[] {
  const ownerId = requireOwner()
  return state.healthChecks.filter((check) => check.ownerId === ownerId).map(({ ownerId: _ownerId, ...check }) => check)
}

function session(): Session {
  return { owner: DEMO_OWNERS.find((owner) => owner.id === state.ownerId) ?? null, demoOwners: DEMO_OWNERS }
}

function taskKey(finding: Finding): string {
  return `${finding.field}:${finding.claimed}:${finding.truth}`
}

function fixedTaskKeys(): Set<string> {
  return new Set(ownHealthChecks().flatMap((check) => state.doneTasks[check.id] ?? []))
}

function runQuestions(shop: Shop): CheckResult[] {
  const sources = mockSources(shop)
  const fixed = fixedTaskKeys()
  return mockQuestions(shop).flatMap(({ accurate, inaccurate, ...question }) => {
    const problems = inaccurate.findings.filter((finding) => finding.verdict === 'incorrect')
    const isFixed = problems.length > 0 && problems.every((finding) => fixed.has(taskKey(finding)))
    return PLATFORMS.map(({ value: platform }) => {
      const isAccurate = isFixed || ACCURATE_PLATFORMS[question.kind].includes(platform)
      const reply = isAccurate ? accurate : inaccurate
      const cited = CITED_SOURCES[question.kind][isAccurate ? 'accurate' : 'inaccurate']
      return {
        question: { ...question, id: `${shop.id}:${question.kind}` },
        platform,
        answer: reply.answer,
        references: cited.map((key) => sources[key]),
        mentions: [shop.name, ...COMPETITORS].filter((name) => reply.answer.includes(name)),
        findings: reply.findings,
      }
    })
  })
}

function summarize(check: HealthCheck): HealthCheckSummary {
  return {
    id: check.id,
    createdAt: check.createdAt,
    recommendRate: check.recommendRate,
    accuracyRate: check.accuracyRate,
    ranking: visibilityRanking(check).map(({ name, visibility }) => ({ name, visibility })),
  }
}

function causes(reference: AnswerReference, finding: Finding): boolean {
  return finding.field === 'visibility' ? reference.stance === 'missing' : reference.wrongFields.includes(finding.field)
}

function toTasks(results: CheckResult[], doneIds: string[]): FixTask[] {
  const groups = new Map<string, { finding: Finding; platforms: Set<Platform>; sources: Map<string, AnswerReference> }>()
  for (const result of results) {
    for (const finding of result.findings.filter((item) => item.verdict === 'incorrect' && item.severity)) {
      const key = taskKey(finding)
      const group = groups.get(key) ?? { finding, platforms: new Set(), sources: new Map() }
      group.platforms.add(result.platform)
      for (const reference of result.references.filter((item) => causes(item, finding))) {
        group.sources.set(reference.id, reference)
      }
      groups.set(key, group)
    }
  }
  return [...groups.entries()]
    .map(([id, { finding, platforms, sources }]) => ({
      id,
      done: doneIds.includes(id),
      severity: finding.severity!,
      sources: [...sources.values()],
      action: finding.field === 'visibility' ? `在 Google 地圖、IG 寫清楚「${finding.truth.split('「')[1]?.replace('」', '') ?? '客人常問的條件'}」，讓 AI 推薦時找得到你` : `把「${finding.claimed}」更正為「${finding.truth}」`,
      reason: `${[...platforms].map(platformLabel).join('、')}：${finding.message}`,
    }))
    .sort((a, b) => SEVERITY_ORDER[a.severity] - SEVERITY_ORDER[b.severity])
}

export const mockApi: ShopSightApi = {
  getSession: () => delay(session()),

  signIn: async (ownerId) => {
    if (!DEMO_OWNERS.some((owner) => owner.id === ownerId)) {
      throw new ApiError(422, { errors: [{ field: 'ownerId', message: '找不到這個示範帳號' }] })
    }
    state.ownerId = ownerId
    return delay(session())
  },

  signOut: async () => {
    state.ownerId = null
    return delay(session())
  },

  getShop: async () => delay(ownShop()),

  updateShop: async (input) => {
    const shop = ownShop()
    const errors = validateShopInput(input)
    if (errors.length > 0) {
      throw new ApiError(422, { errors })
    }
    Object.assign(shop, copy(input))
    return delay(shop)
  },

  runHealthCheck: async () => {
    const ownerId = requireOwner()
    const shop = ownShop()
    const results = runQuestions(shop)
    const healthCheck: HealthCheck = {
      id: `health-${crypto.randomUUID()}`,
      shopName: shop.name,
      createdAt: new Date().toISOString(),
      location: `${shop.city}${shop.district}`,
      recommendRate: rate(results.filter((result) => !result.question.branded)),
      accuracyRate: rate(results.filter((result) => result.question.branded)),
      results,
    }
    state.healthChecks.unshift({ ...healthCheck, ownerId })
    return delay(healthCheck, HEALTH_CHECK_LATENCY_MS)
  },

  getLatestHealthCheck: async () => delay(ownHealthChecks()[0] ?? null),

  listHealthChecks: async () => delay(ownHealthChecks().map(summarize)),

  getFixTasks: async () => {
    const latest = ownHealthChecks()[0]
    return delay(latest ? toTasks(latest.results, state.doneTasks[latest.id] ?? []) : [])
  },

  setFixTaskDone: async (id, done) => {
    const latest = ownHealthChecks()[0]
    const task = latest ? toTasks(latest.results, []).find((item) => item.id === id) : undefined
    if (!latest || !task) {
      throw new ApiError(404)
    }
    const doneIds = new Set(state.doneTasks[latest.id] ?? [])
    if (done) {
      doneIds.add(id)
    } else {
      doneIds.delete(id)
    }
    state.doneTasks[latest.id] = [...doneIds]
    return delay({ ...task, done })
  },
}
