# ShopSight：在地店家的 GEO 健檢（Prototype）

附近這麼多家，AI 為什麼推薦隔壁、不推薦你？ShopSight 用客人常問的問題去問 Gemini、AI Overviews、AI Mode（ChatGPT 需 SerpApi 付費方案），和店家資料逐項比對，找出 AI 沒推薦你、講錯你的地方，以及 AI 引用了哪些網頁。

## 初試繳交文件

| 項目 | 檔案 | 內容 |
|---|---|---|
| A 產品提案 | [ShopSight_產品提案_2頁.pdf](docs/簡報/ShopSight_產品提案_2頁.pdf) | Q1～Q5：痛點、競品與差異化、MVP 範圍、走向市場、14 天驗證計畫 |
| B MVP 與程式碼 | 本 repo | 環境需求、啟動方式、測試資料、驗收步驟見下方各節 |
| C AI 使用與資安紀錄 | [PDF](docs/簡報/ShopSight_AI使用與資安紀錄.pdf)・[Markdown](docs/05_AI使用與資安紀錄.md) | 代表性提示詞、我的判斷與修正、5 項風險對照、防護實測 |
| D 成果展示 | [ShopSight_成果展示.pdf](docs/成果展示/ShopSight_成果展示.pdf) | 截圖與操作步驟：核心流程、異常處理、最有價值的設計、尚未解決的問題 |
| D 補充：操作影片 | [ShopSight_Demo.webm](docs/成果展示/ShopSight_Demo.webm) | 約 2 分半、無聲附字幕。實際操作前端與 Swagger：填資料 → 健檢報告 → 來源分析 → 修正清單，以及前端提示、404、422、429 等異常處理。若無法在 GitHub 直接播放，請下載後用 Chrome 開啟 |

其他文件：[架構圖](docs/架構圖.png)・[決策紀錄（ADR）](docs/adr/)・[實測紀錄](docs/03_實測紀錄.md)・[競品分析](docs/04_競品分析.md)

![ShopSight 端到端架構](docs/架構圖.png)

> 目前狀態：**後端核心流程可用**（.NET 10 Web API ＋ PostgreSQL，透過 SerpApi 取得真實 AI 回答）；前端 Nuxt 可切換「Mock API」與「.NET API」兩種模式。

## 核心流程

```
填店家資料 → 一鍵健檢 → 看報告與來源 → 照清單修正 → 重新健檢（回到第 2 步）
```

| 頁面 | 路徑 | 功能 |
|---|---|---|
| 健檢報告 | `/` | 一句話結論、推薦矩陣（每個 AI × 每個找店問題）、能見度排名、講對率、趨勢；「逐題看回答」可看每個 AI 的原文與錯誤 |
| 來源分析 | `/sources` | AI 引用的網頁，依「寫錯你」「只推競品」「寫對你」分組 |
| 修正清單 | `/fix` | 依嚴重度排序；打勾標記完成，改完重新健檢 |
| 店家資料 | `/shop` | 地址（全台 22 縣市、368 鄉鎮市區）、營業時間、公休日、訂位方式、用餐限時、每人價位 |

### 健檢的 7 個問題

依店家資料自動產生，涵蓋客人從找店到出發的三個階段：

| 階段 | 類型 | 例子 | 檢查什麼 |
|---|---|---|---|
| 認知・找店 | 非品牌題 | 週末想在大安區找間適合聚餐的台菜餐廳，有推薦嗎？ | 有沒有被推薦、推薦了哪些競品 |
| 認知・找店 | 非品牌題 | 今天週日晚上 7 點，大安區附近還有開的餐廳嗎？（星期依營業日產生） | 有沒有被推薦 |
| 考慮・比較 | 品牌題 | 巷口小館適合家庭聚餐嗎？大概要花多少？ | 價位、限時 |
| 考慮・比較 | 品牌題 | 巷口小館好不好吃？適合帶長輩去嗎？ | 是否說已歇業 |
| 決策・出發前 | 品牌題 | 巷口小館週一有開嗎？幾點關門？ | 公休日、關門時間 |
| 決策・出發前 | 品牌題 | 巷口小館一個人大概要花多少？用餐會限時嗎？ | 價位、限時 |
| 決策・出發前 | 品牌題 | 週末想跟朋友去巷口小館，需要先訂位嗎？ | 訂位方式 |

