# 決策紀錄（ADR）

每份 ADR 回答一個問題：為什麼選這個，而不是另一個明顯的替代方案。只記錄影響題目方向、系統架構與資安的決定；題目、指標與嚴重度等細節寫在專案 [README](../../README.md#指標)。新增時從[範本](template.md)開始。

狀態：`Proposed`（草稿，待確認）、`Accepted`（已確認）。

| ADR | 問題 | 類型 | 狀態 |
| --- | --- | --- | --- |
| [ADR-0001](0001-why-local-geo-check.md) | 為什麼做「在地店家的 GEO 健檢」，而不是其他題目？ | 產品 | Proposed |
| [ADR-0002](0002-why-dotnet-and-postgresql.md) | 為什麼後端用 .NET 與 PostgreSQL，而不是 Python 或 Java？ | 架構 | Proposed |
| [ADR-0003](0003-why-serpapi.md) | 為什麼用 SerpApi 取得 AI 回答，而不是直接呼叫 OpenAI、Gemini API？ | 外部服務 | Proposed |
