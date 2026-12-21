# ShopSight：在地店家的 GEO 健檢（Prototype）

附近這麼多家，AI 為什麼推薦隔壁、不推薦你？ShopSight 用客人常問的問題去問 ChatGPT、Gemini、AI Overviews、AI Mode，和店家資料逐項比對，找出 AI 沒推薦你、講錯你的地方，以及錯誤是從哪篇文章來的。

- 產品提案：`docs/簡報/ShopSight_產品提案_2頁.pdf`
- 決策紀錄：`docs/adr/`

> 目前狀態：**前端 prototype 可操作，使用 Mock API**；後端 .NET 專案已建立分層架構，核心流程開發中。示範資料皆為虛構。

## 核心流程

```
填店家資料 → 一鍵健檢 → 看報告與來源 → 照清單修正 → 重新健檢（回到第 2 步）
```

| 頁面 | 路徑 | 功能 |
|---|---|---|
| 健檢報告 | `/` | 第一次使用時引導；健檢後顯示能見度、能見度排名、講對率。分「數據總覽」（排名、趨勢、各平台表現、引用來源）與「逐題看回答」（7 題 × 4 個 AI 的回答與錯誤） |
| 來源分析 | `/sources` | AI 引用的文章依「寫錯你」「只推競品」「寫對你」分組，依影響題數排序 |
| 修正清單 | `/fix` | 依嚴重度排序，列出要改的文章與自家平台；打勾標記完成，改完重新健檢 |
| 店家資料 | `/shop` | 地址（全台 22 縣市、368 鄉鎮市區）、營業時間、公休日、訂位方式、用餐限時、每人價位；「儲存並開始健檢」 |

### 健檢的 7 個問題

依店家資料自動產生，涵蓋客人從找店到出發的三個階段：

| 階段 | 類型 | 例子 | 檢查什麼 |
|---|---|---|---|
| 認知・找店 | 非品牌題 | 週六晚上想在大安區找間適合 6 個人聚餐、可以訂位、人均 300～600 元的餐廳？ | 有沒有被推薦 |
| 認知・找店 | 非品牌題 | 今天週六晚上 7 點，大安區附近還有開的餐廳嗎？ | 有沒有被推薦 |
| 考慮・比較 | 品牌題 | 巷口小館和青禾餐館，哪間比較適合家庭聚餐？ | 限時、價位 |
| 考慮・比較 | 品牌題 | 巷口小館好不好吃？適合帶長輩去嗎？ | 營業狀態 |
| 決策・出發前 | 品牌題 | 巷口小館週一有開嗎？幾點關門？ | 公休日、營業時間 |
| 決策・出發前 | 品牌題 | 巷口小館一個人大概要花多少？用餐會限時嗎？ | 價位、限時 |
| 決策・出發前 | 品牌題 | 週末想跟朋友去巷口小館，需要先訂位嗎？ | 訂位方式 |

### 指標

| 指標 | 算法 |
|---|---|
| 能見度 | 非品牌題的回答中，有提到這家店的比例 |
| 能見度排名 | 依能見度和 AI 提到的其他店家比較，同分同名次 |
| 講對率 | 品牌題的回答中，完全沒有講錯的比例 |
| 嚴重度 | 公休日講錯、說已歇業：高；營業時間、限時、價位、訂位講錯、沒被推薦：中 |

## 環境需求

| 項目 | 版本 |
|---|---|
| Node.js | 20 以上（開發時使用 26） |
| npm | 10 以上 |
| .NET SDK | 10.0（`global.json` 指定 10.0.404） |
| Docker | 後端資料庫與整合測試使用 |

## 啟動方式

### 前端（Mock API）

```bash
cd frontend
npm install
npm run dev -- --port 3123
```

打開 http://localhost:3123 ，選一個示範帳號進入。畫面右上角顯示「Mock API」。

Mock 資料存在瀏覽器的 sessionStorage，關閉分頁即還原。

其他指令：

