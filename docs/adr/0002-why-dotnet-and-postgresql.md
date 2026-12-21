# ADR-0002：為什麼後端用 .NET 與 PostgreSQL，而不是 Python 或 Java？

- 狀態：Proposed
- 更新日期：2026-12-21
- 決策日期：2026-12-17
- 決策來源：我決定。【待你確認】
- 類型：技術決策
- 相關文件：[README：架構](../../README.md#架構)

## 答案

後端用 ASP.NET Core 與 PostgreSQL，因為 .NET 是我最熟悉的；資料庫用 PostgreSQL，才能展示資料模型、關聯與 SQL Injection 防護。

## 背景

- 候選語言：Java / Spring Boot、C# / .NET、Python。後端要能清楚定義 API 的輸入、輸出與錯誤回應，並展示資料模型、驗證與測試。
- 開發時間有限，而且要能在本機重現。
- 我的經驗：用 ASP.NET Core、EF Core、PostgreSQL 與 Testcontainers 做過專案。【待你確認】

## 考慮過的選項

- **Python（例如 FastAPI）**：程式較短，但不是我最熟的。
- **Java / Spring Boot**：符合規定，但同樣不是我最熟的。
- **C# / .NET**：符合規定，也是我最熟的。
- 資料庫：**記憶體**無法展示資料模型與 SQL Injection 防護；**SQLite** 免安裝，但和實際部署常用的資料庫差異較大；**PostgreSQL** 用 Docker 一行啟動，可以用 Testcontainers 做整合測試。

## 決策

- 後端：ASP.NET Core Web API，分為 Domain、Application、Infrastructure、Api 四層；比對規則放在 Domain。
- 資料：PostgreSQL 與 EF Core，用 migration 建表，啟動時載入示範資料。
- 前端：Nuxt 介面只負責顯示與即時的表單提示；開發期間先用 Mock API，後端完成後切換成呼叫 .NET API，頁面不需修改。

## 影響

- 業務規則只有一份，放在後端；前端的表單檢查只是提示，不是最終判定。
- 在本機執行要先啟動 Docker。

## 何時重新檢討

- 正式上線前，評估是否需要託管的資料庫服務與正式的帳號系統。

## 變更紀錄

- 2026-12-17：建立。
