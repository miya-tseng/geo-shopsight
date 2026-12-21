<script setup lang="ts">
const props = defineProps<{ options: string[]; label: string; invalid?: boolean }>()
const model = defineModel<string>({ required: true })

const open = ref(false)
const activeIndex = ref(0)
const root = ref<HTMLElement | null>(null)
const list = ref<HTMLElement | null>(null)
const listId = useId()

function show() {
  activeIndex.value = Math.max(0, props.options.indexOf(model.value))
  open.value = true
  nextTick(scrollToActive)
}

function close() {
  open.value = false
}

function choose(option: string) {
  model.value = option
  close()
}

function scrollToActive() {
  list.value?.children[activeIndex.value]?.scrollIntoView({ block: 'nearest' })
}

function move(step: number) {
  if (!open.value) {
    show()
    return
  }
  activeIndex.value = (activeIndex.value + step + props.options.length) % props.options.length
  nextTick(scrollToActive)
}

function selectActive() {
  if (open.value) {
    choose(props.options[activeIndex.value]!)
  } else {
    show()
  }
}

function onOutside(event: MouseEvent) {
  if (root.value && !root.value.contains(event.target as Node)) {
    close()
  }
}

onMounted(() => document.addEventListener('mousedown', onOutside))
onBeforeUnmount(() => document.removeEventListener('mousedown', onOutside))
</script>

<template>
  <div ref="root" class="select-menu">
    <button
      type="button"
      class="select select-menu-trigger"
      role="combobox"
      :aria-label="label"
      :aria-expanded="open"
      :aria-controls="listId"
      :aria-invalid="invalid"
      @click="open ? close() : show()"
      @keydown.down.prevent="move(1)"
      @keydown.up.prevent="move(-1)"
      @keydown.enter.prevent="selectActive"
      @keydown.esc="close"
    >
      {{ model }}
    </button>
    <ul v-if="open" :id="listId" ref="list" class="select-menu-list" role="listbox" :aria-label="label">
      <li
        v-for="(option, index) in options"
        :key="option"
        role="option"
        class="select-menu-option"
        :class="{ 'is-active': index === activeIndex }"
        :aria-selected="option === model"
        @mousedown.prevent="choose(option)"
        @mouseenter="activeIndex = index"
      >
        <span>{{ option }}</span>
        <i v-if="option === model" class="ph ph-check" aria-hidden="true" />
      </li>
    </ul>
  </div>
</template>
