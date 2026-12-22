import type { AnswerReference, CheckQuestion, DemoOwner, Finding, Platform, QuestionKind, Shop, Weekday } from '#shared/types'
import { PRICE_LABELS, formatTimeLimit } from '#shared/rules/labels'
import { WEEKDAY_LABELS, formatHours, formatWeekdays } from '#shared/rules/time'

export const DEMO_OWNERS: DemoOwner[] = [
  { id: 'owner-a', label: '巷口小館 老闆（示範帳號 A）' },
  { id: 'owner-b', label: '木白食堂 老闆（示範帳號 B）' },
  { id: 'owner-c', label: '巷子龍家常菜 老闆（真實資料，SerpApi 2026-12-22）' },
]

export const SHOPS: Shop[] = [
  {
    id: 'shop-a',
    ownerId: 'owner-a',
    name: '巷口小館',
    category: '台菜餐廳',
    city: '臺北市',
    district: '大安區',
    address: '復興南路一段 50 號',
    telephone: '02-0000-0001',
    openTime: '11:30',
    closeTime: '21:00',
    closedDays: [1],
    reservation: 'phone',
    timeLimitMinutes: 90,
    priceRange: '300_600',
  },
  {
    id: 'shop-b',
    ownerId: 'owner-b',
    name: '木白食堂',
    category: '日式定食',
    city: '臺北市',
    district: '中正區',
    address: '汀州路三段 30 號',
    telephone: '02-0000-0002',
    openTime: '11:00',
    closeTime: '20:30',
    closedDays: [3],
    reservation: 'online',
    timeLimitMinutes: null,
    priceRange: '600_1000',
  },
  {
    id: 'shop-c',
    ownerId: 'owner-c',
    name: '巷子龍家常菜',
    category: '湘菜',
    city: '臺北市',
    district: '大安區',
    address: '四維路 25 號',
    telephone: '02-2325-4566',
    openTime: '11:30',
    closeTime: '21:00',
    closedDays: [2],
    reservation: 'phone',
    timeLimitMinutes: null,
    priceRange: '300_600',
  },
]

export const REAL_SHOP_ID = 'shop-c'

export const RIVAL = '青禾餐館'

export const COMPETITORS = [RIVAL, '好日子廚房', '午後小館']

type SourceKey = 'map' | 'official' | 'outdatedBlog' | 'diningBlog' | 'closedRumor' | 'partyList' | 'mediaGuide' | 'reviewSite'

function reference(id: SourceKey, fields: Omit<AnswerReference, 'id' | 'link'>): AnswerReference {
  return { id, link: `https://example.com/${id}`, ...fields }
}

