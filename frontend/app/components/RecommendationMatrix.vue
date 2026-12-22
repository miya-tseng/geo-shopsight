<script setup lang="ts">
import type { HealthCheck } from '#shared/types'
import { PLATFORMS, platformLabel } from '#shared/rules/labels'

const props = defineProps<{ check: HealthCheck }>()

const grid = computed(() => recommendationGrid(props.check, PLATFORMS.map((platform) => platform.value)))
</script>

<template>
  <div class="recommend-matrix">
    <div class="recommend-matrix-title">找店時，誰推薦了你</div>
    <table>
      <thead>
        <tr>
          <th scope="col" />
          <th v-for="question in grid.questions" :key="question.id" scope="col" :title="question.text">{{ question.label }}</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="row in grid.rows" :key="row.platform">
          <th scope="row">{{ platformLabel(row.platform) }}</th>
          <td v-for="(cell, index) in row.cells" :key="index">
            <span v-if="cell === null" class="recommend-cell recommend-cell--none">沒有資料</span>
            <span v-else-if="cell.recommendsYou" class="recommend-cell recommend-cell--yes"><i class="ph ph-check" aria-hidden="true" />推薦你</span>
            <span v-else class="recommend-cell recommend-cell--no">
              <i class="ph ph-x" aria-hidden="true" />{{ cell.others.length > 0 ? `推薦「${cell.others[0]}」` : '沒推薦你' }}
            </span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>
