<script setup lang="ts">
import { FUNNEL_LABELS, PLATFORMS, platformLabel } from '#shared/rules/labels'

const props = defineProps<{ row: QuestionRow }>()

const groups = computed(() => groupByAnswer(props.row.results))

function platformsText(group: AnswerGroup): string {
  return group.platforms.length === PLATFORMS.length ? `${PLATFORMS.length} 個 AI` : group.platforms.map(platformLabel).join('、')
}
</script>

<template>
  <article class="answer-panel">
    <header class="answer-panel-head">
      <span class="question-tags">
        <span class="pill pill-gray">{{ FUNNEL_LABELS[row.question.funnel] }}</span>
        <span class="muted">{{ row.question.persona }}會這樣問</span>
      </span>
      <h3>「{{ row.question.text }}」</h3>
    </header>

    <section v-for="group in groups" :key="group.answer" class="answer-group" :class="group.problems.length > 0 ? 'is-bad' : 'is-good'">
      <div class="answer-group-head">
        <i class="ph" :class="group.problems.length > 0 ? 'ph-x-circle' : 'ph-check-circle'" aria-hidden="true" />
        <strong>{{ platformsText(group) }}</strong>
        <span class="muted">{{ group.problems.length > 0 ? (row.question.branded ? '講錯了' : '沒有推薦你') : row.question.branded ? '講對了' : '有推薦你' }}</span>
      </div>
      <ul v-if="group.problems.length > 0" class="answer-problems">
        <li v-for="problem in group.problems" :key="problem.field + problem.claimed">
          <SeverityBadge :severity="problem.severity" />
          <span>
            <template v-if="problem.field === 'visibility'">{{ problem.claimed }}</template>
            <template v-else>AI 說<b class="text-rose">「{{ problem.claimed }}」</b>，其實是<b>「{{ problem.truth }}」</b></template>
          </span>
        </li>
      </ul>
      <blockquote class="answer-quote">{{ group.answer }}</blockquote>
      <div class="answer-sources">
        <span class="muted">AI 引用：</span>
        <SourceTag v-for="reference in group.references" :key="reference.id" :reference="reference" />
      </div>
    </section>

    <footer class="answer-panel-foot">
      <NuxtLink to="/sources" class="muted">看所有來源怎麼寫你 →</NuxtLink>
      <NuxtLink v-if="row.problemCount > 0" to="/fix" class="btn btn-sm btn-dark">看要怎麼修正<i class="ph ph-arrow-right" aria-hidden="true" /></NuxtLink>
    </footer>
  </article>
</template>