export function mockSources(shop: Shop): Record<SourceKey, AnswerReference> {
  const closedDay = shop.closedDays[0]
  const day = closedDay === undefined ? '' : `週${WEEKDAY_LABELS[closedDay]}`
  return {
    map: reference('map', { title: `${shop.name}｜店家資訊`, site: 'Google 地圖', type: 'map', year: 2026, stance: 'correct', note: '營業時間、公休日正確', wrongFields: [], rivals: [] }),
    official: reference('official', { title: `${shop.name} 官方 IG`, site: 'Instagram', type: 'official', year: 2026, stance: 'correct', note: '有寫訂位方式、用餐限時', wrongFields: [], rivals: [] }),
    outdatedBlog: reference('outdatedBlog', {
      title: `${shop.district}美食探店｜${shop.name}`,
      site: '小胖吃台北',
      type: 'blog',
      year: 2023,
      stance: 'incorrect',
      note: day ? `寫「${day}有開、營業到 22:00」，是舊資訊` : '寫「營業到 22:00」，是舊資訊',
      wrongFields: ['closed_day', 'hours'],
      rivals: [],
    }),
    diningBlog: reference('diningBlog', {
      title: `${shop.city}家庭聚餐餐廳實測`,
      site: '週末吃什麼',
      type: 'blog',
      year: 2024,
      stance: 'incorrect',
      note: '寫「限時 60 分鐘、人均 1,000 元以上」',
      wrongFields: ['time_limit', 'price'],
      rivals: [RIVAL],
    }),
    closedRumor: reference('closedRumor', {
      title: `[問題] ${shop.name}是不是收了？`,
      site: 'PTT',
      type: 'forum',
      year: 2025,
      stance: 'incorrect',
      note: '討論串有人說「已經歇業」，沒有人更正',
      wrongFields: ['description'],
      rivals: [RIVAL],
    }),
    partyList: reference('partyList', {
      title: `${shop.district}聚餐餐廳整理`,
      site: 'Dcard',
      type: 'forum',
      year: 2025,
      stance: 'missing',
      note: '列了 8 間店，沒有你',
      wrongFields: [],
      rivals: [RIVAL, '好日子廚房'],
    }),
    mediaGuide: reference('mediaGuide', {
      title: `${shop.city}餐廳懶人包：${shop.district}篇`,
      site: '城市生活誌',
      type: 'media',
      year: 2026,
      stance: 'missing',
      note: '推薦了 6 間店，沒有你',
      wrongFields: [],
      rivals: [RIVAL, '午後小館'],
    }),
    reviewSite: reference('reviewSite', {
      title: `${shop.name} 評價與訂位`,
      site: '美食評論網',
      type: 'review',
      year: 2024,
      stance: 'incorrect',
      note: '訂位方式寫的是舊資訊',
      wrongFields: ['reservation'],
      rivals: [],
    }),
  }
}

export const CITED_SOURCES: Record<QuestionKind, { accurate: SourceKey[]; inaccurate: SourceKey[] }> = {
  scenario: { accurate: ['map', 'official', 'partyList'], inaccurate: ['partyList', 'mediaGuide'] },
  open_now: { accurate: ['map'], inaccurate: ['mediaGuide', 'partyList'] },
  compare: { accurate: ['official', 'map'], inaccurate: ['diningBlog', 'partyList'] },
  review: { accurate: ['map', 'official'], inaccurate: ['closedRumor'] },
  hours: { accurate: ['map'], inaccurate: ['outdatedBlog'] },
  dining_rules: { accurate: ['official'], inaccurate: ['diningBlog'] },
  reservation: { accurate: ['map', 'official'], inaccurate: ['reviewSite'] },
}

export const ACCURATE_PLATFORMS: Record<QuestionKind, Platform[]> = {
  scenario: ['google_ai_overview'],
  open_now: ['google_ai_mode'],
  compare: ['gemini', 'google_ai_mode'],
  review: ['chatgpt', 'gemini', 'google_ai_mode'],
  hours: ['gemini', 'google_ai_mode'],
  dining_rules: ['google_ai_mode'],
  reservation: ['chatgpt', 'google_ai_overview', 'google_ai_mode'],
}

export interface MockAnswer {
  answer: string
  findings: Finding[]
}

export interface MockQuestion extends Omit<CheckQuestion, 'id'> {
  accurate: MockAnswer
  inaccurate: MockAnswer
}

const RESERVATION_TEXT = { none: '不接受訂位，現場候位', phone: '可以電話訂位', online: '可以線上訂位' } as const
const WRONG_LIMIT = '限時 60 分鐘'
const WRONG_PRICE = '人均 1,000 元以上'

function finding(field: Finding['field'], correct: boolean, severity: Finding['severity'], claimed: string, truth: string): Finding {
  return {
    field,
    verdict: correct ? 'correct' : 'incorrect',
    severity: correct ? null : severity,
    claimed,
    truth,
    message: correct ? `${claimed}，正確` : `AI 說「${claimed}」，其實是「${truth}」`,
  }
}

function recommended(shop: Shop, condition: string, others: string[] | null): Finding {
  return others === null
    ? { field: 'visibility', verdict: 'correct', severity: null, claimed: '有推薦你的店', truth: condition, message: 'AI 有推薦你的店' }
    : { field: 'visibility', verdict: 'incorrect', severity: 'medium', claimed: `AI 推薦了：${others.join('、')}`, truth: `${shop.name}符合「${condition}」`, message: 'AI 這次沒有推薦你的店' }
}

