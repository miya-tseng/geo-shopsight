<script setup lang="ts">
const props = defineProps<{ rows: QuestionRow[] }>()
const selectedId = defineModel<string | null>('selectedId', { required: true })

const sections = computed(() => [
  { title: '找店時，AI 會推薦你嗎？', rows: props.rows.filter((row) => !row.question.branded) },
  { title: '問到你的店時，AI 講對了嗎？', rows: props.rows.filter((row) => row.question.branded) },
])
</script>

<template>
  <nav class="question-nav" aria-label="問題">
    <section v-for="section in sections" :key="section.title">
      <h2 class="question-nav-title">{{ section.title }}</h2>
      <ul>
        <li v-for="row in section.rows" :key="row.question.id">
          <button
            type="button"
            class="question-nav-item"
            :class="{ 'is-active': row.question.id === selectedId }"
            :aria-current="row.question.id === selectedId ? 'true' : undefined"
            @click="selectedId = row.question.id"
          >
            <span class="question-nav-label">{{ row.question.label }}</span>
            <span v-if="row.problemCount > 0" class="question-nav-count is-bad">
              <i class="ph ph-x" aria-hidden="true" />{{ row.problemCount }}
            </span>
            <span v-else class="question-nav-count is-good"><i class="ph ph-check" aria-hidden="true" /></span>
          </button>
        </li>
      </ul>
    </section>
  </nav>
</template>
