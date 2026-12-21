<script setup lang="ts">
import type { AnswerReference } from '#shared/types'
import { SOURCE_STANCE_LABELS, SOURCE_TYPE_LABELS } from '#shared/rules/labels'

defineProps<{ reference: AnswerReference }>()

const STANCE_ICONS = { correct: 'ph-check-circle', incorrect: 'ph-warning-circle', missing: 'ph-minus-circle' } as const
</script>

<template>
  <span class="source-tag">
    <span class="pill pill-gray">{{ SOURCE_TYPE_LABELS[reference.type] }}</span>
    <a :href="reference.link" target="_blank" rel="noopener noreferrer" class="source-tag-site">{{ reference.site }}</a>
    <span class="source-stance" :class="`source-stance--${reference.stance}`">
      <i class="ph" :class="STANCE_ICONS[reference.stance]" aria-hidden="true" />{{ SOURCE_STANCE_LABELS[reference.stance] }}
    </span>
  </span>
</template>