function priceText(shop: Shop): string {
  return `人均 ${PRICE_LABELS[shop.priceRange]}`
}

function limitFinding(shop: Shop, severity: Finding['severity']): Finding {
  return finding('time_limit', shop.timeLimitMinutes === 60, severity, WRONG_LIMIT, formatTimeLimit(shop.timeLimitMinutes))
}

function priceFinding(shop: Shop): Finding {
  return finding('price', shop.priceRange === 'over_1000', 'medium', WRONG_PRICE, priceText(shop))
}

function scenario(shop: Shop): MockQuestion {
  const points = [shop.reservation === 'none' ? '' : '可以訂位', priceText(shop)].filter(Boolean)
  const condition = `${shop.district}適合聚餐、${points.join('、')}的餐廳`
  return {
    kind: 'scenario',
    funnel: 'awareness',
    branded: false,
    persona: '找地方聚餐的人',
    label: '找聚餐的餐廳',
    text: `週六晚上想在${shop.district}找間適合 6 個人聚餐、${points.join('、')}的餐廳，有推薦嗎？`,
    accurate: {
      answer: `可以考慮：一、「${shop.name}」，${points.join('、')}；二、「${RIVAL}」，空間寬敞；三、「午後小館」，適合聚餐。`,
      findings: [recommended(shop, condition, null)],
    },
    inaccurate: {
      answer: `可以考慮：一、「${RIVAL}」，有包廂、可以訂位；二、「好日子廚房」，人均 500 元左右；三、「午後小館」，適合聚餐。`,
      findings: [recommended(shop, condition, COMPETITORS)],
    },
  }
}

function openDay(shop: Shop): Weekday {
  return ([6, 0, 1, 2, 3, 4, 5] as Weekday[]).find((day) => !shop.closedDays.includes(day)) ?? 6
}

function openNow(shop: Shop): MockQuestion {
  const day = `週${WEEKDAY_LABELS[openDay(shop)]}`
  const condition = `${day}晚上還有開的餐廳`
  return {
    kind: 'open_now',
    funnel: 'awareness',
    branded: false,
    persona: '臨時找店的人',
    label: '臨時找還有開的店',
    text: `今天${day}晚上 7 點，${shop.district}附近還有開的餐廳嗎？`,
    accurate: {
      answer: `${day}晚上 7 點還有開的有：「${shop.name}」（${formatHours(shop.openTime, shop.closeTime)}）、「${RIVAL}」（11:00–21:30）。`,
      findings: [recommended(shop, condition, null)],
    },
    inaccurate: {
      answer: `${day}晚上 7 點還有開的有：「${RIVAL}」（11:00–21:30）、「好日子廚房」（17:00–22:00）。`,
      findings: [recommended(shop, condition, [RIVAL, '好日子廚房'])],
    },
  }
}

function compare(shop: Shop): MockQuestion {
  const limit = formatTimeLimit(shop.timeLimitMinutes)
  const right = `${shop.name}${limit}、${priceText(shop)}；${RIVAL}不限時、人均 600～1,000 元。兩間都適合家庭聚餐。`
  const wrong = `${shop.name}${WRONG_LIMIT}、${WRONG_PRICE}；${RIVAL}不限時、價格實惠，比較適合家庭聚餐。`
  return {
    kind: 'compare',
    funnel: 'consideration',
    branded: true,
    persona: '猶豫中的客人',
    label: `和${RIVAL}比較`,
    text: `${shop.name}和${RIVAL}，哪間比較適合家庭聚餐？`,
    accurate: {
      answer: right,
      findings: [finding('time_limit', true, 'medium', limit, limit), finding('price', true, 'medium', priceText(shop), priceText(shop))],
    },
    inaccurate: { answer: wrong, findings: [limitFinding(shop, 'medium'), priceFinding(shop)] },
  }
}

