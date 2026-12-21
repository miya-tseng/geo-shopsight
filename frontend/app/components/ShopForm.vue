<script setup lang="ts">
import type { FieldError, PriceRange, ReservationPolicy, Shop, ShopInput, Weekday } from '#shared/types'
import { PRICE_LABELS, RESERVATION_LABELS } from '#shared/rules/labels'
import { CITIES, districtsOf } from '#shared/rules/areas'
import { WEEKDAY_LABELS, crossesMidnight, isValidTime } from '#shared/rules/time'
import { validateShopInput } from '#shared/rules/validation'

const props = defineProps<{ shop: Shop }>()

const shopStore = useShopStore()

const form = reactive<ShopInput>({
  name: props.shop.name,
  category: props.shop.category,
  city: props.shop.city,
  district: props.shop.district,
  address: props.shop.address,
  telephone: props.shop.telephone,
  openTime: props.shop.openTime,
  closeTime: props.shop.closeTime,
  closedDays: [...props.shop.closedDays],
  reservation: props.shop.reservation,
  timeLimitMinutes: props.shop.timeLimitMinutes,
  priceRange: props.shop.priceRange,
})

const errors = ref<FieldError[]>([])
const submitting = ref(false)
const failure = ref('')
const saved = ref(false)

const weekdays = ([1, 2, 3, 4, 5, 6, 0] as Weekday[]).map((day) => ({ day, label: `週${WEEKDAY_LABELS[day]}` }))
const yesNo = (yes: string, no: string) => [
  { value: true, label: yes },
  { value: false, label: no },
]
const limitOptions = yesNo('限時', '不限時')
const reservationOptions = (Object.keys(RESERVATION_LABELS) as ReservationPolicy[]).map((value) => ({ value, label: RESERVATION_LABELS[value] }))
const priceOptions = (Object.keys(PRICE_LABELS) as PriceRange[]).map((value) => ({ value, label: PRICE_LABELS[value] }))

const districts = computed(() => districtsOf(form.city))

watch(
  () => form.city,
  () => {
    if (!districts.value.includes(form.district)) {
      form.district = districts.value[0] ?? ''
    }
  },
)

const timeLimited = computed({
  get: () => form.timeLimitMinutes !== null,
  set: (limited: boolean) => {
    form.timeLimitMinutes = limited ? (form.timeLimitMinutes ?? 90) : null
  },
})

const overnight = computed(
  () => isValidTime(form.openTime) && isValidTime(form.closeTime) && form.openTime !== form.closeTime && crossesMidnight(form.openTime, form.closeTime),
)

function toggleDay(day: Weekday) {
  form.closedDays = form.closedDays.includes(day) ? form.closedDays.filter((item) => item !== day) : [...form.closedDays, day]
}

async function submit(event: SubmitEvent) {
  const runAfterSave = (event.submitter as HTMLButtonElement | null)?.value === 'run'
  failure.value = ''
  saved.value = false
  errors.value = validateShopInput(form)
  if (errors.value.length > 0) {
    return
  }
  submitting.value = true
  try {
    await shopStore.update({ ...form })
    if (runAfterSave) {
      await navigateTo({ path: '/', query: { run: '1' } })
      return
    }
    saved.value = true
  } catch (error) {
    errors.value = toFieldErrors(error)
    failure.value = toErrorMessage(error)
  } finally {
    submitting.value = false
  }
}

watch(form, () => (saved.value = false))
</script>

