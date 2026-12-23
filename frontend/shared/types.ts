export type Weekday = 0 | 1 | 2 | 3 | 4 | 5 | 6

export type ReservationPolicy = 'none' | 'phone' | 'online'

export type PriceRange = 'under_300' | '300_600' | '600_1000' | 'over_1000'

export interface DemoOwner {
  id: string
  label: string
}

export interface Session {
  owner: DemoOwner | null
  demoOwners: DemoOwner[]
}

export interface Shop {
  id: string
  ownerId: string
  name: string
  category: string
  city: string
  district: string
  address: string
  telephone: string
  openTime: string
  closeTime: string
  closedDays: Weekday[]
  reservation: ReservationPolicy
  timeLimitMinutes: number | null
  priceRange: PriceRange
  isDemo: boolean
}

export type ShopInput = Omit<Shop, 'id' | 'ownerId' | 'isDemo'>

export type QuestionKind = 'scenario' | 'open_now' | 'compare' | 'review' | 'hours' | 'dining_rules' | 'reservation'

export type Funnel = 'awareness' | 'consideration' | 'decision'

export type Severity = 'high' | 'medium' | 'low'

export type Verdict = 'correct' | 'incorrect'

export type FactField = 'visibility' | 'closed_day' | 'hours' | 'time_limit' | 'price' | 'reservation' | 'description'

export interface Finding {
  field: FactField
  verdict: Verdict
  severity: Severity | null
  claimed: string
  truth: string
  message: string
}

export type Platform = 'chatgpt' | 'gemini' | 'google_ai_overview' | 'google_ai_mode'

export type SourceType = 'media' | 'blog' | 'forum' | 'review' | 'map' | 'official'

export type SourceStance = 'correct' | 'incorrect' | 'missing'

export interface AnswerReference {
  id: string
  title: string
  link: string
  site: string
  type: SourceType
  year: number | null
  stance: SourceStance
  note: string
  wrongFields: FactField[]
  rivals: string[]
}

export interface CheckQuestion {
  id: string
  kind: QuestionKind
  funnel: Funnel
  branded: boolean
  persona: string
  label: string
  text: string
}

export interface CheckResult {
  question: CheckQuestion
  platform: Platform
  answer: string
  references: AnswerReference[]
  mentions: string[]
  findings: Finding[]
}

export interface HealthCheck {
  id: string
  shopName: string
  createdAt: string
  location: string
  recommendRate: number | null
  accuracyRate: number | null
  results: CheckResult[]
}

export interface ShopVisibility {
  name: string
  visibility: number
}

export interface HealthCheckSummary {
  id: string
  createdAt: string
  recommendRate: number | null
  accuracyRate: number | null
  ranking: ShopVisibility[]
}

export interface FixTask {
  id: string
  done: boolean
  severity: Severity
  sources: AnswerReference[]
  action: string
  reason: string
}

export interface FieldError {
  field: string
  message: string
}