### 指標

| 指標 | 算法 |
|---|---|
| 能見度 | 非品牌題的回答中，有提到這家店的比例 |
| 能見度排名 | 和競品比較能見度，同分同名次。競品是 Google 地圖上「同縣市區＋同類型」的店家（每次健檢查一次） |
| 講對率 | 品牌題的回答中，完全沒有講錯的比例 |
| 嚴重度 | 公休日講錯、說已歇業：高；關門時間、限時、價位、訂位講錯、沒被推薦：中 |

## 環境需求

| 項目 | 版本 |
|---|---|
| .NET SDK | 10.0（`global.json` 指定 10.0.404） |
| Docker | PostgreSQL 17 與整合測試（Testcontainers）使用 |
| Node.js | 20 以上（開發時使用 26） |
| npm | 10 以上 |
| SerpApi 金鑰 | 選用。沒有設定時，所有店家都使用固定的模擬回答 |

## 啟動方式

### 1. 後端

先啟動 Docker（Docker Desktop 或 OrbStack），再執行：

```bash
cd backend
docker compose up -d
dotnet run --project src/ShopSight.Api --launch-profile http
```

啟動時會自動套用 migration，並建立示範店「巷口小館」。

| 網址 | 用途 |
|---|---|
| http://localhost:5180/swagger | Swagger UI（只在 Development 環境開放） |
| http://localhost:5180/health | 檢查 API 與資料庫連線，正常時回傳 `Healthy` |

`appsettings.Development.json` 的資料庫帳密只用於本機 Docker；正式環境改用環境變數 `ConnectionStrings__Default`。

#### 設定 SerpApi 金鑰（選用，驗收時可略過）

> **沒有 SerpApi 金鑰也能完整驗收。**不設定時，所有店家都改用固定的模擬回答：健檢流程、報告、修正清單、欄位驗證、429 與 404 都能正常操作，也不會產生任何費用。只有要對真實店家**重新**取得 AI 的實際回答時才需要金鑰；要看已經跑過的真實健檢結果，執行 `backend/scripts/load-real-shop.sh` 匯入快照即可（見「測試資料」）。

金鑰放在 user-secrets，不會進入 repo：

```bash
cd backend
dotnet user-secrets set "SerpApi:ApiKey" "<你的金鑰>" --project src/ShopSight.Api
```

正式環境改用環境變數 `SerpApi__ApiKey`。

### 2. 前端

```bash
cd frontend
npm install
NUXT_PUBLIC_API_MODE=http npm run dev -- --port 3123
```

打開 http://localhost:3123 ，右上角顯示「.NET API」。前端把 `/api/**` 轉到 `SHOPSIGHT_API_URL`（預設 `http://localhost:5180`）。

不加 `NUXT_PUBLIC_API_MODE=http` 則是 Mock API 模式（右上角顯示「Mock API」），完全不需要後端，資料存在瀏覽器 sessionStorage，關閉分頁即還原。

### 測試

```bash
cd backend
dotnet test

cd ../frontend
npm test
npm run typecheck
```

後端 99 個測試（單元 76、整合 23），前端型別檢查與 Vitest 皆通過。

## 測試資料

| 店家 | 類型 | 資料 | 健檢回答來源 |
|---|---|---|---|
| 巷口小館（**示範・假資料**） | 種子資料（migration） | 台菜餐廳，臺北市大安區；11:30–21:00，週一公休，電話訂位，限時 90 分鐘，人均 300～600 元 | 固定模擬回答，不呼叫 SerpApi、不花額度 |
| 巷子龍家常菜（真實店家） | **執行 `load-real-shop.sh` 匯入**（見下方） | 湘菜，臺北市大安區四維路 25 號；11:30–21:00，週二公休，電話訂位，不限時，人均 300～600 元 | 匯入的快照：2026-12-23 的真實 AI 回答。之後再健檢：有設定 SerpApi 金鑰為真實回答；沒有設定為模擬回答 |

