# TODAI04 BOT v0.1-dev — source preview
基於 chatgpt-semiauto d1c4f65eace0cee4b9d19abee605d67680936b14，另開專用分支；不修改 master 或 TG 代行。此版本是原型，尚未編譯／實戰驗證，不能視為正式可玩版。

## 牌組
東大原始固定 40 張：19 怪獸／14 魔法／7 陷阱，36 種卡名。
來源：https://utduel.blog.fc2.com/blog-entry-10.html
規則：https://utduel.blog.fc2.com/blog-entry-11.html
36 種密碼與 https://github.com/ProjectIgnis/CardScripts/tree/master/official 的腳本頭部名稱逐項比對。
舊版 Don Zaloog 26922024 應為 76922029。未取得 V2 實體檔，因此新建 AI_TODAI04.ydk。

## 建置／使用
1. 另存現有 ADS 完整資料夾，不要覆蓋原本的 WindBot。
2. 下載本分支源碼，使用 Visual Studio Build Tools（含 .NET Framework 4.8 targeting pack），於根目錄執行 msbuild WindBot.sln /t:Build /p:Configuration=Release。
3. 使用 bin/Release 內 WindBot.exe、Decks、Dialogs 和 SQLite 依賴；依現有 bot.exe / bot.conf 佈局放入測試 ADS 副本。合併 BotWrapper/bot.conf 的 TODAI04 項目，不替換原始設定。
4. 將 Decks/AI_TODAI04.ydk 複製至 ADS deck 目錄，雙方均使用該固定牌組。選 TODAI04，Confirm=false。使用允許 40 張牌的卡表／無卡表測試。若找不到 BOT，檢查客戶端支援規則旗標與協定版本。
5. 目前設定旗標只表示可嘗試於該客戶端的規則選單顯示，不代表東大04規則還原。

## 未完成／測試重點
- 尚未編譯，尚未連線、完整對戰、或驗證現有 ADS 版本。
- 歷史卡片腳本及舊規則需另確認：起動優先權、先攻抽牌、傷害步驟、殺人蛇、破壞輪、開闢、抹殺特殊公開資訊（卡名與數量，非位置），以及召喚無效時點。
- 苦澀五選與對方選牌、開闢光暗選擇、同族種族宣言、首領選項、復活及祭品需用真實協定重測。
- 未建立對方公開資訊歷史／推估模型、完整斬殺搜尋、未知後場機率、完整隱私審計；不讀對手手牌／牌組內容，公開選擇效果的合法候選除外。WindBot 共用框架的資料處理仍需稽核。
- 初始策略保守；尚有明顯局面評估缺口，例如重置翻牌、羊 token、守備選擇、戰鬥重播與罠連鎖次序。不得宣稱已完成全部36種專用邏輯或不會卡死。
- 實戰記錄：0 局。請以重播、當時雙方公開場面、BOT 手牌（測試後回顧）、不合理操作與預期選擇回報。
