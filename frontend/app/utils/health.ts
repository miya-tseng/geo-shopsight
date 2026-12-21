import type { AnswerReference, CheckQuestion, CheckResult, Finding, HealthCheck, Platform, Severity } from '#shared/types'

export interface QuestionRow {
  question: CheckQuestion
  results: CheckResult[]
  problemCount: number
}

export function hasProblem(result: CheckResult): boolean {
  return result.findings.some((finding) => finding.verdict === 'incorrect')
}

export function groupByQuestion(check: HealthCheck): QuestionRow[] {
  const rows = new Map<string, QuestionRow>()
  for (const result of check.results) {
    const row = rows.get(result.question.id) ?? { question: result.question, results: [], problemCount: 0 }
    row.results.push(result)
    row.problemCount += hasProblem(result) ? 1 : 0
    rows.set(result.question.id, row)
  }
  return [...rows.values()]
}

export function uniqueProblems(check: HealthCheck): Finding[] {
  const seen = new Map<string, Finding>()
  for (const finding of check.results.flatMap((result) => result.findings)) {
    if (finding.verdict === 'incorrect') {
      seen.set(`${finding.field}:${finding.claimed}:${finding.truth}`, finding)
    }
  }
  return [...seen.values()]
}

export function countBySeverity(findings: Finding[]): Record<Severity, number> {
  const counts: Record<Severity, number> = { high: 0, medium: 0, low: 0 }
  for (const finding of findings) {
    if (finding.severity) {
      counts[finding.severity] += 1
    }
  }
  return counts
}

export function rate(results: CheckResult[]): number | null {
  return results.length === 0 ? null : Math.round((results.filter((result) => !hasProblem(result)).length / results.length) * 100)
}

export interface AnswerGroup {
  platforms: CheckResult['platform'][]
  answer: string
  problems: Finding[]
  references: AnswerReference[]
}

export function groupByAnswer(results: CheckResult[]): AnswerGroup[] {
  const groups = new Map<string, AnswerGroup>()
  for (const result of results) {
    const group = groups.get(result.answer) ?? {
      platforms: [],
      answer: result.answer,
      problems: result.findings.filter((finding) => finding.verdict === 'incorrect'),
      references: result.references,
    }
    group.platforms.push(result.platform)
    groups.set(result.answer, group)
  }
  return [...groups.values()].sort((a, b) => b.problems.length - a.problems.length)
}

export interface SourceImpact {
  reference: AnswerReference
  questions: CheckQuestion[]
  platforms: Platform[]
}

export function sourceImpacts(check: HealthCheck): SourceImpact[] {
  const impacts = new Map<string, SourceImpact>()
  for (const result of check.results) {
    for (const reference of result.references) {
      const impact = impacts.get(reference.id) ?? { reference, questions: [], platforms: [] }
      if (!impact.questions.some((question) => question.id === result.question.id)) {
        impact.questions.push(result.question)
      }
      if (!impact.platforms.includes(result.platform)) {
        impact.platforms.push(result.platform)
      }
      impacts.set(reference.id, impact)
    }
  }
  return [...impacts.values()].sort((a, b) => b.questions.length - a.questions.length)
}

export interface RankedShop {
  name: string
  isYou: boolean
  visibility: number
  rank: number
}

export interface PlatformStat {
  platform: Platform
  mentionRate: number | null
  accuracyRate: number | null
  ownCitationRate: number | null
}

export interface ShareItem<T extends string> {
  key: T
  count: number
  percent: number
}

function percent(part: number, total: number): number {
  return total === 0 ? 0 : Math.round((part / total) * 100)
}

function unbrandedResults(check: HealthCheck): CheckResult[] {
  return check.results.filter((result) => !result.question.branded)
}

export function visibilityRanking(check: HealthCheck): RankedShop[] {
  const answers = unbrandedResults(check)
  const counts = new Map<string, number>([[check.shopName, 0]])
  for (const result of answers) {
    for (const name of new Set(result.mentions)) {
      counts.set(name, (counts.get(name) ?? 0) + 1)
    }
  }
  const shops = [...counts.entries()].map(([name, count]) => ({ name, isYou: name === check.shopName, visibility: percent(count, answers.length) }))
  return shops
    .map((shop) => ({ ...shop, rank: 1 + shops.filter((other) => other.visibility > shop.visibility).length }))
    .sort((a, b) => a.rank - b.rank || Number(b.isYou) - Number(a.isYou))
}

function citesOwnChannel(result: CheckResult): boolean {
  return result.references.some((reference) => reference.type === 'official' || reference.type === 'map')
}

export function platformStats(check: HealthCheck, platforms: Platform[]): PlatformStat[] {
  return platforms.map((platform) => {
    const results = check.results.filter((result) => result.platform === platform)
    const unbranded = results.filter((result) => !result.question.branded)
    return {
      platform,
      mentionRate: unbranded.length === 0 ? null : percent(unbranded.filter((result) => result.mentions.includes(check.shopName)).length, unbranded.length),
      accuracyRate: rate(results.filter((result) => result.question.branded)),
      ownCitationRate: results.length === 0 ? null : percent(results.filter(citesOwnChannel).length, results.length),
    }
  })
}

export function citationShares<T extends string>(check: HealthCheck, keyOf: (reference: AnswerReference) => T): ShareItem<T>[] {
  const references = check.results.flatMap((result) => result.references)
  const counts = new Map<T, number>()
  for (const reference of references) {
    counts.set(keyOf(reference), (counts.get(keyOf(reference)) ?? 0) + 1)
  }
  return [...counts.entries()]
    .map(([key, count]) => ({ key, count, percent: percent(count, references.length) }))
    .sort((a, b) => b.count - a.count)
}