```bash
npm test
npm run typecheck
npm run build
```

### 後端

需要 Docker（啟動 PostgreSQL；整合測試也會用 Testcontainers 自動建立資料庫）。

```bash
cd backend
docker compose up -d
dotnet run --project src/ShopSight.Api --launch-profile http
```

| 網址 | 用途 |
|---|---|
| http://localhost:5180/swagger | Swagger UI（只在 Development 環境開放） |
| http://localhost:5180/health | 檢查 API 與資料庫連線，正常時回傳 `Healthy` |

`appsettings.Development.json` 的資料庫帳密只用於本機 Docker，不是正式環境的密碼；正式環境改用環境變數 `ConnectionStrings__Default`。

```bash
dotnet test
```

前端設定 `NUXT_PUBLIC_API_MODE=http` 後，會把 `/api/**` 轉到 `SHOPSIGHT_API_URL`（預設 `http://localhost:5180`）。

## 測試資料

| 帳號 | 店家 | 資料 |
|---|---|---|
| 示範帳號 A | 巷口小館（台菜餐廳，臺北市大安區） | 11:30–21:00，週一公休，電話訂位，限時 90 分鐘，人均 300～600 元 |
| 示範帳號 B | 木白食堂（日式定食，臺北市中正區） | 11:00–20:30，週三公休，線上訂位，不限時，人均 600～1,000 元 |

競品（青禾餐館、好日子廚房、午後小館）、文章（小胖吃台北、週末吃什麼、PTT、Dcard 等）都是虛構的，網址使用 `example.com`。

## 哪些是真的、哪些是模擬的

| 項目 | 狀態 |
|---|---|
| 店家資料的編輯與欄位驗證 | 可用（前端驗證） |
| 依店家資料產生 7 題 | 可用 |
| 健檢報告、來源分析、修正清單的畫面與計算 | 可用 |
| 修正清單打勾、重新健檢、趨勢 | 可用 |
| AI 的回答與引用文章 | **模擬**：Mock API 依題型產生固定回答；打勾的修正項目在下次健檢會視為已修正，用來展示「修正 → 重新健檢」的循環 |
| 示範帳號登入、資料隔離 | **模擬**：Mock API 依帳號隔離資料 |
| 資料儲存 | **模擬**：瀏覽器 sessionStorage |
| 後端 API | 開發中（見下方「後端範圍」） |

## 驗收步驟

### 正常情境：健檢 → 修正 → 重新健檢

1. 選「示範帳號 A」進入，點「開始健檢」。
2. **預期與實際**：約 2 秒後出現報告。能見度 25%、能見度排名 #4／4 家、講對率 55%，標題為「有 2 項錯誤會讓客人白跑，先修這幾項」。
3. 切到「逐題看回答」，點「週一有開嗎、幾點關」。
4. **預期與實際**：ChatGPT、AI Overviews 講錯「週一有開」，其實是「週一公休」，嚴重度高；引用來源是部落客「小胖吃台北」，標示「寫錯了」。
5. 點左側「修正清單」，把前 4 項打勾，點「改好了，重新健檢」。
6. **預期與實際**：能見度 100%（比上次 +75%）、能見度排名 #1、講對率 60%（比上次 +5%）；能見度趨勢出現兩個點。

### 異常情境：錯誤的店家資料與回復

1. 點左側「店家資料」，清空店名，用餐時間選「限時」並填 `10`。
2. 點「只儲存」。
3. **預期與實際**：表單擋下，店名顯示「請填寫店名」，限時顯示「限時請填 30～480 分鐘的整數；不限時請選「不限時」」；已填的其他欄位保留。
4. 補上店名、限時改為 `90` 後再儲存，出現「已儲存」提示與「重新健檢」按鈕。

## 資安

