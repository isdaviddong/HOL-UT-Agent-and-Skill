---
name: csharp-test-generator
description: 為 C# / .NET 9 專案分析原始碼、建立 MSTest 單元測試、執行 dotnet test，並協助診斷與修正失敗案例。
---

# 目的

當任務與以下內容有關時，請使用此 skill：

- 為 C# 類別建立單元測試
- 補齊遺漏的 MSTest 測試
- 執行 `dotnet test`
- 根據失敗結果診斷是程式錯誤還是測試錯誤
- 重跑測試並整理結果

# 適用條件

這個 skill 特別適合：

- `.NET 9` 專案
- 使用 `MSTest` 的測試風格
- 教學展示或小型專案

# 操作步驟

## 1. 先理解專案與檔案

先收集目前的原始碼與測試檔案。

### Windows / PowerShell

```powershell
pwsh ./.github/skills/csharp-test-generator/scripts/collect-test-files.ps1
```

### Bash

```bash
bash ./.github/skills/csharp-test-generator/scripts/collect-test-files.sh
```

閱讀目標類別後，先整理：

- 這個類別的主要責任
- 有哪些輸入與輸出
- 哪些規則值得測試
- 哪些邊界條件容易出錯

## 2. 產生 MSTest 測試

建立或更新測試時，請遵循以下規則：

- 使用 `Microsoft.VisualStudio.TestTools.UnitTesting`
- 測試類別名稱以 `Tests` 結尾
- 測試方法名稱應描述情境與預期結果
- 至少覆蓋：
  - 正常案例
  - 邊界案例
  - 特殊商業規則

## 3. 執行測試

### Windows / PowerShell

```powershell
pwsh ./.github/skills/csharp-test-generator/scripts/run-tests.ps1 -Solution ./DemoApp.sln
```

### Bash

```bash
bash ./.github/skills/csharp-test-generator/scripts/run-tests.sh ./DemoApp.sln
```

## 4. 診斷失敗

若測試失敗：

1. 先看失敗訊息
2. 對照原始碼邏輯
3. 判斷問題來源：
   - 需求理解錯誤
   - 測試預期錯誤
   - 真正的產品程式 bug
4. 只在有充分理由時修改產品程式

## 5. 輸出結果

最後請提供：

- 你新增或修改了哪些測試
- 哪些測試曾失敗
- 問題根因是什麼
- 最終是否通過

# 額外資源

- `examples.md`：提供互動 prompt 例子
- `scripts/`：提供收集檔案與執行測試的腳本
