# INTENTS.md — mapping намерений на файлы

> How AI agents use this: On the Intake phase, after understanding the user's request, check this table to jump directly to relevant files instead of full codebase exploration.

## UI / интерфейс

| Пользователь хочет | Смотреть файлы |
|---|---|
| Скрыть/показать колонку в таблице | `OrderItemsControl.xaml`, `OrderItem.Calculations.cs` (display свойства), `MainWindow.xaml.cs` (editing gates) |
| Изменить панель быстрого ввода (QuickAdd) | `QuickAddControl.xaml`, `QuickAddControl.xaml.cs`, `OrderItem.cs` (продуктовые set'ы) |
| Изменить таблицу заказов (DataGrid) | `OrderItemsControl.xaml`, `OrderItemsControl.xaml.cs`, `MainWindow.DataGrid.cs`, `GOTCHAS.md#19` (конвертер в шаблоне) |
| Изменить боковую панель (клиент, договор) | `SidebarControl.xaml`, `SidebarControl.xaml.cs`, `ClientInfo.cs` |
| Форматировать примечания (жирный/курсив/цвет/список) — без видимых маркеров | `Controls/SidebarControl.xaml(.cs)` (редактор `RtfNotes` + команды форматирования), `Services/NotesFormatter.cs` (синтаксис хранимой строки), `Services/NotesDocumentBuilder.cs` ⇄ `Services/NotesMarkupWriter.cs` (конвертация markup ⇄ документ редактора), `GOTCHAS.md#48` |
| Изменить итоговую карточку | `TotalCardControl.xaml`, `TotalCardControl.xaml.cs`, `CalculationViewModel.cs` |
| Изменить панель действий | `ActionBarControl.xaml`, `ActionBarControl.xaml.cs` |
| Изменить кнопку/окно «Шаблоны» | `Controls/TemplatesWindow.xaml(.cs)`, `Services/OrderTemplateService.cs`, `ActionBarControl.xaml(.cs)` (кнопка) |
| Добавить новый шаблон в каталог | `Services/OrderTemplateService.cs` (`All` — новая запись `OrderTemplate`; UI не меняется) |
| Изменить вкладку «Заказы» | `OrdersHistoryControl.xaml`, `OrdersHistoryControl.xaml.cs`, `OrdersHistoryViewModel.cs` |
| Изменить тему/цвета | `Themes/Brushes.xaml`, `ThemeService.cs`, `DECISIONS.md#10`, `GOTCHAS.md#7` |
| Открыть/изменить админ-панель (вкладки «Обновления»/«Статистика», устройства офиса) | `Controls/AdminPanelControl.xaml(.cs)` (TabControl — новые секции добавляются сюда), `Services/OfficeReportService.cs` (gist-канал, per-device файлы), `Models/OfficeDeviceRow.cs` (устройство офиса), `Services/OfficeStatusCalculator.cs` (статусы по устройствам), `Services/OfficeStatsCalculator.cs` (статистика заказов, сумма по устройствам), `Services/OfficeReportScheduler.cs` (периодическая отправка каждые 30 мин), `MainWindow.xaml` (NavBtnAdmin/AdminOverlay; отчёт при фоновой проверке обновлений), `Controls/TitleBarControl.xaml.cs` (отчёт при ручной проверке), `Controls/AdminPasswordWindow.xaml(.cs)` (вход по паролю) |
| Добавить новую секцию в админ-панель (например «Активность») | `Controls/AdminPanelControl.xaml` (новый TabItem) + `Models/OfficeReport.cs` (новое поле в отчёте, обратносовместимо) + при необходимости новый `*Calculator` (чистая логика) |
| Устройство числится в двух офисах (дубль привязки) | `Services/OfficeReportService.cs` (`ComputeOldOfficeFilesToDelete` — атомарный переезд в `SendReportAsync`; `ComputeStaleBindingsToDelete` — самоисцеление при рефреше панели), `Services/AppSettingsService.cs` (`LastReportedPrefix`), `Controls/AdminPanelControl.Actions.cs` (ручная отвязка) |
| Поиск/фильтр/группировка в админ-панели | `Controls/AdminPanelControl.Filter.cs` (чистая логика `OfficeRowFilter` + ICollectionView) |
| Изменить хранилище отчётов офисов (gist, токен) | `Services/OfficeReportService.cs` (GistId/CompiledToken), `Services/AppSettingsService.cs` (OfficeReportToken/GistId в settings.json), `agents/docs/CURRENT_STATE.md` |
| Периодически сверять местоположение (неверный офис у сотрудников), не надоедая | `Services/LocationCheckService.cs` (пороги 30/3 дня, `ShouldPrompt`/`BuildAdminHint`), `Controls/LocationCheckBanner.xaml(.cs)` (полоса-напоминание), `MainWindow.LocationCheck.cs` (проводка, отметки), `Services/AppSettingsService.cs` (`LocationConfirmedAtUtc`/`LocationSnoozeUntilUtc`), `WelcomeWindow.xaml.cs` (выбор локации = подтверждение) |
| Увидеть в админ-панели, у кого локация давно не подтверждена | `Models/OfficeReport.cs` (`locationConfirmedAt` в отчёте), `Services/OfficeReportService.cs` (`SendReportAsync`), `Services/OfficeStatusCalculator.cs` (поле в `OfficeDeviceRow`), `Models/OfficeDeviceRow.cs` (`LocationCheckHint`), `Controls/AdminPanelControl.xaml` (чип устройства) |
| Изменить стили кнопок/карточек/таблиц | `Themes/*Styles.xaml`, `GOTCHAS.md#7`, `GOTCHAS.md#19` (DynamicResource в Binding.Converter запрещён) |

## Товары / добавление

| Пользователь хочет | Смотреть файлы |
|---|---|
| Добавить новый товар | `prices.json`, `PriceService.cs` (DefaultPrices + ApplyMigrations), `OrderItem.cs` (product sets), `QuickAddControl.xaml.cs` |
| Изменить поведение товара при добавлении | `QuickAddControl.xaml.cs` (CmbQuickType_SelectionChanged, QuickAddItem), `OrderItem.cs` (ManualPieceProducts, AmountOnlyProducts, etc.) |
| Изменить формат отображения товара в таблице | `OrderItem.Calculations.cs` (display свойства), `OrderItemsControl.xaml` (binding'и) |
| Изменить формулу расчёта товара | `OrderItem.Calculations.cs` (Recalculate), `CALCULATION_LOGIC.md` ⚠️ |
| Изменить цену товара | `prices.json`, `PriceService.cs` |
| Отключить колонку для определённых товаров | `OrderItem.cs` (product set'ы: ManualPieceProducts, AmountOnlyProducts, NoColorProducts, WidthOnlyProducts) |

## Расчёты, размеры, Anwis

| Пользователь хочет | Смотреть файлы |
|---|---|
| Изменить формулу Anwis | `AnwisSize.cs`, `AnwisSizeMode.cs`, `AnwisSizeService.cs`, `CALCULATION_LOGIC.md` ⚠️ |
| Изменить монтаж / вычеты | `OrderItem.Installation.cs`, `CALCULATION_LOGIC.md#монтаж`, `GOTCHAS.md#11` ⚠️ |
| Изменить расчёт итогов | `CalculationViewModel.cs` (CalculateTotal), `OrderItem.Calculations.cs` (Recalculate) |
| Проблема с размерами (странные значения) | `GOTCHAS.md#1` (утечка Anwis), `OrderItem.cs` (ШиринаВвод/ВысотаВвод/AnwisSizeMode setter'ы) |

## Печать / КП

| Пользователь хочет | Смотреть файлы |
|---|---|
| Изменить шаблон КП | `Services/FlowDocumentBuilder.cs`, `Services/DrawingService.cs`, `Services/PrintService.cs` (facade), `GOTCHAS.md#6` |
| Добавить поле в КП | `Services/FlowDocumentBuilder.cs`, `Models/OrderItem.cs` (свойства) |
| Проблема с HTML/FlowDocument в КП (кракозябры, наложение) | `GOTCHAS.md#6`, `Services/FlowDocumentBuilder.cs`, `Services/DrawingService.cs` |

## Завод

| Пользователь хочет | Смотреть файлы |
|---|---|
| Текст «На завод» | УДАЛЁН (v3.54): `FactoryTextService`/`SendToFactoryWindow` больше нет; заводские размеры (−20 мм) живут в `AnwisSize.cs` и объяснении режимов (`AnwisSizeService.GetExplanation`) |

## Сохранение / загрузка

| Пользователь хочет | Смотреть файлы |
|---|---|
| Изменить формат сохранения заказов | `OrderItem.Dto.cs`, `OrderStorageService.cs`, `GOTCHAS.md#3`, `GOTCHAS.md#9` |
| Изменить путь хранения данных | `AppSettingsService.cs`, `GOTCHAS.md#9` |
| Проблема с сохранением/загрузкой | `GOTCHAS.md#2,#3,#9`, `OrderStorageService.cs`, `OrderItem.Dto.cs` |

## Релиз / автообновление

| Пользователь хочет | Смотреть файлы |
|---|---|
| Сделать релиз (bump версии) | `RELEASE_PROCESS.md`, `MosquitoNetCalculator.csproj` |
| Настроить автообновление | `UpdateService.cs`, `releases.json`, `AUTO_UPDATE.md` |
| Проблема с автообновлением | `AUTO_UPDATE.md`, `releases.json`, `UpdateService.cs`, `Generate-update-log.ps1` |
| Обновить releases.json | `tools/release/update-releases-json.ps1`, `releases.json`, `RELEASE_PROCESS.md` |

## Цены

| Пользователь хочет | Смотреть файлы |
|---|---|
| Изменить стартовый каталог цен | `PriceService.cs` (DefaultPrices), `prices.json` |
| Мигрировать цены | `PriceService.cs` (ApplyMigrations), `GOTCHAS.md#4` |
| Изменить вкладку «Цены» | `PricesControl.xaml`, `PricesControl.xaml.cs`, `PricesViewModel.cs` |

## Тесты

| Пользователь хочет | Смотреть файлы |
|---|---|
| Найти тест для OrderItem | `MosquitoNetCalculator.Tests/Models/OrderItemTests.cs` |
| Найти тест для расчётов | `MosquitoNetCalculator.Tests/ViewModels/CalculationViewModelTests.cs`, `ManualChecklistTests.cs` |
| Проверить эталонный расчёт | `CALCULATION_TEST_CASES.md` |

## AI Agent Mode

| Пользователь хочет | Смотреть файлы |
|---|---|
| Изменить AI-чат/панель | `Controls/AiAssistantControl.xaml(.cs)`, `Controls/AiAssistantWindow.xaml(.cs)`, `ViewModels/AiAssistantViewModel.cs`, `Services/AiAssistantService.cs` |
| Изменить AI-действия (план→подтверждение→выполнение) | `Models/AiActionPlan.cs`, `Services/AiPlanBuilder.cs`, `AiPlanValidator.cs`, `AiPlanExecutor.cs`, `AiCommandParser.cs` |
| Изменить slash-команды AI (без LLM) | `Services/AiLocalCommandRouter.cs` (команды: /товары /цены /итоги /статус /объясни и др.) |
| Изменить выбор модели AI | `Services/AiModelSelector.cs`, `Models/AiModelOption.cs`, `Controls/AiApiKeyDialog.*` |
| Изменить список/доступность моделей (каталоги, free-фильтр, автоанализ) | `Services/AiAssistantService.cs` (FetchAvailableModelsAsync/IsGeneralChatModel/IsChatModel/AnalyzeAvailableModelsAsync/ProbeModelAsync), `Models/AiModelAvailability.cs`, `Services/AppSettingsService.Ai.cs` (SaveModelAvailability/LoadModelAvailability) |
| Изменить контекст заказа для LLM | `Services/AiOrderContextBuilder.cs`, `Models/AiOrderContext.cs`, `Models/AiCalculationExplanationContext.cs` |
| Изменить карточку уточнения параметров | `Models/AiClarificationForm.cs`, `AiAssistantControl.xaml` (XAML-карточка), `AiAssistantViewModel.SubmitClarificationForm` |
| Изменить телеметрию AI | `Models/AiRequestMetrics.cs`, `Services/AiTelemetryService.cs` |
| AI-регрессии (релиз) | `agents/scripts/what-to-update.ps1 -RunAiTests`; фильтр `AiGoldenCase|AiPlan|AiTelemetry` → CHEATSHEET#17b |
| Открыть/закрыть AI-панель (overlay) | `MainWindow.AI.cs` (ToggleAiOverlay/OpenAiAssistant/CloseAiAssistant), `MainWindow.xaml` (AiOverlay) |
| Прикрепить/отправить картинку в AI | `Controls/AiAssistantControl.xaml(.cs)` (BtnAttach), `Models/AiImageAttachment.cs`, `ViewModels/AiAssistantViewModel.cs` (Attachments), `Services/AiAssistantService.cs` (image_url-части) |

## A.R.C. / автодокументирование

| Пользователь хочет | Смотреть файлы |
|---|---|
| Сгенерировать индекс символов | Run: `powershell -File agents/scripts/gensymbols.ps1` |
| Проверить документацию | Run: `powershell -File agents/scripts/validate-docs.ps1` |
| Узнать что обновить в docs | Run: `agents/scripts/what-to-update.ps1 $(git diff --name-only)` |
| Перегенерировать DOCUMENTATION_MATRIX.md | Run: `powershell -File agents/scripts/render-matrix.ps1` |
| Добавить новый файл в матрицу | Edit: `documentation-matrix.json`, then run `agents/scripts/render-matrix.ps1` |
| Проверить синхронизацию перед коммитом | Run: `powershell -File agents/scripts/arc-check.ps1` |
| Разбил большой файл на части | Run: `agents/scripts/gensymbols.ps1`; update INTENTS.md, MODULES.md, DOCUMENTATION_MATRIX.md, CURRENT_STATE.md → CONTROL#13 |
| Переименовал/переместил файл или класс | Run: `agents/scripts/gensymbols.ps1`; update INTENTS.md, MODULES.md, DOCUMENTATION_MATRIX.md → CONTROL#13 |
| Добавил новый класс/сервис/модуль | Run: `agents/scripts/gensymbols.ps1`; update INTENTS.md (если есть intent), MODULES.md → CONTROL#13 |
| Изменил сигнатуры методов/свойств | Run: `agents/scripts/gensymbols.ps1` (SYMBOL_INDEX.md) → CONTROL#13 |
| Изменил бизнес-логику/формулы/монтаж | `CALCULATION_LOGIC.md`, `GOTCHAS.md`, `CALCULATION_TEST_CASES.md` ⚠️ critical domain → CONTROL#3 |
| Изменил процессы (релиз/автообновление) | `RELEASE_PROCESS.md`, `AUTO_UPDATE.md` → CONTROL#13 |
| Изменил саму систему документации (правила/routing) | `MULTI_AGENT_ARC_CALC_CONTROL.md`, `CHEATSHEET.md`, `AGENTS.md`, `CURRENT_STATE.md` → CONTROL#13 |
| Не уверен, обновлять ли docs | Run: `agents/scripts/what-to-update.ps1 $(git diff --name-only)`; если система неактуальна — обязан обновить → CONTROL#13 |
| Git push виснет / просит логин (авторизация) | `AGENT_GIT_AUTH.md` — gh credential helper: что настроено, как проверить, как откатить |

---

## Usage in A.R.C. workflow

```
Intake phase: user describes intent
  -> check this file for matching pattern
  -> jump to relevant files directly
  -> skip full codebase exploration
  -> saves ~80% of context-gathering tokens
```

## Source files

- `INTENTS.md` — this file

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

2026-10-25 — добавлен mapping «периодически сверять местоположение» → `LocationCheckService` / `LocationCheckBanner` / `MainWindow.LocationCheck.cs`.

2026-10-23 (v3.56.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-18 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-12 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-11 (v3.55.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-11 (v3.55.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-08 (v3.55.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-08 (v3.54.3) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-04 (v3.54.3) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-30 (v3.53.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-27 (v3.53.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-24 (v3.53.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-14 (v3.53.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.52.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.51.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-11 (v3.50.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-06 (v3.49.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.7) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.6) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.4) — auto-synced from csproj (sync-version.ps1, CONTROL#13).


2026-08-24 (v3.47.4) — добавлена секция «AI Agent Mode»: mapping намерений на AI-файлы (AiAssistant*, AiPlan*, AiCommandParser, AiLocalCommandRouter, AiModelSelector, AiOrderContextBuilder, AiClarificationForm, AiRequestMetrics, AI-регрессии, overlay-скрипты).

2026-08-03 (v3.47.3) — добавлены mapping'и структурных изменений (разбивка/переименование/новые классы/сигнатуры/бизнес-логика/процессы/сама система документации) согласно CONTROL#13.

2026-07-12 — документ перепроверен в рамках Фазы 3 рефакторинга; routing-таблица и mapping намерений на файлы актуальны. Учтена декомпозиция `PrintService` на `FlowDocumentBuilder`/`DrawingService`/`FixedDocumentBuilder`/`PrintQueueManager`/`PdfExportService` и bugfix экономии Старт/F-планка в откосах.

2026-06-27 (создан)