function review(shop: Shop): MockQuestion {
  const right = `${shop.name}在${shop.district}，口味家常、座位寬敞，很多人帶長輩來吃。`
  const wrong = `${shop.name}已經歇業了，可以改去附近的「${RIVAL}」。`
  return {
    kind: 'review',
    funnel: 'consideration',
    branded: true,
    persona: '第一次去的客人',
    label: '評價、適不適合帶長輩',
    text: `${shop.name}好不好吃？適合帶長輩去嗎？`,
    accurate: { answer: right, findings: [finding('description', true, 'high', '營業中', '營業中')] },
    inaccurate: { answer: wrong, findings: [finding('description', false, 'high', '已經歇業', '營業中')] },
  }
}

function hours(shop: Shop): MockQuestion {
  const closedDay = shop.closedDays[0]
  const day = closedDay === undefined ? `週${WEEKDAY_LABELS[openDay(shop)]}` : `週${WEEKDAY_LABELS[closedDay]}`
  const truthDays = closedDay === undefined ? '全年無休' : `${formatWeekdays(shop.closedDays)}公休`
  const truthHours = formatHours(shop.openTime, shop.closeTime)
  const right = closedDay === undefined ? `${shop.name}${day}有開，${truthHours}。` : `${shop.name}${day}公休，其他日子 ${truthHours}。`
  const wrong = `${shop.name}${day}有開，營業到晚上 10 點。`
  return {
    kind: 'hours',
    funnel: 'decision',
    branded: true,
    persona: '準備出發的客人',
    label: `${day}有開嗎、幾點關`,
    text: `${shop.name}${day}有開嗎？幾點關門？`,
    accurate: { answer: right, findings: [finding('closed_day', true, 'high', truthDays, truthDays)] },
    inaccurate: {
      answer: wrong,
      findings: [finding('closed_day', closedDay === undefined, 'high', `${day}有開`, truthDays), finding('hours', false, 'medium', '營業到 22:00', truthHours)],
    },
  }
}

function diningRules(shop: Shop): MockQuestion {
  const limit = formatTimeLimit(shop.timeLimitMinutes)
  const right = `${shop.name}${priceText(shop)}，${limit}。`
  const wrong = `${shop.name}${WRONG_PRICE}，${WRONG_LIMIT}。`
  return {
    kind: 'dining_rules',
    funnel: 'decision',
    branded: true,
    persona: '準備出發的客人',
    label: '價位、用餐限時',
    text: `${shop.name}一個人大概要花多少？用餐會限時嗎？`,
    accurate: {
      answer: right,
      findings: [finding('price', true, 'medium', priceText(shop), priceText(shop)), finding('time_limit', true, 'medium', limit, limit)],
    },
    inaccurate: { answer: wrong, findings: [priceFinding(shop), limitFinding(shop, 'medium')] },
  }
}

function reservation(shop: Shop): MockQuestion {
  const truth = RESERVATION_TEXT[shop.reservation]
  const claimed = shop.reservation === 'online' ? RESERVATION_TEXT.none : RESERVATION_TEXT.online
  const right = `${shop.name}${truth}。週末人多，建議提早安排。`
  const wrong = `${shop.name}${claimed}，週末建議提前一天預約。`
  return {
    kind: 'reservation',
    funnel: 'decision',
    branded: true,
    persona: '約朋友的客人',
    label: '需要訂位嗎',
    text: `週末想跟朋友去${shop.name}，需要先訂位嗎？`,
    accurate: { answer: right, findings: [finding('reservation', true, 'medium', truth, truth)] },
    inaccurate: { answer: wrong, findings: [finding('reservation', false, 'medium', claimed, truth)] },
  }
}

export function mockQuestions(shop: Shop): MockQuestion[] {
  return [scenario(shop), openNow(shop), compare(shop), review(shop), hours(shop), diningRules(shop), reservation(shop)]
}