- 巷口小館與模擬回答中的競品（青禾餐館、好日子廚房、午後小館）、文章（小胖吃台北、週末吃什麼）都是虛構的，網址使用 `example.com`。
- 巷子龍家常菜的店名、地址、電話、公休日來自公開資訊；營業時間（實際有午休）與價位是整理後的近似值，**未向店家確認**。
- 還原示範店（刪除健檢紀錄、店家資料回到預設值）：進入示範店後，按左下角「重設示範店」，再按一次確認（Mock API 模式也有）。只會重設示範店，真實店家的健檢紀錄不受影響。也可以用指令：

```bash
backend/scripts/reset-demo.sh
```

#### 看真實店家的健檢結果（不需要金鑰、不花額度）

`backend/scripts/real-shop-snapshot.sql` 是巷子龍家常菜 2026-12-23 用 SerpApi 跑出的真實健檢結果（Gemini、AI Overviews、AI Mode 的原文回答與引用來源；能見度 33%、講對率 80%）。先啟動後端（讓 migration 建好資料表），再執行：

```bash
backend/scripts/load-real-shop.sh
```

出現 `Real shop snapshot loaded.` 後重新整理前端，首頁選「巷子龍家常菜」即可看報告、逐題回答、來源分析與修正清單。可以重複執行，已存在的資料會略過。

- 快照不含 SerpApi 金鑰或任何帳密。
- 自己跑出新的真實結果後，可用 `backend/scripts/export-real-shop.sh` 重新匯出快照。
- 兩支 script 預設連 `docker compose` 的資料庫；改用其他 PostgreSQL 時設定 `PSQL`，例如 `PSQL="psql -h localhost -p 5433 -U shopsight -d shopsight" backend/scripts/load-real-shop.sh`。

#### 自己建立真實店家（要重新取得 AI 回答時）

已經匯入快照就不用再建立，否則會出現兩家同名店家。也可以在 Swagger 的 `POST /api/shops` 貼上同一段 JSON：

```bash
curl -X POST http://localhost:5180/api/shops \
  -H "Content-Type: application/json" \
  -d '{"name":"巷子龍家常菜","category":"湘菜","city":"臺北市","district":"大安區","address":"四維路 25 號","telephone":"02-2325-4566","openTime":"11:30","closeTime":"21:00","closedDays":[2],"reservation":"phone","timeLimitMinutes":null,"priceRange":"300_600"}'
```

Mock API 模式另有兩個虛構的示範帳號：A「巷口小館」（台菜餐廳，大安區）、B「木白食堂」（日式定食，中正區）。

## API

| API | 說明 | 錯誤回應 |
|---|---|---|
| `GET /api/shops` | 店家清單，`isDemo` 標示示範店 | — |
| `POST /api/shops` | 建立店家 | 422 |
| `GET /api/shops/{id}` | 查詢店家 | 404 |
| `PUT /api/shops/{id}` | 更新店家 | 404、422 |
| `POST /api/shops/{id}/health-checks` | 執行健檢 | 404、429、503 |
| `GET /api/shops/{id}/health-checks` | 歷次健檢，新的在前 | 404 |
| `GET /api/shops/{id}/health-checks/latest` | 最新一次健檢 | 404 |
| `POST /api/demo-shop/reset` | 重設示範店：刪除它的健檢紀錄，店家資料回到預設值；不影響其他店家 | 404（沒有示範店） |

錯誤一律回傳 ProblemDetails（`application/problem+json`），欄位驗證錯誤會帶 `field`，不包含 stack trace。

| 狀態碼 | 情境 | `detail` |
|---|---|---|
| 422 | 欄位格式錯誤 | 例：「請填寫店名」，`field: "name"` |
| 422 | 漏傳 `closedDays`／`timeLimitMinutes`，或型別錯誤、空的 body | 例：「請提供 timeLimitMinutes；不限時請傳 null」，`field: "timeLimitMinutes"`；沒有公休日請傳 `[]` |
| 429 | 同一家店 10 分鐘內重複健檢 | 「同一家店 10 分鐘內只能健檢一次，請稍後再試」 |
| 503 | 所有 AI 平台都取不到回答 | 「目前無法取得 AI 回答，請稍後再試」 |

## 驗收步驟

以下使用 .NET API 模式，「實際結果」為 2026-12-22～23 本機實測。

### 正常情境：填資料 → 健檢 → 看報告 → 修正清單（示範店，不花 SerpApi 額度）