| # | 風險 | 防護 | 驗證方式 | 結果 |
|---|---|---|---|---|
| 1 | **XSS**：AI 回答、引用文章是外部內容 | 一律以文字插值顯示，不使用 `v-html`；外部連結以 `rel="noopener noreferrer"` 開新分頁 | `grep -rn "v-html" frontend/app` | 沒有使用 `v-html`；3 個外部連結都有 `noopener` |
| 2 | **點擊劫持等** | 回應加上 `X-Frame-Options: DENY`、`X-Content-Type-Options: nosniff`、`Referrer-Policy` | `curl -D - -o /dev/null http://localhost:3123/` | 三個標頭都有：`x-frame-options: DENY`、`x-content-type-options: nosniff`、`referrer-policy: strict-origin-when-cross-origin` |
| 3 | **越權存取** | 授權由後端判斷：每支 API 從 session 取得登入者，查詢一律帶上擁有者條件；不是自己的資料回 404 | 整合測試：A 登入後讀取 B 的資料 | 【後端實作後填寫】 |
| 4 | **輸入驗證、SQL Injection** | 後端 Domain 驗證每個欄位，前端驗證只為了即時提示；資料庫只用 EF Core 參數化查詢 | 整合測試：送出格式錯誤的資料 | 【後端實作後填寫】 |
| 5 | **金鑰外洩** | 金鑰放 user-secrets 或環境變數，不寫進程式碼；日誌不印出含金鑰的網址；`.env` 列入 `.gitignore` | 檢查設定檔與日誌 | 【後端實作後填寫】 |
| 6 | **付費 API 被濫用** | 同一家店 10 分鐘內不能重複健檢，回 429 | 整合測試：連續健檢兩次 | 【後端實作後填寫】 |

## 架構

```
frontend/                     Nuxt 4（Vue 3）＋ Pinia，ssr: false
  app/api/                    API 介面；mock/（Mock API）與 http.ts（呼叫 .NET）二擇一
  app/pages/                  健檢報告、來源分析、修正清單、店家資料
  app/components/             報告、排名、趨勢圖、表單等元件
  app/stores/                 session、店家、健檢、修正清單
  app/utils/health.ts         報告的指標計算（Mock 階段由前端計算）
  shared/                     型別與前端驗證規則（地區清單、時間、欄位驗證）
  tests/                      Vitest 單元測試
backend/                      .NET 10
  src/ShopSight.Api           API、Swagger、錯誤回應
  src/ShopSight.Application   use case 與對外介面
  src/ShopSight.Domain        店家、健檢、核對規則（DDD）
  src/ShopSight.Infrastructure  EF Core、PostgreSQL、AI 回答來源
  tests/ShopSight.UnitTests   NUnit 單元測試
  tests/ShopSight.IntegrationTests  NUnit 整合測試
docs/
  02_調查資料.md               公開資料與來源
  03_實測紀錄.md               AI 推薦餐廳的實測結果
  04_競品分析.md               hogiah、BrightLocal 等競品比較
  adr/                        決策紀錄
  簡報/                       產品提案 PDF 與原始 HTML
```

切換 Mock 與 .NET：`app/api/index.ts` 依 `runtimeConfig.public.apiMode` 選擇 `mock` 或 `http`，頁面與 store 不需要修改。

## 後端範圍

本次後端只做一條核心業務流程：**建立店家資料 → 健檢 → 查詢結果**。

| API | 說明 |
|---|---|
| `POST /api/session`、`GET /api/session` | 示範帳號登入 |
| `GET /api/shop`、`PUT /api/shop` | 查詢、更新自己的店家資料 |
| `POST /api/health-checks` | 執行健檢（AI 回答先用固定的模擬資料） |
| `GET /api/health-checks/latest` | 查詢最新一次健檢 |

## 尚未完成與下一步

- 後端核心流程與整合測試；前端改接 .NET API
- 修正清單打勾、歷史紀錄、來源分析的 API
- 用 SerpApi 取得真實 AI 回答，用 Gemini 從回答抽出店家資訊
- 定期自動監測（每次健檢約 NT$15，先驗證店家願意付費）
- 跨分店比較
