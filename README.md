# 絲絡清潔局 / Strand Bureau

綾港的市政蛛絲清理原型。玩家是清潔員秋絡，不是留下蛛絲的那個英雄。夜織打完架，絲會掛在樓與樓之間；你要在時限內清到配額，再走到最後一棟屋頂的勤務升降梯。

完整設計、三十六關規劃與 Steam 備註在 [docs/GameDesign.md](docs/GameDesign.md)。

This repository is an original game. It does not use Spider-Man or any Marvel / Sony names, costumes, or symbols.

## 環境

- Unity **6000.3.29f1**（Unity 6.3 LTS）
- Universal Render Pipeline 17.3（2D Renderer）
- 平台目標：Windows 64-bit，之後再上 Steam

用 Unity Hub 安裝 **6000.3.29f1**。較舊的 Unity 6.0 開這個專案會對不上套件版本。

## 打開與遊玩

1. 用 Unity Hub 開啟這個資料夾（有 `Assets` 和 `ProjectSettings` 的那一層）。
2. 第一次開啟會匯入套件，並由 `Silkspan / Ensure URP Pipeline` 自動建立 URP 資產（選單裡也可以手動再跑一次）。請等編譯結束。
3. 開啟 `Assets/_Project/Scenes/Title.unity`，按 Play。
4. **Start shift** 進入班表，選一關 **Clock in**。

班表有三關：

| 關卡 | 強度 | 你會看到的 |
| --- | --- | --- |
| Tidebridge Dawn | 0.15，安靜的事後 | 少量細絲 |
| Marketspine Noon | 0.50，剛打完 | 中等數量，有黏絲與被困物 |
| Clampworks Brawl | 0.95，激戰現場 | 又多又粗，有擋路的橫絲 |

三關都由同一個生成器從 `battleIntensity` 長出來，不是三張手擺的場景。

### 操作

- A / D 或方向鍵：移動
- 空白鍵：跳
- 按住 Shift：懸停（空中、有油料）
- 滑鼠瞄準，按住左鍵：溶劑
- 右鍵：跨距掛鉤，再按一次或按 E 放開
- 掛鉤中按空白鍵：脫鉤並往上帶一下
- Esc：暫停

清理百分比到達該關配額後，走到畫面上寫著 **LIFT** 的最後一棟屋頂。

直接打開 `Game` 場景按 Play 會進入目錄裡的第一關。

## 專案結構

```
Assets/_Project/
  Data/Levels/          三個 DistrictLevel
  Resources/            LevelCatalog、標題字、給線用的材質
  Scenes/               Title、LevelSelect、Game
  Scripts/Runtime/      玩法（組件 Silkspan.Game）
  Scripts/Editor/       第一次開啟時建立 URP
  Settings/             開啟專案後才寫入的 URP 資產
  Tests/EditMode/       生成器與星等測試
docs/GameDesign.md      繁體中文設計文件
```

## 加一關

1. `Create > Silkspan > District Level`
2. 填 id、強度、種子、時限、配額、建築列表
3. 把資產放進 `Assets/_Project/Resources/LevelCatalog.asset`
4. 不用改場景

id 請用英文，不要含 `=` 或 `;`（本機成績用這兩個字元分隔）。

## 測試

Unity 裝好之後：

`Window > General > Test Runner > EditMode > Run All`

測試會檢查：同一排建築在高強度下絲的條數與質量明顯更高、安靜關沒有擋路絲、激戰關有擋路絲與被困物、星等規則、以及三個資產的強度是遞增的。

## Windows 玩家建置

`.github/workflows/windows-player.yml` 用 [game-ci](https://game.ci/) 建 Windows 64-bit，並可跑編輯模式測試。它不會在每次 push 時啟動，要到 Actions 頁手動跑 **Windows Player**。

在倉庫 Secrets 放入（不要把授權檔提交進 git）：

- `UNITY_LICENSE`（或付費授權用的序號流程，見 [game-ci 啟用說明](https://game.ci/docs/github/activation)）
- `UNITY_EMAIL`
- `UNITY_PASSWORD`

工作流程裡的版本是 `6000.3.29f1`。若 game-ci 的映像還沒有這個修補版，把 `unityVersion` 改成 [已發布的 6000.3 映像](https://game.ci/docs/docker/versions) 裡最接近的一個。

Steamworks.NET、成就與雲端存檔還沒接。見設計文件的 Steam 章節。

## 這份環境沒有驗證到的事

撰寫這個原型的環境裡沒有安裝 Unity 編輯器，也沒有 Unity 授權，因此：

- 沒有在編輯器裡實際編譯
- 沒有跑 EditMode 測試
- 沒有按 Play 走完三關
- 沒有產出 Windows 玩家

已在本機用與生成器相同的規則估算三關密度（安靜約數條、正午約五十條、夜戰一百條以上）。真正的條數以 Unity 裡的測試為準。