| # | 操作 | 預期結果 | 實際結果 |
|---|---|---|---|
| 0 | 進入示範店按左下角「重設示範店」並再按一次確認（或執行 `backend/scripts/reset-demo.sh`） | 示範店沒有健檢紀錄，回到第一次使用引導 | ✅ |
| 1 | 首頁選「巷口小館（示範・假資料）」 | 進入第一次使用引導 | ✅ |
| 2 | 「店家資料」確認資料後按「儲存並開始健檢」（`PUT /api/shops/{id}` → `POST .../health-checks`） | 200；能見度 25%、講對率 55%；有高嚴重度錯誤「週一有開」（其實週一公休） | ✅ 25% / 55%，`closedDays` 錯誤嚴重度 `high` |
| 3 | 看「逐題看回答」與「來源分析」 | 每題 4 個 AI 的回答；錯誤回答引用「小胖吃台北」等來源 | ✅ |
| 4 | 「修正清單」 | 依嚴重度排序，高嚴重度（公休日、歇業）在前；每項列出要改的文章；可打勾標記完成 | ✅ |
| 5 | `GET /api/shops/{id}/health-checks/latest` | 與第 2 步是同一筆 | ✅ |

### 正常情境：看真實店家的快照（不需要金鑰）

| # | 操作 | 預期結果 | 實際結果 |
|---|---|---|---|
| 1 | 啟動後端後執行 `backend/scripts/load-real-shop.sh` | `Real shop snapshot loaded.` | ✅ |
| 2 | 首頁選「巷子龍家常菜」 | 直接看到 2026-12-23 的報告：能見度 33%、講對率 80%；3 個 AI 的真實回答與引用來源 | ✅ |

### 正常情境：真實店家重新健檢（需要 SerpApi 金鑰，會花額度）

| # | 操作 | 預期結果 | 實際結果 |
|---|---|---|---|
| 1 | 設定 SerpApi 金鑰後啟動後端，用上方「自己建立真實店家」的指令建立巷子龍家常菜（沒有匯入快照時） | 200，回傳店家 id，`isDemo: false` | ✅ |
| 2 | 首頁選「巷子龍家常菜」，按「開始健檢」 | 約 2～4 分鐘、約 22 次 SerpApi 查詢（21 題次＋1 次 Google 地圖）；3 個 AI（Gemini、AI Overviews、AI Mode）共 21 則真實回答，ChatGPT 顯示「沒有資料」 | ✅ 3 分 28 秒，200；伺服器日誌中 `api_key` 出現 0 次 |
| 3 | 看報告 | 推薦矩陣、能見度排名出現 Google 地圖上的同區湘菜競品 | ✅ 能見度 33%、講對率 80%；湘八老 50%，高於巷子龍 33% |

AI 每次回答可能不同，數字會和上表不一樣；本次實測的完整紀錄見 `docs/03_實測紀錄.md`。

### 異常情境

| # | 類型 | 操作 | 預期結果 | 實際結果 |
|---|---|---|---|---|
| 1 | 格式錯誤（前端） | 「店家資料」清空店名、用餐時間選「限時」並填 `10`，按「只儲存」 | 店名下顯示「請填寫店名」，其他已填欄位保留；前端先擋下，不送出請求 | ✅ |
| 2 | 格式錯誤（跳過前端） | 在 Swagger 對示範店 `PUT /api/shops/{id}`，`name` 傳空字串 | 422，帶 `field`；**資料庫不變** | ✅ `{"status":422,"detail":"請填寫店名","field":"name"}`；再查詢店名仍為「巷口小館」 |
| 3 | 漏傳欄位 | `POST /api/shops` 只傳 `name`、`category` | 422，指出缺少的欄位，不建立店家 | ✅ `"detail":"請提供 closedDays；沒有公休日請傳 []","field":"closedDays"` |
| 4 | 錯誤回復 | 補上店名、限時改為 `90` 後再儲存 | 出現「已儲存」與「重新健檢」按鈕 | ✅ |
| 5 | 重複操作 | 健檢後 10 分鐘內，在「修正清單」按「改好了，重新健檢」 | 429「同一家店 10 分鐘內只能健檢一次，請稍後再試」，不呼叫 SerpApi | ✅ 示範店實測回 429；整合測試 `RunHealthCheck_TwiceWithinCooldown_Returns429` |
| 6 | 資源不存在 | 查詢或健檢不存在的店家 id | 404 | ✅ |
| 7 | 外部服務失敗 | SerpApi 全部失敗（金鑰錯誤、逾時） | 503，**不改用假資料**，也不存空的健檢；部分平台失敗時只用成功的平台計算 | ✅ 單元測試 `AskAsync_WhenEveryPlatformFails_Throws`、`AskAsync_SkipsPlatformsThatFail` |

