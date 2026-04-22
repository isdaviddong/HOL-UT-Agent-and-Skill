# GitHub Copilot Agent Skill Demo - C# / .NET 9 / MSTest

這是一個專門拿來上課展示的 GitHub Copilot Agent + Skill 範例專案。

重點不是只有「叫 Copilot 幫你寫測試」，而是展示更完整的 Agent Skill 特性：

1. 依照固定規則分析程式碼
2. 自動建立或補齊 MSTest 測試
3. 呼叫 script 執行 `dotnet test`
4. 讀取測試結果並回報
5. 若失敗，繼續分析並修正測試或被測程式

> 本範例採用 **.NET 9**。

---

## 專案結構

```text
copilot-test-agent-demo/
├─ .github/
│  ├─ agents/
│  │  └─ test-runner.agent.md
│  ├─ copilot-instructions.md
│  └─ skills/
│     └─ csharp-test-generator/
│        ├─ SKILL.md
│        ├─ examples.md
│        └─ scripts/
│           ├─ run-tests.ps1
│           ├─ run-tests.sh
│           ├─ collect-test-files.ps1
│           └─ collect-test-files.sh
├─ src/
│  └─ DemoApp/
│     ├─ DemoApp.csproj
│     ├─ Calculator.cs
│     └─ DiscountCalculator.cs
├─ tests/
│  └─ DemoApp.Tests/
│     ├─ DemoApp.Tests.csproj
│     ├─ CalculatorTests.cs
│     └─ DiscountCalculatorTests.cs
├─ docs/
│  └─ demo-script.md
├─ .gitignore
├─ DemoApp.sln
└─ global.json
```

---

## 這個 Demo 可以怎麼上課展示

### 展示路線 A：直接用 Agent

你可以在支援 GitHub Copilot custom agents 的環境中，選擇 `test-runner` agent，然後下這類 prompt：

```text
請幫我檢查 src/DemoApp/DiscountCalculator.cs，補齊 MSTest 單元測試，然後執行測試。
```

或：

```text
請針對整個 src/DemoApp 產生測試，若測試失敗請分析原因並修正。
```

---

### 展示路線 B：直接用 Skill

如果你是在 Copilot CLI 或支援 Skill 的環境中，也可以直接叫用 skill。

示例：

```text
請使用 csharp-test-generator skill，替 src/DemoApp 建立 MSTest，並執行測試。
```

如果是 CLI 介面，實際觸發方式依你的 Copilot 環境為準。

---

## Demo 設計亮點

### 1. 刻意保留一個 bug

`DiscountCalculator.cs` 內故意放了一個商務邏輯錯誤：

- VIP 會員應享有 20% 折扣
- 但目前實作成 10%

這樣你在上課時可以展示：

- Copilot 先根據需求產生測試
- 測試執行後失敗
- Agent 讀錯誤訊息
- 再回頭修正程式碼

這會比單純「幫我產生測試」更有感。

### 2. Script 也一起展示

Skill 內有 PowerShell 與 Bash script：

- `collect-test-files.*`：列出 C# 檔案與現有測試檔
- `run-tests.*`：執行 `dotnet test` 並輸出標準結果

這樣可以讓學生明白：

> Agent Skill 不只是提示詞，它也可以結合實際 script 與工作流程。

---

## 建議展示步驟

1. 先開 `DiscountCalculator.cs`，請同學肉眼判斷規則
2. 問 Copilot：請產生 MSTest
3. 讓 Agent / Skill 執行 script 跑測試
4. 展示失敗結果
5. 再請 Agent 修正 bug
6. 重新測試通過

---

## 本機執行需求

- .NET SDK 9
- GitHub Copilot（支援 custom agent / skill 的環境）
- Windows PowerShell 5+/PowerShell 7+ 或 bash

---

## 手動執行測試

### Windows PowerShell

```powershell
pwsh ./.github/skills/csharp-test-generator/scripts/run-tests.ps1 -Solution ./DemoApp.sln
```

### Bash

```bash
bash ./.github/skills/csharp-test-generator/scripts/run-tests.sh ./DemoApp.sln
```

---

## 注意事項

1. 這份範例是為了教學而設計，因此刻意保持簡潔。
2. 是否能自動呼叫 script，仍取決於你使用的 Copilot host、權限設定與工具支援狀況。GitHub 官方文件說明 custom agents 可設定工具，skills 可包含並引用腳本；skills 也可在 Copilot CLI 與 VS Code agent mode 中使用。citeturn802811search9turn802811search8turn802811search2
3. 此環境中沒有安裝 .NET SDK，所以我已替你做好完整範例檔案與 zip，但**無法在這裡實際執行 `dotnet test` 幫你驗證**。


## Demo 目標

展示 GitHub Copilot 不只是幫你補程式碼，還可以透過 Agent / Skill：

- 理解需求
- 產生測試
- 呼叫 script
- 執行測試
- 根據結果回頭修正

---

## Step 1：先看原始碼

請先打開：

- `src/DemoApp/Calculator.cs`
- `src/DemoApp/DiscountCalculator.cs`

觀察：

- 哪些商業規則值得被測試？
- 哪些地方最可能出 bug？

---

## Step 2：叫 Copilot 幫忙產測試

建議 prompt：

```text
請使用 test-runner agent，分析 src/DemoApp/DiscountCalculator.cs 的規則，建立 MSTest 單元測試，然後執行測試。
```

或：

```text
請使用 csharp-test-generator skill，替 src/DemoApp 建立或補齊 MSTest，然後執行 dotnet test。
```

---

## Step 3：展示失敗

預期失敗點：

- VIP 應享 20% 折扣
- 現在的程式寫成 10%

所以測試應該會抓到錯誤。

---

## Step 4：要求 Agent 修正

```text
請根據失敗測試修正產品程式，再重新執行測試，最後摘要你做了哪些修改。
```

---

## Step 5：重點

> 真正有價值的，不是 AI 幫你補一段 code。  
> 而是它開始能夠參與一整段工程流程。  
> 這才是 Agent Skill 最值得注意的地方。