<template>
  <form class="card" novalidate @submit.prevent="submit($event as SubmitEvent)">
    <div v-if="failure" class="callout callout-rose" role="alert" style="margin-bottom: 18px">
      <i class="ph ph-warning-circle" aria-hidden="true" />
      <span>{{ failure }}</span>
    </div>

    <section class="form-section">
      <h2 class="form-section-title"><i class="ph ph-storefront" aria-hidden="true" />基本資料</h2>
      <div class="form-grid">
        <label class="field">
          <span class="field-label">店名</span>
          <input v-model="form.name" class="input" type="text" maxlength="40" placeholder="例如：巷口小館" :aria-invalid="!!errorFor(errors, 'name')" />
          <small v-if="errorFor(errors, 'name')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'name') }}</small>
        </label>
        <label class="field">
          <span class="field-label">店家類型</span>
          <input v-model="form.category" class="input" type="text" maxlength="20" placeholder="例如：台菜餐廳" :aria-invalid="!!errorFor(errors, 'category')" />
          <small v-if="errorFor(errors, 'category')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'category') }}</small>
        </label>
        <fieldset class="field field-wide">
          <legend class="field-label" style="margin-bottom: 6px">地址</legend>
          <div class="address-row">
            <SelectMenu v-model="form.city" :options="CITIES" label="縣市" />
            <SelectMenu v-model="form.district" :options="districts" label="鄉鎮市區" :invalid="!!errorFor(errors, 'district')" />
            <input v-model="form.address" class="input" type="text" maxlength="120" placeholder="路段與門牌，例如：復興南路一段 50 號" aria-label="路段與門牌" :aria-invalid="!!errorFor(errors, 'address')" />
          </div>
          <small v-if="errorFor(errors, 'district')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'district') }}</small>
          <small v-if="errorFor(errors, 'address')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'address') }}</small>
        </fieldset>
        <label class="field">
          <span class="field-label">電話（選填）</span>
          <input v-model="form.telephone" class="input" type="tel" maxlength="20" placeholder="02-0000-0000" :aria-invalid="!!errorFor(errors, 'telephone')" />
          <small v-if="errorFor(errors, 'telephone')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'telephone') }}</small>
        </label>
      </div>
    </section>

    <section class="form-section">
      <h2 class="form-section-title"><i class="ph ph-clock" aria-hidden="true" />營業時間</h2>
      <div class="field">
        <span class="field-label">每天營業</span>
        <div class="field-inline">
          <input v-model="form.openTime" class="input time-input" type="time" aria-label="開始營業" :aria-invalid="!!errorFor(errors, 'openTime')" />
          <span class="muted">到</span>
          <input v-model="form.closeTime" class="input time-input" type="time" aria-label="結束營業" :aria-invalid="!!errorFor(errors, 'closeTime')" />
        </div>
        <small v-if="overnight" class="field-hint"><i class="ph ph-moon" aria-hidden="true" /> 結束時間早於開始時間，視為營業到隔天</small>
        <small v-if="errorFor(errors, 'openTime')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'openTime') }}</small>
        <small v-if="errorFor(errors, 'closeTime')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'closeTime') }}</small>
      </div>
      <fieldset class="field" style="margin-top: 16px">
        <legend class="field-label" style="margin-bottom: 6px">公休日（沒有就不選）</legend>
        <div class="chip-row">
          <label v-for="item in weekdays" :key="item.day" class="chip" :class="{ active: form.closedDays.includes(item.day) }">
            <input type="checkbox" :checked="form.closedDays.includes(item.day)" @change="toggleDay(item.day)" />
            {{ item.label }}
          </label>
        </div>
        <small v-if="errorFor(errors, 'closedDays')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'closedDays') }}</small>
      </fieldset>
    </section>

    <section class="form-section">
      <h2 class="form-section-title"><i class="ph ph-chat-circle-dots" aria-hidden="true" />客人常問的條件</h2>
      <p class="form-section-sub">AI 推薦時會依這些條件篩選，請照實際狀況選。</p>
      <div class="setting-row">
        <span class="setting-label"><i class="ph ph-hourglass" aria-hidden="true" />用餐時間</span>
        <div class="setting-control">
          <SegmentedControl v-model="timeLimited" :options="limitOptions" label="用餐時間" />
          <span v-if="timeLimited" class="field-inline">
            <input v-model.number="form.timeLimitMinutes" class="input minutes-input" type="number" min="30" max="480" step="10" aria-label="限時分鐘數" :aria-invalid="!!errorFor(errors, 'timeLimitMinutes')" />
            <span class="muted">分鐘</span>
          </span>
        </div>
      </div>
      <small v-if="errorFor(errors, 'timeLimitMinutes')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'timeLimitMinutes') }}</small>
      <div class="setting-row">
        <span class="setting-label"><i class="ph ph-phone" aria-hidden="true" />訂位方式</span>
        <SegmentedControl v-model="form.reservation" :options="reservationOptions" label="訂位方式" />
      </div>
      <div class="setting-row">
        <span class="setting-label"><i class="ph ph-coins" aria-hidden="true" />每人價位</span>
        <SegmentedControl v-model="form.priceRange" :options="priceOptions" label="每人價位" />
      </div>
      <small v-if="errorFor(errors, 'priceRange')" class="field-error"><i class="ph ph-warning-circle" aria-hidden="true" />{{ errorFor(errors, 'priceRange') }}</small>
    </section>

    <div v-if="saved" class="callout callout-teal saved-banner" role="status">
      <i class="ph ph-check-circle" aria-hidden="true" />
      <span><strong>已儲存。</strong>AI 的回答還沒用新資料比對過，重新健檢看看結果有沒有變。</span>
      <NuxtLink :to="{ path: '/', query: { run: '1' } }" class="btn btn-sm btn-primary">重新健檢<i class="ph ph-arrow-right" aria-hidden="true" /></NuxtLink>
    </div>
    <div class="form-actions">
      <button type="submit" value="save" class="btn" :disabled="submitting">只儲存</button>
      <button type="submit" value="run" class="btn btn-primary" :disabled="submitting">
        <i class="ph" :class="submitting ? 'ph-circle-notch spin' : 'ph-magnifying-glass'" aria-hidden="true" />
        {{ submitting ? '儲存中…' : '儲存並開始健檢' }}
      </button>
    </div>
  </form>
</template>
