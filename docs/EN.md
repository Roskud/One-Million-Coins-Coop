# Brigada · by Roskud

[Download the Windows installer](https://github.com/Roskud/One-Million-Coins-Coop/releases/latest) · [Русская версия](../README.md)

An unofficial Steam co-op mod for **One Million Coins**, for two to four players. The menu is in Russian. The button names below match the game.

> **Back up your save first.** Close the game and copy `%USERPROFILE%\AppData\LocalLow\OyenUmiGames\One Million Coins` somewhere safe. Joining a lobby can change local progress and merge skills. Co-op disables speedrun rankings for that save. Removing the mod does not undo those changes.

1. Everyone needs the Steam game on Windows x64. Close the game, download the same EXE from Releases and run it. Select the folder containing `One Million Coins.exe`. BepInEx is bundled.
2. Start the game through Steam, load the same level and press **F9**.
3. **Host** — choose **Создать и пригласить через Steam** and select friends in Steam.
4. **Guests** — accept the invite via **Shift + Tab**. If the overlay is off, the host can copy the lobby ID with **Скопировать ID**. Guests choose **Вставить** (Paste), then **Войти** (Join).
5. Wait for sync. Under **Список друзей и настройки** (Friends and settings), enable **Общие навыки** (Shared skills) and **Общие деньги** (Shared money) on each PC.

Everyone can unlock skills directly. Avoid spending the last shared point simultaneously. If counts differ, stop collecting and choose **Синхронизация** on the same level. In 0.5.0, synced teammates share newly earned achievements (except the timed leaderboard achievement), can deposit coins simultaneously, see real Pocket Bank models instead of blue cubes, see deposit animations when teammates turn in coins, and get redesigned left-side notification cards for team upgrades and events. Steam notification times vary. Restoring a save does not undo Steam unlocks. Statistics remain personal. Thrown coins and some temporary bonuses can differ.

To preview the miner before joining a lobby, choose **Примерка шахтёра**. Use **Далее** to switch tools and **Поворот** to rotate.

To disable co-op, close the game and move `OMCCoop.dll` and `VaultCrew44.dll` out of `BepInEx/plugins`. Keep your save backup.

[Report a bug](https://github.com/Roskud/One-Million-Coins-Coop/issues/new) with the mod version, level, player count, role and steps. Remove personal data and IDs from logs. A four-PC session on this version has not yet been verified.