## 哪些是真的、哪些是模擬的

| 項目 | 狀態 |
|---|---|
| 店家資料的建立、查詢、更新與驗證（後端 Domain） | 可用 |
| 依店家資料產生 7 題、核對 6 項資訊、計算指標 | 可用 |
| 真實店家的 AI 回答、引用來源 | 可用：SerpApi 的 Gemini、AI Overviews、AI Mode |
| 競品 | 可用：Google 地圖同區同類型店家，比對回答中有沒有提到 |
| 健檢紀錄、歷史、趨勢 | 可用：PostgreSQL |
| 示範店的 AI 回答 | **模擬**：固定回答，每次結果相同；「修正 → 重新健檢 → 分數上升」的循環只在 Mock 模式模擬 |
| ChatGPT | **未實測**：SerpApi 免費方案不支援 |
| 修正清單的打勾狀態 | **只存在瀏覽器**（sessionStorage） |
| 帳號與權限 | **未實作**，見「資安」第 5 項 |

## 已知限制

- **規則抽取會誤判**：營業時間、價位、訂位方式用正規表示式從回答抽出。已知誤判：
  - 午休時段無法表達，「營業到 14:00」會被判成關門時間錯誤。
  - 否定詞清單不完整，例如「不走 Google 地圖線上訂位」會被判成「有線上訂位」。
  - 回答同時提到多種價位時（例如宴席價），可能抓到不對的那個。
- **來源分組是推論**：「寫錯你的來源」是指 AI 在講錯的回答裡引用了這頁，沒有讀取網頁內容確認。
- **競品只限同類型**：「臨時找還有開的店」這類題目，AI 推薦的店常常不在同類型名單中。
- **同一題每次回答可能不同**：AI 回答不穩定，單次健檢不代表長期狀況。

## 資安

| # | 風險 | 防護 | 驗證方式 | 結果 |
|---|---|---|---|---|
| 1 | **金鑰外洩** | SerpApi 金鑰放 user-secrets（正式環境用環境變數），不寫進程式碼與 repo；SerpApi 的 HttpClient 移除請求日誌（`RemoveAllLoggers`），避免含 `api_key` 的網址寫進日誌；`.env` 列入 `.gitignore` | 真實健檢後搜尋伺服器日誌；搜尋 repo | 日誌中 `api_key` 出現 0 次；repo 中沒有金鑰 |
| 2 | **付費 API 被濫用** | 同一家店 10 分鐘內只能健檢一次，回 429，不呼叫 SerpApi | 整合測試連續健檢兩次 | ✅ 第二次回 429 |
| 3 | **輸入驗證、SQL Injection** | Domain 驗證每個欄位（長度、格式、範圍、列舉值），失敗回 422 且不寫入；資料庫只用 EF Core 參數化查詢，沒有字串拼接 SQL | 整合測試送出錯誤資料；手動 `PUT` 空白店名 | ✅ 422，資料庫不變 |
| 4 | **XSS**：AI 回答、引用網址都是外部內容 | 一律文字插值顯示，不使用 `v-html`；後端只保留 `http(s)` 開頭的引用網址；外部連結加 `rel="noopener noreferrer"` | `grep -rn "v-html" frontend/app`；單元測試餵入 `javascript:alert(1)` | ✅ 沒有 `v-html`；`javascript:` 連結被過濾；3 個外部連結都有 `noopener` |
| 5 | **越權存取** | **MVP 未實作帳號，此項目前不適用**：任何人都能修改任何店家。下一步：加入登入，每支 API 從 session 取得使用者、查詢帶擁有者條件，不是自己的資料回 404（前端隱藏按鈕不能取代後端授權） | — | 已知限制 |
| 6 | **錯誤回應洩漏內部資訊** | 統一 ProblemDetails，只回欄位與中文訊息；非 Development 環境不開放 OpenAPI | 整合測試 `ApiBasicsTests` | ✅ 回應不含 stack trace；`/openapi/v1.json` 回 404 |
| 7 | **點擊劫持等** | 前端回應加上 `X-Frame-Options: DENY`、`X-Content-Type-Options: nosniff`、`Referrer-Policy` | `curl -I http://localhost:3123/` | ✅ 三個標頭都有 |

