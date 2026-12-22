<script setup lang="ts">
import { SOURCE_TYPE_LABELS } from '#shared/rules/labels'

definePageMeta({ title: '修正清單' })

const fix = useFixStore()

onMounted(() => fix.load())
</script>

<template>
  <div>
    <div class="page-header">
      <div>
        <h1>修正清單</h1>
        <p>依最近一次健檢產生。去各平台改好後打勾，全部改完再重新健檢，看看 AI 有沒有跟著更新。</p>
      </div>
    </div>

    <div v-if="fix.loading" class="card">
      <div class="skeleton" style="width: 50%" />
      <div class="skeleton" />
    </div>
    <div v-else-if="fix.error" class="callout callout-rose" role="alert">
      <i class="ph ph-warning-circle" aria-hidden="true" />
      <span>{{ fix.error }}</span>
      <button type="button" class="btn btn-sm" style="margin-left: auto" @click="fix.load()">重試</button>
    </div>
    <section v-else-if="fix.tasks.length === 0" class="card empty-state">
      <i class="ph ph-check-circle" aria-hidden="true" />
      <strong>沒有需要修正的項目</strong>
      <span>還沒健檢的話，先到「健檢報告」開始第一次健檢。</span>
      <NuxtLink to="/" class="btn btn-sm" style="margin-top: 8px">前往健檢報告</NuxtLink>
    </section>
    <section v-else class="card">
      <div class="card-head">
        <div>
          <div class="card-title">已完成 {{ fix.doneCount }} / {{ fix.tasks.length }} 項</div>
          <div class="card-sub">嚴重度高的排在前面</div>
        </div>
      </div>
      <div class="progress" role="progressbar" :aria-valuenow="fix.doneCount" aria-valuemin="0" :aria-valuemax="fix.tasks.length">
        <span :style="{ width: `${(fix.doneCount / fix.tasks.length) * 100}%` }" />
      </div>
      <ol class="task-list">
        <li v-for="task in fix.tasks" :key="task.id" class="task" :class="{ 'task--done': task.done }">
          <label class="task-check">
            <input type="checkbox" :checked="task.done" @change="fix.toggle(task)" />
            <span class="sr-only">標記完成</span>
          </label>
          <div>
            <div class="task-title">{{ task.action }}</div>
            <div class="task-meta">
              <SeverityBadge :severity="task.severity" />
              <span><i class="ph ph-chat-circle-dots" aria-hidden="true" />{{ task.reason }}</span>
            </div>
            <ul class="task-sources">
              <li v-for="source in task.sources" :key="source.id">
                <span class="pill pill-gray">{{ SOURCE_TYPE_LABELS[source.type] }}</span>
                <span class="task-source-body">
                  <a :href="source.link" target="_blank" rel="noopener noreferrer">{{ source.site }}｜{{ source.title }}<i class="ph ph-arrow-square-out" aria-hidden="true" /></a>
                  <small class="muted">{{ source.year ? `${source.year}・` : '' }}{{ source.note }}</small>
                </span>
              </li>
              <li>
                <span class="pill pill-gray">自家</span>
                <span class="task-source-body">
                  <span>Google 地圖、IG</span>
                  <small class="muted">你能直接改的地方，也一起更新</small>
                </span>
              </li>
            </ul>
          </div>
        </li>
      </ol>
      <div class="form-actions">
        <span class="muted" style="margin-right: auto; font-size: 13px">AI 更新資訊需要時間，改完後隔幾天再重新健檢比較準。</span>
        <NuxtLink :to="{ path: '/', query: { run: '1' } }" class="btn" :class="fix.allDone ? 'btn-primary' : ''">
          <i class="ph ph-arrow-clockwise" aria-hidden="true" />改好了，重新健檢
        </NuxtLink>
      </div>
    </section>
  </div>
</template>
