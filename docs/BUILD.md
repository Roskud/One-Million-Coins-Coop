# Сборка для Windows x64

В репозитории лежат исходники доработок, установщика и преобразований Mono.Cecil. Для сборки нужны One Million Coins, .NET Framework 4.8 с csc.exe, PowerShell и отдельная чистая папка с базовой версией OMCCoop. Библиотеки игры не входят в репозиторий.

Распакуйте базовый комплект 0.4.2 с BepInEx 5.4.23.3 или укажите сохранённую сборку 0.4.3. В папке должны быть `winhttp.dll`, `.doorstop_version`, `doorstop_config.ini`, `BepInEx/core` и `BepInEx/plugins/OMCCoop.dll`. Используйте чистый комплект. Для релиза использована промежуточная версия 0.4.3.

Из корня проекта в PowerShell

~~~powershell
.\tests\run.ps1
.\build.ps1 -GameDir 'D:\SteamLibrary\steamapps\common\One Million Coins' -BaseDir 'D:\OMC-Base'
~~~

Результат — `out/Brigada-0.4.9.exe`. Тесты подменяют Steam и игру локальными объектами. Они проверяют формат ID, передачу навыков, смену уровня и отложенные начисления.

| Путь | Назначение |
|---|---|
| src/Miner.cs | Геометрия, анимация, инструменты и панель F9 |
| src/Progress.cs | Проверка уровня и начисления |
| src/LobbyCode.cs | Формат номера лобби Steam |
| src/Setup.cs | Установщик, резервные копии DLL и откат при ошибках |
| build/ | Последовательные правки базовой DLL |
| notices/ | Лицензии компонентов загрузчика |

[Загрузчик](https://github.com/BepInEx/BepInEx/tree/v5.4.23.3) · [UnityDoorstop](https://github.com/NeighTools/UnityDoorstop) · [HarmonyX](https://github.com/BepInEx/HarmonyX) · [Mono.Cecil](https://github.com/jbevain/cecil) · [MonoMod](https://github.com/MonoMod/MonoMod)