## 架構

```
backend/                          .NET 10
  src/ShopSight.Api               Controller、ProblemDetails、Swagger
  src/ShopSight.Application       use case（ShopService、HealthCheckService）、對外介面
  src/ShopSight.Domain            店家、健檢、核對規則、競品比對（DDD，無外部相依）
  src/ShopSight.Infrastructure    EF Core、PostgreSQL、SerpApi、示範店模擬回答
  tests/ShopSight.UnitTests       NUnit 單元測試（SerpApi 以 stub 取代）
  tests/ShopSight.IntegrationTests  NUnit 整合測試（Testcontainers 啟動 PostgreSQL）
  scripts/reset-demo.sh           還原示範店
  scripts/load-real-shop.sh       匯入真實店家的健檢快照（real-shop-snapshot.sql）
  scripts/export-real-shop.sh     重新匯出真實店家的健檢快照
frontend/                         Nuxt 4（Vue 3）＋ Pinia，ssr: false
  app/api/                        mock/（Mock API）與 http.ts（呼叫 .NET）二擇一
  app/pages/                      健檢報告、來源分析、修正清單、店家資料
  app/components/                 報告、推薦矩陣、排名、趨勢圖、表單
  app/utils/health.ts             報告的指標計算（兩種模式共用）
  shared/                         型別與前端驗證規則
docs/
  02_調查資料.md                   公開資料與來源
  03_實測紀錄.md                   AI 推薦餐廳的實測結果
  04_競品分析.md                   hogiah、BrightLocal 等競品比較
  05_AI使用與資安紀錄.md            AI 協作紀錄與資安驗證
  adr/                            決策紀錄
  簡報/                           產品提案、AI 使用與資安紀錄的 PDF 與原始 HTML
  成果展示/                       成果展示 PDF、操作影片（ShopSight_Demo.webm）與截圖
  架構圖.png                      端到端架構圖（原始檔：架構圖.html）
```

### 資料模型

| 資料表 | 欄位 | 說明 |
|---|---|---|
| `shops` | Id、Name、Category、City、District、Address、Telephone、OpenTime、CloseTime、ClosedDays（int[]）、Reservation、TimeLimitMinutes、PriceRange、IsDemo | 店家資料，即核對時的「正確答案」；`IsDemo` 只有種子資料的示範店為 true，透過 API 建立的店一律為 false |
| `health_checks` | Id、ShopId（FK，刪除店家時一併刪除）、CreatedAt、VisibilityRate、AccuracyRate、Results（jsonb） | 一次健檢；`(ShopId, CreatedAt)` 建索引，查最新一次與冷卻時間 |

`Results` 是每題 × 每個平台的結果：問題、回答原文、有沒有提到店家、提到的競品、引用來源、錯誤清單（欄位、AI 說的、正確答案、嚴重度）。健檢結果建立後不會修改，用 jsonb 整包存放，不拆成多張表。

### 回答來源的切換

Application 只依賴 `IAnswerProvider`，不知道示範店的存在；由 Infrastructure 決定實作：

- 沒有設定金鑰：`FakeAnswerProvider`
- 有設定金鑰：`DemoAwareAnswerProvider`，依 `Shop.IsDemo` 把示範店交給 `FakeAnswerProvider`，其他店家交給 `SerpApiAnswerProvider`

10 分鐘限制對所有店家都一樣。

## 下一步

- 帳號與權限（越權存取防護）
- 改用 LLM 從回答抽取店家資訊，降低規則誤判；支援午休時段
- 修正清單的打勾狀態存到後端
- 定期自動監測（每次健檢約 NT$15，先驗證店家願意付費）
