# RELEASE_PROCESS.md

## Навигатор по релизному процессу (Quick Index)

> 💡 **Экономия токенов для агентов:** Не читайте весь 31 КБ документ целиком! Используйте прямые якорные ссылки на нужные секции:

| Область | Раздел документа | Ключевые файлы | Что описывает |
|---|---|---|---|
| **Версия программы** | [Где хранится версия](#версия) | `MosquitoNetCalculator.csproj` | Единый источник правды, формат X.Y.Z |
| **Файлы релиза** | [Какие файлы менять](#файлы-релиза) | `.csproj`, `CHANGELOG.md`, `releases.json` | Чеклист обязательных изменений |
| **Сборка и упаковка** | [Как собрать проект](#сборка-и-упаковка) | `build.bat`, InnoSetup (`installer.iss`) | Сборка .exe, архивация ZIP, инсталлер |
| **Пайплайн релиза** | [Канонический Pipeline](#пайплайн-релиза) | 4 этапа | Подготовка → Сборка → GitHub Release → releases.json |
| **CI/CD Actions** | [CI/CD Pipeline](#cicd) | `.github/workflows/release.yml` | Автоматическая сборка и публикация |
| **Troubleshooting & CDN** | [Задержка CDN и решение проблем](#cdn-troubleshooting) | `UpdateManifestClient.cs` | Почему пользователь не видит релиз 5–15 мин |

---

<a id="версия"></a>
## Где хранится версия программы

**Единственный источник правды:** `MosquitoNetCalculator/MosquitoNetCalculator.csproj`

```xml
<Version>3.35.0</Version>
```

Всё остальное (AssemblyVersion, FileVersion, InformationalVersion) генерируется .NET SDK автоматически из этого поля.

---

<a id="файлы-релиза"></a>
## Какие файлы нужно менять при выпуске версии

### Обязательно:

1. **`MosquitoNetCalculator/MosquitoNetCalculator.csproj`** — поле `<Version>`.
2. **`releases.json`** — добавить новый релиз в начало массива `releases` и обновить поле `latest`.
3. **`MosquitoNetCalculator/Resources/update-log.json`** — добавить запись о новой версии.
4. **`CHANGELOG.md`** (в корне проекта) — добавить изменения в секцию `Unreleased` или создать новую версию.

### Правило синхронных текстов и композитного типа (v3.53.1):

- Тексты записи (title/type/changes) в `releases.json` и `update-log.json` правятся **СИНХРОННО** — одни и те же слова: первое окно видят пользователи в диалоге обновления ДО установки, второе — в «Что нового» ПОСЛЕ.
- Поле `type` может быть композитом: **«Новинка + Исправление»** — для смешанных релизов (и новое, и починенное). По решению владельца смешанный релиз не должен носить бейдж одного типа. `UpdateItem.Types` парсит композит, `HasType` — точка фильтров; в списках рисуется по бейджу на каждый тип. Одиночные типы («Новинка», «Улучшение», «Исправление») работают как раньше. В записи композитного релиза пункт про новинки идёт ПЕРВЫМ (главное этого обновления), исправления — последним.
- Порядок в `releases.json` при подготовке тега: в **main** коммит идёт БЕЗ записи новой версии (latest остаётся старым — апдейтер читает манифест из main, ZIP ещё не существует), а запись с текстами кладётся в **тег** — CI найдёт её там и заполнит url/sha/size.

### Рекомендуется:

5. **`CURRENT_STATE.md`** — обновить текущую версию и статус.
6. Проверить, что юнит-тесты проходят.

---

## Как выбирать номер версии

Формат: `MAJOR.MINOR.PATCH` (например, `3.35.0`).

| Тип изменения | Пример | Новая версия |
|---------------|--------|--------------|
| Исправление бага, стабильность | Фикс отображения версии | `3.35.0` → `3.35.1` |
| Новая функция, заметное улучшение UI | Новый контрол, новый товар | `3.35.0` → `3.36.0` |
| Изменение расчётов, крупный рефакторинг | Новая формула, breaking change | `3.35.0` → `4.0.0` |

**ВАЖНО:** Изменение расчётов = MAJOR bump + обязательное явное разрешение владельца.

---

<a id="сборка-и-упаковка"></a>
## Как собрать проект

### Шаг 1: Сборка

```batch
build.bat
```

Что делает:
1. Чистит `bin/obj`.
2. Восстанавливает NuGet-пакеты.
3. Собирает Release с `PublishSingleFile=true`.
4. Копирует `prices.json`, `app_icon.ico`, `check-deps.bat`.
5. Создаёт `settings.json` с дефолтами.
6. Создаёт ZIP: `publish\ARC-Frame-X.Y.Z-full.zip`.
7. Запускает приложение.

### Шаг 2: Создание установщика (опционально)

```batch
tools/release/compile-installer.bat
```

Требует Inno Setup 6. Создаёт `Output\setup.exe`.

### Шаг 3: Обновление releases.json

Запустить PowerShell-скрипт (или вручную):

```powershell
tools/release/update-releases-json.ps1
```

Или вручную добавить запись в `releases.json`:
```json
{
    "version": "3.35.0",
    "date": "2026-06-23",
    "type": "Исправление",
    "title": "...",
    "changes": ["..."],
    "url": "https://github.com/DdepRest/arc-frame/releases/download/v3.35.0/ARC-Frame-3.35.0-full.zip",
    "size": 66659897,
    "sha256": "..."
}
```

---

## Как найти итоговый файл сборки

После `build.bat`:
- **EXE:** `publish\MosquitoNetCalculator.exe`
- **ZIP для GitHub:** `publish\ARC-Frame-X.Y.Z-full.zip`
- **Установщик:** `Output\setup.exe` (после `tools/release/compile-installer.bat`)

---

## Какой файл прикреплять к GitHub Release

**Asset:** `ARC-Frame-X.Y.Z-full.zip`

Это ZIP, содержащий `MosquitoNetCalculator.exe` + зависимые DLL + папку `tessdata` (встроенный OCR-фолбэк Tesseract — rus/eng traineddata) + папки `x64`/`x86` (нативные библиотеки Tesseract — leptonica/tesseract50, single-file publish их НЕ встраивает). Если в релизе не будет `tessdata` или `x64`, локальный OCR на машинах без языкового пакета Windows перестанет работать.

---

## Формат тега

**Tag:** `v3.35.0` (с префиксом `v`).

**Название релиза:** `Version 3.35.0` или краткое описание.

---

<a id="cicd"></a>
## Автоматизированный CI/CD pipeline (GitHub Actions)

Проект использует два workflow в `.github/workflows/`:

### `ci.yml` — Build & Test

- **Trigger:** push/PR в `main`, ручный запуск (`workflow_dispatch`).
- **Runner:** `windows-latest`.
- **Шаги:**
  1. Checkout (full history).
  2. Setup .NET 8 SDK.
  3. `dotnet restore MosquitoNetCalculator.sln`
  4. `dotnet build MosquitoNetCalculator.sln -c Release --no-restore`
  5. `dotnet test MosquitoNetCalculator.sln -c Release --no-build`
  6. Upload build artifacts (опционально, для отладки).

### `release.yml` — Build, Test, Publish, Release

- **Trigger:** push тега `vX.Y.Z`.
- **Runner:** `windows-latest`.
- **Права:** `contents: write` (для создания Release и push `releases.json`).
- **Шаги:**
  1. Build + Test (тот же gate, что и `ci.yml`).
  2. `dotnet publish` single-file self-contained для `win-x64`.
  3. Создание ZIP `ARC-Frame-X.Y.Z-full.zip`.
  4. Вычисление SHA-256.
  5. Обновление `releases.json` build-time полей (`url`, `size`, `sha256`, `date`).
  6. Создание GitHub Release с ZIP-asset.
  7. Commit `releases.json` в `main`.

> **⚠️ Правило безопасности:** `releases.json` в ветке `main` является **триггером автообновления**. Workflow создаёт GitHub Release **ДО** push'а `releases.json`, чтобы пользователи не видели обновление раньше, чем ZIP станет доступен.

### Ручной pipeline vs CI/CD

- Для обычных релизов используйте **CI/CD**: push тега `vX.Y.Z` — остальное сделает workflow.
- Ручной pipeline (см. ниже) оставлен как fallback и для локальной отладки.

---

<a id="пайплайн-релиза"></a>
## Канонический Pipeline релиза (выучить один раз)

> **⚠️ Правило безопасности:** `releases.json` в ветке `main` является **триггером автообновления**. Как только новая запись попадает в `main`, старые программы могут увидеть обновление. Поэтому `releases.json` нельзя публиковать в `main` раньше, чем GitHub Release создан и ZIP-asset загружен. Иначе пользователи увидят «Доступно обновление», но скачать не смогут.

Единственная причина, по которой этот pipeline нарушается — попытки «пропустить шаги ради скорости». Не пропускай. Один релиз в неделю — это нормально, два сломанных CDN-кэша за день — нет.

**Запрещено — дополнительные директивы** (главное правило порядка публикации — выше в ⚠️, здесь только проектное):

- Пуш `releases.json` без SHA-256 в записи — watchdog.bat откатится на `.exe.bak` и пользователь останется на старой версии.
- Хардкод-версий в тестах журнала обновлений запрещён на уровне КОДА с v3.54.1: `UpdateLogTests.AllNewestFirst_FirstItemIsNewest` и `GetChangesSince_LatestVersion_ReturnsEmpty` сверяются с `UpdateService.CurrentVersion` (резолвится из `<Version>` csproj), поэтому пины обновлять не нужно — при bump падение этого теста означает отсутствующую/несогласованную запись в `update-log.json`. История: пин забывали синхронизировать минимум дважды (3.53.2 ушла в тег с пином на 3.53.1), и CI-гейт релиза падал, лишь маскируя причину 20-минутным таймаутом.

### Этап 1 — Подготовка (автоматизируемо)

| # | Действие | Команды |
|---|----------|---------|
| 1.1 | Определить текущую версию | `grep '<Version>' MosquitoNetCalculator/MosquitoNetCalculator.csproj` |
| 1.2 | Посмотреть историю с прошлого релиза | `git log vX.Y.Z..HEAD --oneline` |
| 1.3 | Предложить новую версию (с обоснованием) | См. раздел «Как выбирать номер версии» |
| 1.4 | Обновить `<Version>` в `.csproj` | `str_replace` |
| 1.5 | Обновить `CHANGELOG.md` | секция `Unreleased` → `## X.Y.Z — YYYY-MM-DD` |
| 1.6 | Обновить `update-log.json`: текст ДЛЯ ПОЛЬЗОВАТЕЛЯ (что стало лучше, без техжаргона) | ручная правка |
| 1.7 | Обновить `releases.json` (полная запись version+date+type+title+changes+url+size+sha256+mirrorUrl-плейсхолдер) | ручная правка |
| 1.8 | Обновить `CURRENT_STATE.md` (дату «Last verified» ставит `sync-last-verified.ps1`) | ручная правка |
| 1.9 | Запустить тесты | `dotnet test MosquitoNetCalculator.sln -c Release` |
| 1.10 | Показать владельцу финальный отчёт | ждать явного подтверждения |

#### 1.8 — дата «Last verified» ставится автоматически

Дату не проставляют руками: `agents/scripts/sync-last-verified.ps1` вставляет
сегодняшнюю дату и версию из csproj первой записью в секцию `## Last verified`
тронутых `agents/docs/*.md` (идемпотентно, BOM и концы строк файла сохраняются).
Локальный `pre-commit` (ставится `agents/scripts/install-git-hooks.ps1`) делает это
на каждом коммите — днём коммита, потому что именно её сверяет `validate-docs.ps1` #7.
В индекс при этом уходит ТОЛЬКО строка записи (не файл целиком): иначе в коммит
попадали бы незастейдженные правки чужой задачи — сценарий и замер в GOTCHAS §41.
Без хука: `sync-last-verified.ps1 -All` перед финальным отчётом; `-Check` — проверка
без записи (exit 1, если дата отстала от последнего коммита файла). `sync-version.ps1`
(CONTROL#13) остаётся релизным случаем — сменой версии. Разбор — GOTCHAS §40.

#### 1.6 — голос записи: что можно писать в «Что нового»

`update-log.json` читает пользователь (окно «Что нового» и вкладка «Обновления»),
поэтому в пунктах НЕ бывает: путей и имён файлов, токенов и идентификаторов
(`Radius.Card`, `Motion.Run`), замеров в пикселях, счётчиков прогонов и «pass»,
hex-цветов, ссылок на GOTCHAS, названий классов платформы (WPF/XAML/DataGrid…)
и слов «тест», «сборка», «оверлей», «токен», «бюджет», «ратчет», «харнесс».
Технический разбор пишется в `CHANGELOG.md` — он для разработчика.

Проверка автоматическая: `MosquitoNetCalculator.Tests/Services/UpdateLogVoiceTests.cs`
роняет сборку на техжаргоне в записях начиная с версии 3.50.0 и держит бюджет
карточки (≤ 14 пунктов, ≤ 480 знаков на пункт). Разбор — GOTCHAS §39.

`tools/release/generate-update-log.ps1` берёт версию и дату из CHANGELOG,
а title/changes — из уже курированной записи json (человеческий текст НЕ затирается
техническим). Если записи версии в json ещё нет, скрипт создаст её из CHANGELOG как
ЧЕРНОВИК и напечатает warning: вычитай текст перед релизом, иначе страж упадёт.

### Этап 2 — Сборка (автоматизируемо)

| # | Действие | Команды |
|---|----------|---------|
| 2.1 | Очистить bin/obj, publish | `rmdir /s /q publish MosquitoNetCalculator\bin MosquitoNetCalculator\obj` |
| 2.2 | Restore + publish single-file | `dotnet publish MosquitoNetCalculator/MosquitoNetCalculator.csproj -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -p:EnableCompressionInSingleFile=true -o publish` |
| 2.3 | Скопировать resources в publish | `cp MosquitoNetCalculator/prices.json MosquitoNetCalculator/Resources/app_icon.ico check-deps.bat publish/` + создать `publish/settings.json` + `mkdir publish/tessdata && cp MosquitoNetCalculator/Resources/tessdata/* publish/tessdata/` |
| 2.4 | Создать ZIP с .exe + DLL + tessdata + x64/x86 | `powershell -NoProfile -Command "Compress-Archive -Force -Path 'publish\MosquitoNetCalculator.exe','publish\*.dll','publish\tessdata','publish\x64','publish\x86' -DestinationPath 'publish\ARC-Frame-X.Y.Z-full.zip'"` |
| 2.5 | Вычислить SHA-256 | `certutil -hashfile 'publish\ARC-Frame-X.Y.Z-full.zip' SHA256` |
| 2.6 | Вычислить размер файла | `(Get-Item 'publish\ARC-Frame-X.Y.Z-full.zip').Length` |
| 2.7 | Вписать size+SHA-256 в `releases.json` | ручная правка |

**ВАЖНО:** `Build.bat` запускает `start ""` для приложения в конце — это неудобно для batch-релизов. Используй прямые команды выше вместо `build.bat`.

### Этап 3 — Публикация GitHub Release (только после явного разрешения владельца)

| # | Действие | Команды |
|---|----------|---------|
| 3.1 | Коммит кода+документации (БЕЗ releases.json) | `git add <.csproj, CHANGELOG.md, update-log.json, источники, CURRENT_STATE.md>` |
| 3.2 | Push в main (см. ниже про rebase sequence) | `git pull --rebase origin main && git push origin main` |
| 3.3 | Подготовить release notes | в `/tmp/release-notes.md` (отдельный .md файл) |
| 3.4 | Создать GitHub Release с ZIP | `gh release create vX.Y.Z 'publish/ARC-Frame-X.Y.Z-full.zip' --title 'Version X.Y.Z' --notes-file /tmp/release-notes.md` |
| 3.5 | Проверить, что Release не draft | `gh release view vX.Y.Z --json isDraft,isPrerelease` |

**Если `gh release create` падает с TLS timeout:**
1. Сначала проверить соединение: `curl -I https://api.github.com`
2. Если timeout — подождать 1-2 мин и повторить
3. Если всё равно падает — создать Release через Web UI: https://github.com/DdepRest/arc-frame/releases/new

### Этап 4 — Push `releases.json` (ТОЛЬКО после успешного шага 3.4)

| # | Действие | Команды |
|---|----------|---------|
| 4.1 | Подтвердить, что GitHub Release существует и ZIP загружен | `gh release view vX.Y.Z --json url,assets` |
| 4.2 | Добавить releases.json | `git add releases.json` |
| 4.3 | Коммит + push | `git commit -m "release: update releases.json for vX.Y.Z" && git push origin main` |

**И только после этого** старые программы увидят новое обновление.

### Зеркало ZIP (автоматически в CI, шаг «Publish mirror ZIP»)

`.github/workflows/release.yml` публикует **байт-в-байт тот же ZIP** под rolling-тегом `mirror-latest`. Каждый успешный push создаёт новый orphan-коммит только с текущим ZIP и force-updates тег; URL имеет вид `https://raw.githubusercontent.com/DdepRest/arc-frame/mirror-latest/ARC-Frame-X.Y.Z-full.zip`. Если ZIP имеет размер **≥ 95 MiB**, зеркало пропускается, чтобы не приближаться к лимиту GitHub 100 MiB; релиз при этом продолжается. В манифест записывается пустой `mirrorUrl`, поэтому клиент не пытается использовать отсутствующее зеркало.

#### Ограничения rolling-тега `mirror-latest`

1. **В зеркале лежит только текущий релиз.** Тег при каждом релизе force-updates — старый ZIP под `mirror-latest` после этого недоступен, и `mirrorUrl` в записях манифеста **более старых** версий становится невалидным (404). Зеркало — запасной канал для актуальной версии, а не постоянный архив по версиям. Следствие: клиент, обновляющийся со старой версии после выхода следующего релиза, при обращении к зеркалу получит отказ — это ожидаемо; основной канал (GitHub Release Asset) от force-update тега не зависит.
2. **ZIP ≥ 95 MiB → зеркала нет.** Релиз продолжается без запасного канала; `mirrorUrl` остаётся пустым, клиент пропускает fallback (поведение как до введения зеркала).
3. **Рост репозитория.** Каждый mirror-push добавляет orphan-коммит (~размер ZIP); блобы остаются в git-истории, даже когда тег укатился дальше. Чистка — только через history-GC/filter, осторожно с зафиксированными тегами.
4. **CDN-задержка.** Свежезапушенный тег `mirror-latest` подвержен тому же кэшу `raw.githubusercontent.com` (5-15 мин), что и `releases.json`. Проверка зеркала сразу после релиза может отдать старый ZIP или 404 — пункт чеклиста при необходимости повторить позже.

### Git push sequence (если remote отстаёт или есть конфликт)

> Если `git push` **зависает** на запросе учётных данных (в агентской оболочке GCM уходит в интерактив без `/dev/tty`) — это НЕ конфликт с remote: авторизация настроена через `gh`. Что настроено, как проверить и как откатить — `AGENT_GIT_AUTH.md`.

Частая ошибка: после коммита кода+документации `git push` падает с `error: failed to push some refs`. Это значит, что в remote main есть коммиты, которых нет локально (например, другой процесс влил что-то в main параллельно). Решение:

```bash
# 1. Сохранить uncommitted changes (включая releases.json)
git stash
# 2. Подтянуть remote и перенести локальные коммиты поверх
git pull --rebase origin main
# 3. Запушить
git push origin main
# 4. Восстановить stashed changes (включая releases.json, ЕСЛИ ещё не опубликован Release)
git stash pop
```

Если на шаге 4 `stash pop` вызывает merge-конфликт в `releases.json`, это значит, что remote main всё ещё содержит предыдущую версию `releases.json`. Решение:

```bash
# releases.json в сташе — это всегда более новая (правильная) версия
git checkout --theirs releases.json
git add releases.json
git commit -m "release: update releases.json for vX.Y.Z"
```

**НИКОГДА не делай `git checkout --ours releases.json`** — это сохранит remote-версию (старую).

### Чеклист «выполнено всё»

После всех 4 этапов убедись:

- [ ] `version` в `.csproj` = X.Y.Z
- [ ] `latest` в `releases.json` = X.Y.Z → git push выполнен
- [ ] `releases.json` в remote main содержит sha256 = реальный
- [ ] GitHub Release `vX.Y.Z` опубликован (не draft, не prerelease)
- [ ] ZIP-asset скачивается через URL из `releases.json`
- [ ] Зеркальный ZIP отвечает HTTP 200 (`mirrorUrl` из `releases.json` → rolling-тег `mirror-latest`; при CDN-задержке проверку через 5-15 мин повторить)
- [ ] Старая версия 3.40.4 (предыдущая) видит X.Y.Z через «Проверить обновления»

---

## ⏱ Почему пользователь может видеть «обновлений нет» еще 5-15 мин

После пуша `releases.json` в `main` GitHub CDN-кэш на `raw.githubusercontent.com` может отдавать старую версию файла **5-15 минут** (иногда дольше). Это нормальное поведение CDN, не баг. Если пользователь старой версии сообщает «программа не детектит новую версию» сразу после релиза:

1. Сначала проверить, что все 4 этапа завершены.
2. Диагностика «не видит обновление» — см. AUTO_UPDATE.md.
3. Подождать 5-15 мин для CDN-кэша.
4. Перезапуск программы пользователем сбрасывает HttpClient-кэш.

---

<a id="cdn-troubleshooting"></a>
## Что делать, если автообновление не видит новую версию

1. Проверить, что `releases.json` закоммичен в `main`.
2. Проверить, что URL в `releases.json` правильный и файл доступен.
3. Проверить, что `latest` в `releases.json` совпадает с версией в `.csproj`.
4. Проверить, что SHA-256 в `releases.json` совпадает с реальным хешем ZIP.
5. Проверить, что GitHub Release не draft и не prerelease.
6. Проверить `UpdateService.CurrentVersion` через Debug-лог.
7. **Проверить CDN-кэш** (см. AUTO_UPDATE.md раздел «Диагностика «не видит обновление»»):
   ```bash
   # Проверить через raw.githubusercontent.com (CDN-кэшировано):
   curl -s "https://raw.githubusercontent.com/DdepRest/arc-frame/main/releases.json" | python -c "import json,sys; print(json.load(sys.stdin)['latest'])"
   # Проверить через api.github.com (НЕ кэшируется):
   curl -s "https://api.github.com/repos/DdepRest/arc-frame/contents/releases.json" | python -c "import json,sys,base64; print(json.loads(base64.b64decode(json.load(sys.stdin)['content']))['latest'])"
   ```
   Если `raw` отдаёт старую версию, а `api` — новую: **CDN-кэш**. Подождать 5-15 мин.

---

## CI-релизы (тег vX.Y.Z → release.yml) и секрет OFFICE_REPORT_TOKEN

Параллельно с ручным pipeline выше работает автоматический: push тега `vX.Y.Z` → `.github/workflows/release.yml` собирает, тестирует, публикует GitHub Release и коммитит обновлённый `releases.json` в main.

⚠️ **Секрет `OFFICE_REPORT_TOKEN`** (одна настройка): CI-сборка вшивает токен gist админ-панели в EXE из env `OFFICE_REPORT_TOKEN` (csproj-target `GenerateOfficeReportToken`). Добавьте его один раз — GitHub → Settings → Secrets and variables → Actions → New repository secret: имя `OFFICE_REPORT_TOKEN`, значение = содержимое `MosquitoNetCalculator/.office-report-token` (файл в git не коммитится). Без секрета релиз соберётся, но будет БЕЗ токена: программы, установленные/обновлённые с такого релиза, НЕ отправляют отчёты в админ-панель — офисы «молчат» (именно это происходило с CI-релизами до исправления). Локальные сборки (`build.bat`) берут токен из `.office-report-token` и репортят как раньше.

---

## Source files

- `MosquitoNetCalculator/MosquitoNetCalculator.csproj`
- `releases.json`
- `MosquitoNetCalculator/Resources/update-log.json`
- `build.bat`
- `tools/release/compile-installer.bat`
- `tools/release/update-releases-json.ps1`
- `extract-release-notes.ps1`

## Last verified
2026-12-01 (v3.59.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-11-27 (v3.59.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-11-05 (v3.58.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-11-04 (v3.57.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-11-03 (v3.57.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-11-02 (v3.57.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-11-01 (v3.57.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-30 (v3.57.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-29 (v3.56.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-26 (v3.56.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-25 (v3.56.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-22 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-21 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-20 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-19 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-18 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-12 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-11 (v3.55.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-11 (v3.55.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-08 (v3.55.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.3) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-01 (v3.54.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-30 (v3.53.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-27 (v3.53.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-24 (v3.53.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-21 (v3.53.0) — шаг 1.6 уточнён: что можно писать в «Что нового», страж `UpdateLogVoiceTests`, политика `generate-update-log.ps1` (GOTCHAS §39).

2026-09-14 (v3.53.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.52.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.51.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-11 (v3.50.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-06 (v3.49.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-31 (v3.48.7) — задокументированы ограничения rolling-тега `mirror-latest` (только текущий релиз, skip при ≥95 MiB, рост репозитория, CDN-задержка); чеклист исправлен на `mirror-latest`.

2026-08-30 (v3.48.7) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.6) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.4) — добавлен раздел про CI-релизы и секрет OFFICE_REPORT_TOKEN (release.yml: env в шаге Publish).

2026-08-03 (v3.47.3) — само-обновление (CONTROL#13): перепроверено при синхронизации версий; pipeline актуален для v3.47.3.

2026-07-20 (v3.47.1 release: добавлен create-manual-update.ps1 для portable ZIP ручного обновления; 4-stage pipeline + git push sequence + CDN-cache diagnostic systematized after real release run)
