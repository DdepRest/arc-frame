# GOTCHAS.md

## Опасные места

## ⚡ Быстрый реестр ловушек (Quick Index)
> Найди свою тему в таблице ниже и переходи сразу к нужной секции (Ctrl+F по номеру). Читать весь файл на 190 КБ **НЕ ТРЕБУЕТСЯ**.

| # | Домен / Тема | Файлы / Компоненты | Краткая суть ловушки |
|---|---|---|---|
| 1 | Расчёты / Anwis | `OrderItem.cs` | Утечка формул Anwis на другие товары без проверки `IsAnwis` |
| 2 | Расчёты / Anwis | `OrderItem.cs` | При загрузке/клонировании зови `SetAnwisModeQuiet`, а не setter |
| 3 | Данные / Хранение | `OrderItem.Dto.cs`, `OrderStorageService` | Не сохраняй `CalculatedValue` и `Total` в JSON (derived-поля) |
| 4 | Прайс / Цены | `PriceService.cs` | Новые товары добавляй и в `DefaultPrices`, и в `ApplyMigrations` |
| 5 | Релиз / Обновление | `UpdateService.cs`, `releases.json` | Манифест `releases.json` пушится ПОСЛЕ GitHub Release |
| 6 | Печать / КП | `FlowDocumentBuilder.cs` | Обязательный `EscapeHtml` для всех строк пользователя в КП |
| 7 | UI / Темы | `ThemeService.cs`, `Brushes.xaml` | Замороженные кисти: `Freeze()` нельзя менять на лету |
| 8 | Сборка / Single-file | `App.xaml.cs`, `VersionResolver` | В single-file publish `Assembly.GetName().Version` возвращает null |
| 9 | Данные / Пути | `OrderStorageService.cs` | Пути к данным только в `%AppData%`, не рядом с `.exe` |
| 10 | UI / Undo | `UndoRedoService.cs` | Мутации в Undo должны быть атомарными, без лишних событий |
| 11 | Расчёты / Монтаж | `OrderItem.cs` | `InstallationSurcharge`: расхождение комментария и кода |
| 12 | Расчёты / Монтаж | `OrderItem.cs` | Монтаж с `Quantity > 1`: deduction умножается на Q (per piece) |
| 13 | UI / DataGrid | `MainWindow.xaml` | Автоширина колонки «Цена»: `LostFocus` обрезает текст при наборе |
| 14 | UI / DataGrid | `MainWindow.xaml.cs` | `DataGridTextColumn SelectAll`: гонка потоков `Dispatcher.BeginInvoke` |
| 15 | UI / Реактивность | `OrderItem.cs` | `PropertyChanged` на W/H перехватывает ввод на каждом нажатии |
| 16 | Данные / Миграции | `CalculationViewModel.cs` | Per-linear-meter товары: старые JSON ломают формулу v3.47 |
| 17 | UI / Монтаж | `OrderItem.cs` | Поле «Сумма» в монтаже: знак нельзя терять при нулевом значении |
| 18 | Расчёты / Импост | `OrderItem.cs`, `ProductCatalog` | Импост — производный флаг (W>=500 или H>=1500), дверная сетка исключена |
| 19 | UI / XAML | `Themes/` | `DynamicResource` внутри `Binding.Converter` крашит только в рантайме |
| 20 | UI / Шрифты | `AppFontService.cs` | Вшитый шрифт: абсолютный pack-URI со `#` молча даёт системный фолбэк |
| 21 | Тесты / xUnit | `Tests/` | Одно `Application` на процесс + xUnit parallelism = «ресурс не найден» |
| 22 | UI / Окна | `Themes/WindowStyles.xaml` | Неявный стиль `Window` не применяется к окнам-наследникам |
| 23 | UI / Анимации | `Themes/Tokens.Motion.xaml` | Анимация нулевой длины всё равно завершается (reduced-motion гейт) |
| 24 | UI / Типографика | `Themes/Tokens.Typography.xaml` | У Inter ступень 13px вырождена: высота чернил прыгает на +22% |
| 25 | UI / Таблица | `Controls/OrderItemsControl.xaml` | Плотность таблицы: высоту строки держит контрол, а не текст |
| 26 | UI / Шрифты | `Themes/` | Дробный/вне-шкальный размер шрифта «вытягивает» глифы на 100% DPI |
| 27 | UI / Скругления | `Themes/Tokens.Radius.xaml` | Радиусы мимо шкалы: `Radius.Pill` (999) на широких блоках даёт эллипс |
| 28 | UI / Таблица | `Themes/DataGridStyles.xaml` | Числа в таблице: при правом выравнивании воздух даёт ЛЕВЫЙ отступ |
| 29 | UI / Попапы | `Themes/MiscStyles.xaml` | Меню и подсказки живут в своём дереве — шрифт окна до них не доходит |
| 30 | Тесты / UI | `.tools/uiverify.ps1` | Смок-харнесс: клик и кадр обязаны доказать, что окно принадлежит нам |
| 31 | UI / Шрифты | `AppFontService.cs` | Семья шрифта мимо токена: tofu на Win10 без единого падения теста |
| 32 | Системное / Шрифты | `FontSelfInstallService.cs` | Per-user самоустановка шрифта Inter: ловушки GDI и реестра |
| 33 | UI / DataGrid | `Controls/OrderItemsControl.xaml` | `MinWidth` колонки DataGrid перезаписывается автосайзером молча |
| 34 | Тесты / Дизайн | `DesignTokenGuardTests.cs` | Шкала отступов: обязательный контроль ратчет-бюджета литералов |
| 35 | Тесты / UI | `.tools/uiverify.ps1` | Кадр должен зависеть от вида, а не часов: дата и фокус каретки |
| 36 | Релиз / Данные | `update-log.json`, `tools/release` | Перегенерация `update-log.json`: BOM, сортировка и формат секций |
| 37 | Данные / Настройки | `AppSettingsService.cs` | `SaveSettings` не должен глотать ошибки записи на диск |
| 38 | UI / XAML | `Themes/InputStyles.DatePicker.xaml` | DatePicker: попапу нужен свой VisualChild, а клеткам — свои свойства |
| 39 | Релиз / Тексты | `update-log.json`, `CHANGELOG.md` | `update-log.json` — для пользователей, `CHANGELOG.md` — для разработчиков |
| 40 | Документация / Git | `agents/scripts/sync-last-verified.ps1` | Дата `Last verified`: обязательная синхронизация при коммите |
| 41 | Git / Хуки | `agents/scripts/install-git-hooks.ps1` | Хук не должен утаскивать чужие незастейдженные файлы в коммит |
| 42 | Сборка / CLI | `build.bat` | Кириллический путь в `build.bat` молча убивает сборку из Git Bash |
| 43 | Тесты / CI | `Tests/` | Тест с локальным временем автора падает в CI в другом часовом поясе |
| 44 | UI / Темы | `ThemeService.cs` | Оптимизация отключённых анимаций не должна блокировать смену темы |
| 45 | Потоки / Асинхрон | `Threading`, `Dispatcher` | Deadlock-класс «фон ↔ UI»: запрет блокирующих `.Wait()` / `.Result` |
| 46 | Безопасность | `AdminPanelLogic.cs` | Пароль админ-панели вшит в сборку: принятый риск, а не криптозащита |
| 47 | UI / Таблица | `Themes/DataGridStyles.xaml` | Обрезание чисел слева в DataGrid: tabular-шрифт, капс шапок |
| 48 | UI / Редактор | `Controls/SidebarControl.xaml` | Примечания: `RichTextBox` поверх хранимой разметки, цикл модель↔XAML |
| 49 | UI / Токены | `Themes/Tokens.Spacing.xaml` | Токен-рефакторинг: сверяй все 4 компонента `Thickness`, а не только имя |
| 50 | AI / Сеть | `Services/AiAssistantService.cs` | FreeLLMAPI без `/v1` отвечает 200 на что угодно, имитируя соединение |
| 51 | AI / Карточки | `AiClarificationForm.cs` | Карточка уточнения: поддержка списков размеров (`SizeRows`), не 1 шт |
| 52 | UI / Темы | `Themes/Brushes.xaml` | «Стекло» вне темы: белая плёнка невидима на белом и съедает контраст |
| 53 | Тесты / WPF | `ThemeService.cs`, `TestAppThemes` | Смена темы с не-STA нити «крадёт» кисти: падают следующие 10–30 тестов |
| 54 | Тесты / UI | `.tools/uiverify.ps1`, `RefreshNavBadges` | Сцена без доказательства результата и счётчик у отфильтрованного вида: кадр «разъезжается» молча |

---


### 1. Утечка формул коррекции размеров на товары без режимов (КРИТИЧНО)

**Где:** `OrderItem.cs` — свойства `ШиринаВвод`, `ВысотаВвод`, `Размеры`, `AnwisSizeMode`, `HasSizeMode`.

**Что может случиться:** Если забыть проверку `HasSizeMode` в setter'ах, формулы коррекции размеров применятся к Отливу, Козырьку, Откосу материалу, Дверной сетке и т.д.
Режимы размеров поддерживают:
- `Anwis` (5 режимов: ББ60, ББ70, ПП, Проём, Габарит)
- `На навесах` и `Оконная на метал. крепл.` (2 режима: Габарит, Проём с +40 мм)

**Пример бага (исправлен в v3.35.0):**
- Откос материал показывал высоту 30 мм (ReverseCalcHeight ББ60 утекала через `Размеры`).
- Редактирование ширины Откоса добавляло +2 мм (ШиринаВвод setter не проверял IsAnwis).

**Правило:** Всегда проверять `HasSizeMode` перед применением формул коррекции:
```csharp
_width = HasSizeMode
    ? AnwisSize.ОтВвода(raw, Размеры.ВысотаОтображение, _anwisSizeMode, Name).ШиринаРасчёт
    : raw;  // identity для товаров без режимов
```

---

### 2. AnwisSizeMode setter при загрузке/клонировании (КРИТИЧНО)

**Где:** `OrderItem.cs` — свойство `AnwisSizeMode` и метод `SetAnwisModeQuiet`.

**Что может случиться:** При загрузке заказа или клонировании публичный setter `AnwisSizeMode` пытается сделать "reverse → apply" через старый режим (по умолчанию ББ 60), что портит уже правильные хранимые размеры. Для 2-режимных сеток («На навесах», «Оконная на метал.») старые JSON содержат default `AnwisSizeMode = 0` (ББ60) — их необходимо нормализовать к `AnwisSizeMode.Габаритный` при загрузке.

**Решение:** Всегда использовать `SetAnwisModeQuiet()` при загрузке/клонировании/инициализации и нормализовать режимы в `LoadFromOrderData`.

---

### 3. Сохранение CalculatedValue и Total в JSON (КРИТИЧНО)

**Где:** `OrderItem.Dto.cs`, `OrderStorageService.cs`.

**Что было:** Раньше `CalculatedValue` и `Total` сохранялись в JSON. Это приводило к рассинхронизации при изменении цен или формул.

**Решение (v3.22.0):** Эти поля убраны из DTO и всегда пересчитываются при загрузке.

**Правило:** Никогда не сохранять derived-поля (CalculatedValue, Total) в JSON.

---

### 4. Цены и миграции (КРИТИЧНО)

**Где:** `PriceService.cs` — `ApplyMigrations`.

**Что может случиться:**
- `RemoveAll` вместо `prices = prices.Where(...).ToList()` — иначе локальная переменная перепривязывается и изменения теряются.
- Добавление новых товаров в `DefaultPrices` без `ApplyMigrations` — старые пользователи не увидят новый товар.

**Правило:** При добавлении нового товара добавить его и в `DefaultPrices`, и в `ApplyMigrations` (Migration 4).

---

### 5. Автообновление: имена файлов, версии и UX-flow (КРИТИЧНО)

**Где:** `UpdateService.cs`, `WatchdogService.cs`, `releases.json`, `DialogService.cs`.

**Что может сломаться:**
- Имя ZIP в `releases.json` не совпадает с фактическим именем файла в GitHub Release.
- Версия в `.csproj` не совпадает с версией в `releases.json`.
- Изменение имени `ExeFileName` в `WatchdogService` без обновления `build.bat`.
- `GetAvailableUpdate` возвращает `Releases[0]` без проверки, что он соответствует `manifest.Latest` — предполагается newest-first ordering (см. `UpdateServiceTests.GetAvailableUpdate_LatestGreaterThanCurrent_ReturnsRelease`).

**Правило:**
- Версия = единственный источник правды в `.csproj` (`<Version>X.Y.Z</Version>`).
- `releases.json` должен быть синхронизирован вручную (или через скрипт).
- Имя asset'а: `ARC-Frame-X.Y.Z-full.zip`.
- `update-log.json` должен содержать записи для всех версий, иначе changelog в диалоге будет пуст.

**Изменения update notification rework:**
- `CheckOnStartupAsync` теперь показывает **диалог** автоматически (вместо toast).
- `RunUpdateFlowAsync` — общий метод с флагом `isAutomatic` для различения авто/ручной проверки.
- Ошибки при `isAutomatic=true` показываются через `ToastService.Error`, не `MessageBox` (не блокируют UI).
- TitleBar-полоска прогресса заменила `DownloadProgressPanel` в ActionBar.
- **HttpClient DI (unreleased):** `FetchManifestAsync` и `DownloadWithProgressAsync` принимают `HttpClient? httpClient = null`. Паттерн `ownsClient` (`var ownsClient = httpClient == null;`) предотвращает `Dispose` инжектированного клиента. Production-настройки (timeout, User-Agent) применяются только к самоуправляемому клиенту.
- **Zero-byte download fix (unreleased):** если `Content-Length` отсутствует или равен 0, прогресс теперь корректно отчитывается как 100% по завершении. Ранее полоска зависала на 0%, потому что `while ((read = await stream.ReadAsync(buffer)) > 0)` не выполнялся ни разу, а финальный `Report(100)` не вызывался.

---

### 6. Печать КП: HTML-инъекция

**Где:** `PrintService.cs` — `FillTemplate`.

**Что может случиться:** Если клиент введёт `<`, `>`, `&` в имя/адрес/примечания, HTML сломается.

**Решение:** Все строковые поля проходят через `EscapeHtml` перед вставкой в шаблон.

**Правило:** При добавлении нового поля в КП обязательно обернуть в `EscapeHtml()`.

---

### 7. Тема и замороженные кисти

**Где:** `ThemeService.cs`.

**Что было:** Frozen brush внутри Style/ControlTemplate нельзя анимировать — краш при переключении темы.

**Решение:** Кисти пересоздаются, а не модифицируются. Frozen кисти заменяются на новые.

---

### 8. Single-file publish и версия

**Где:** `UpdateService.cs` — `TryResolveCurrentVersion`.

**Что было:** `Assembly.GetName().Version` возвращает `null` в single-file publish.

**Решение (v3.34.5):** Многослойный fallback:
1. `AssemblyInformationalVersionAttribute` (лучший источник).
2. `AssemblyFileVersionAttribute` (fallback).
3. `Assembly.GetName().Version` (legacy fallback).

---

### 9. Пути к данным (%AppData% vs BaseDirectory)

**Где:** `AppSettingsService.cs`, `PriceService.cs`, `OrderStorageService.cs`.

**Что было:** Данные хранились рядом с .exe и терялись при обновлении.

**Решение (v3.28+):** Все данные в `%AppData%\MosquitoNetCalculator\`.

**Правило:** Никогда не хранить пользовательские данные в `AppDomain.CurrentDomain.BaseDirectory`.

---

### 10. Undo/Redo и события

**Где:** `UndoRedoService.cs`, `CalculationViewModel.cs`.

**Что может случиться:** При Undo/Redo старые OrderItem остаются подписанными на события и вызывают лишние пересчёты.

**Решение:** `UnsubscribeAll` перед `RestoreFromSnapshot` и `LoadFromOrderData`.

---

### 11. InstallationSurcharge: расхождение комментария и кода

**Где:** `OrderItem.Installation.cs` — свойство `InstallationSurcharge`.

**Что может случиться:** XML-комментарий говорит "Default 0 ₽", но фактическое значение в коде `_installationSurcharge = 500`. AI или программист может прочитать комментарий и принять неверное решение.

**Фактическое поведение:**
- `_installationDeduction = 500` (режим 1 — без монтажа).
- `_installationSurcharge = 500` (режим 2 — в конструкцию).
- Тесты подтверждают 500 для обоих режимов.

**Статус:** Комментарий исправлен — теперь соответствует коду (`Default 500 ₽`). Эта грабля оставлена в документации как пример: XML-комментарии могут устареть и ввести AI в заблуждение. Код и тесты — источник правды.

---

### 12. Монтаж с Quantity > 1: deduction умножается на Q (per piece, не flat fee) (КРИТИЧНО)

**Где:** `OrderItem.Installation.cs` — свойство `TotalWithDeduction`.

**Что было:** При выборе «Без монтажа» или «В конструкцию» в строке с `Quantity > 1`
программа вычитала установленный вычет **только один раз** (`Total − 500`), как будто
пользователь отказался от одного монтажа. На самом деле он отказался от N монтажей —
по одному на каждую штуку. Это занижало скидку для bulk-строк.

**Пример бага (исправлен):**
- Anwis ББ 60 Профипласт 1000×1000 мм × 3 шт. × 1800 руб/м², режим «В конструкцию» (вычет 500).
- Pre-fix: `Total − 500 = 5400 − 500 = 4900` ₽ (вычли один раз).
- Post-fix: `Total − 500×3 = 5400 − 1500 = 3900` ₽ (вычли за каждую штуку).

**Решение:**
```csharp
public double TotalWithDeduction
{
    get
    {
        if (!IsInstallationApplicable) return Total;
        return _installationMode switch
        {
            1 => Math.Round(Math.Max(0, Total - InstallationDeduction * Quantity), 2),
            2 => Math.Round(Math.Max(0, Total - InstallationSurcharge * Quantity), 2),
            _ => Total
        };
    }
}
```

**Правило:** В режимах 1/2 deduction указывается в UI как **per-piece** (`руб./шт.`) и
применяется один раз на каждую единицу товара. `TotalWithDeduction = Total − PerPieceFee × Quantity`.
Backward-compat для Q=1: результат идентичен pre-fix формуле.
JSON-схема не меняется — `InstallationDeduction`/`InstallationSurcharge` остаются
per-unit полями в DTO, старые сохранённые заказы продолжают работать.

**UI-сигнал:** `InstallationToolTip` для режимов 1/2 явно показывает `руб./шт. × Кол-во`,
чтобы пользователь видел, что введённая сумма применяется за каждую штуку, а не один раз.

**Тесты:** `OrderItemTests.TotalWithDeduction_Mode{1,2}_Quantity3_SubtractsPerPiece*`,
`TotalWithDeduction_Mode2_QuantityScaling_IsLinearWithQ` (теория Q∈{1,2,5}).

**Кейс:** `CALCULATION_TEST_CASES.md#Case 16` (16/16b/16c).

---

### 13. Автоширина колонки «Цена» в DataGrid: «LostFocus» обрезает видимый текст при наборе (СРЕДНИЙ/ВЫСОКИЙ)

**Где:** `MosquitoNetCalculator/Controls/OrderItemsControl.xaml` (line 243, Цена column),
`MosquitoNetCalculator/Controls/PricesControl.xaml` (line 32, «Цена, руб.» column).

**Что было:** Колонка с `Width="Auto"` и `UpdateSourceTrigger="LostFocus"` рекомпьютит ширину
по старому отформатированному `Price` (напр. «5 000,00»), потому что `Price` обновляется только
при потере фокуса. Пользователь печатает 15000 — видит только 5000, потому что редактирующий
TextBox обрезан до ширины старого display-значения. Проблема не воспроизводилась на колонках
«Ширина», «Высота», «Кол-во» — там используется `UpdateSourceTrigger="PropertyChanged"`, и
`Width="Auto"` успевает подстроиться под набор.

**Пример бага:**
- «Расчёт» — добавить товар, кликнуть в ячейку «Цена», набрать 15000 — ячейка показывает только
  5000 при наборе (после потери фокуса значение корректно становится 15000, но пользователь не
  может видеть, что набирает).
- «Цены» — то же самое в колонке «Цена, руб.».

**Решение:** `UpdateSourceTrigger` переключён с `LostFocus` на `PropertyChanged` в обеих
колонках. После нажатия клавиши `Price` обновляется мгновенно → `Width="Auto"` пересчитывает
ширину под новый размер текста → редактирующий TextBox больше не обрезается.

**Известный трейд-офф (НЕ подтвердился эмпирически):** исходная формулировка грабли
утверждала, что при наборе «15000,» `MoneyFormatService.TryParse` возвращает `false`, `Price`
временно становится 0 → flash «0,00». Эмпирическая проверка на .NET проекта показала обратное:
`double.TryParse("15000,", NumberStyles.Any, RuNumberFormat)` возвращает `(true, 15000.0)`.
Современный .NET принимает trailing-запятую как нулевую дробную часть для целых. Реальный UX при
наборе «15000» в ячейке «Цена»: `1 → 15 → 150 → 1500 → 15000 → 15000` — без вспышки «0,00».

**Актуальный контракт trailing-запятой ЗАФИКСИРОВАН** в `MoneyFormatServiceTests`:
- `TryParse_TrailingComma_DocumentsActualContract_FromGOTCHAS13` — последовательность 15000 → 15000, → 15000,5 → 15000,50 → 15000.5.
- `TryParse_TrailingComma_OnWholeNumber_AbsorbsAsInteger` — 3 успешных кейса (15000,, 1,, 15000, ).
- `TryParse_MalformedCommaVariants_ReturnFalse_AndZero` — 5 инвалидных кейсов (15000,, , 15000.5,, 15000,5,, 15000,.5).

Если будущий рефакторинг `MoneyFormatService.TryParse` снимет trailing-junk tolerance
ИЛИ изменит `NumberStyles` / `RuNumberFormat`, эти тесты сломаются и потребуют явного обновления,
тем самым сохраняя видимость актуального контракта в коде.

**Правило:** для редактируемых колонок DataGrid, использующих `Width="Auto"`, ВСЕГДА
применять `UpdateSourceTrigger="PropertyChanged"`. `LostFocus` корректно работает только для
read-only display.

**Locale-инвариант:** `MoneyFormatService` жёстко использует `ru-RU` (decimal sep = ",",
group sep = " ", decimal digits = 2). Если кто-то сменит локаль на en-US (decimal sep = "."),
trade-off trailing-запятой исчезнет (потому что "15000," в en-US разбирается как 15000), но
НЕ обновит этот gotcha → рассогласование с фактическим поведением.

**Тесты:** `MosquitoNetCalculator.Tests.DataGridBindingsTests`:
- `Расчёт_Цена_UsesPropertyChanged_So_AutoWidthTracksTyping` — прямая регрессия бага.
- `Цены_Цена_UsesPropertyChanged_So_AutoWidthTracksTyping` — то же для tab «Цены».
- `Расчёт_Ширина_/Высота_/Колво_StillUsesPropertyChanged` — guardrails на соседние колонки
  (чтобы фикс не сломал паттерн).
- + `MoneyFormatServiceTests.TryParse_TrailingComma_*` — фиксация trailing-comma контракта.

---

### 14. DataGridTextColumn SelectAll race: «Dispatcher.BeginInvoke» проигрывает первому нажатию клавиши (СРЕДНИЙ)

**Где:** `MosquitoNetCalculator/Controls/OrderItemsControl.xaml.cs` — метод `SelectAll_OnFocus`;
XAML — все редактируемые колонки `Ширина`, `Высота`, `Кол-во`, `Цена` в `OrderItemsControl.xaml`.

**Симптом бага:**
1. Пользователь добавил Anvis ББ 60 с малым raw (например H=100 мм) → после формулы `stored = max(0, 100−30) = 70 мм`, или `30` при H=60.
2. Пользователь кликает в ячейку «Ширина» / «Высота», видит курсор в позиции клика (WPF по умолчанию
   не делает select-all на вход в edit-режим).
3. Набирает `1200`.
4. Получает `701200`, `301200`, `31200` и т.д. — **текст дописан, не заменён**.

**Корень:** `SelectAll_OnFocus` был реализован с отложенным `Dispatcher.BeginInvoke`:
```csharp
if (sender is TextBox tb)
    tb.Dispatcher.BeginInvoke(() => tb.SelectAll());   // ← deferred
```
`BeginInvoke` помещает SelectAll в очередь dispatcher'а после обработки текущего сообщения.
Между моментом, когда клик установил позицию курсора, и моментом, когда `SelectAll` запустился,
пользователь успевает нажать клавишу → символ вставляется в позицию курсора, не заменяя
выделение (потому что выделения ещё нет).

**Решение:** убрать `BeginInvoke` — делать SelectAll синхронно в GotFocus:
```csharp
if (sender is TextBox tb)
    tb.SelectAll();   // ← synchronous, runs in same dispatch frame as GotFocus
```
GotFocus прибывает после `PreviewMouseLeftButtonDown` (который уже позиционировал курсор)
в том же диспетчерском цикле, поэтому синхронный `SelectAll` переопределяет положение курсора
и выделяет весь текст. Любое последующее нажатие → символ заменяет выделение → результат: `1200` ✓.

**Тонкости:**
- Touch (тап вместо клика): ведёт себя идентично — `PreviewMouseLeftButtonDown` + `GotFocus` идут
  той же дорогой, `SelectAll` срабатывает до первого ввода.
- Клавиатурная навигация (Tab/F2 → ячейка): TextBox получает фокус без клика → GotFocus arrives
  до любого ввода → SelectAll выделяет всё → первый keystroke заменяет.

**Не нужно:** изощрённый шаблон с `PreviewMouseLeftButtonDown` + `e.Handled = true; Focus(); SelectAll()`
— для задачи «click into cell → typing replaces» это overkill. Синхронный SelectAll в GotFocus
достаточен для всех путей ввода в проекте.

**Регрессионный тест:** см. `MosquitoNetCalculator.Tests.DataGridBindingsTests`
(паттерн «SelectAll_OnFocus_Синхронный» — следит, что обработчик не вернёт `BeginInvoke`
в будущих рефакторингах).

**Правило для будущих колонок:** если редактируемая ячейка показывает derived/stored значение,
которое пользователь хочет полностью заменить, **ВСЕГДА** использовать синхронный SelectAll
в `GotFocus`. Никогда не оборачивать в `Dispatcher.BeginInvoke` / `Dispatcher.InvokeAsync`.

---

---

### 15. PropertyChanged на Ширине/Высоте: формула ББ60 перехватывает значение на каждом нажатии (СРЕДНИЙ)

**Где:** `MosquitoNetCalculator/Controls/OrderItemsControl.xaml` — колонки Ширина и Высота.

**Симптом:**
1. У Anwis в режиме ББ60 высота = 30 мм (формула `max(0, raw−30)` при raw=60).
2. Пользователь кликает в ячейку «Высота» — видит «30».
3. Набирает «1» → `PropertyChanged` срабатывает → `ВысотаВвод` setter: `ОтВвода(W, 1, ББ60)` → `ApplyCalcHeight(1, ББ60) = max(0, 1−30) = 0` → stored=0 → reverse=30. Ячейка обновляется до «30».
4. Набирает «2» → дописывается к «30» → «302». И так далее.
5. Итог: вместо «1200» получается «301200».

**Корень:** `UpdateSourceTrigger=PropertyChanged` заставляет формулу срабатывать на КАЖДОМ нажатии клавиши. Формула `max(0, raw−30)` создаёт разрыв на 30: любое raw<30 → stored=0 → reverse=30 → дисплей возвращается к 30. Следующий символ дописывается к тому, что показывает ячейка.

**Решение:** переключить Ширину и Высоту на `UpdateSourceTrigger=LostFocus`. Формула применяется один раз, когда пользователь покидает ячейку (клик в другую ячейку, Enter, Tab). Во время набора — никакого вмешательства формулы.

**Трейдофф:** `Width="Auto"` больше не отслеживает набор посимвольно для этих двух колонок (но для 3-4 значных размеров это некритично). Цена и Кол-во сохраняют `PropertyChanged` — для них формула не создаёт разрыва.

**Тесты:** `DataGridBindingsTests.Расчёт_Ширина_UsesLostFocus_ToPreventMidTypingClamp` + `Расчёт_Высота_UsesLostFocus_ToPreventMidTypingClamp`.

**Правило:** `PropertyChanged` допустим только для колонок, где setter НЕ создаёт разрыва в отображении (нет `max(0, x−N)` или аналогичной логики). Если setter может изменить отображаемое значение непредсказуемо для пользователя — используй `LostFocus`.

---

### 16. Per-linear-meter products: legacy JSON contains DTO defaults that break v3.47.0 formula (ВЫСОКИЙ)

**Где:** `CalculationViewModel.LoadFromOrderData` (~line 290), apply
после конструктора OrderItem. Связано с: `OrderItem.Installation.cs::TotalWithDeduction`,
`OrderItem.Dto.cs::InstallationDeduction / InstallationSurcharge / InstallationAdjustment`.

**Что может случиться:** При добавлении нового товара в
`InstallationApplicableProducts` (в т.ч. making it per-linear-meter) старые
заказы, сохранённые до этого момента, содержат только DTO defaults
(`mode=0, ded=-500, sur=-500, adj=0`) потому что для них товар был
**не** installation-aware. v3.47.0+ формула итого для per-linear-meter:
`Total + value × InstallationLinearMeters × Quantity` (₽/м.п.; с v3.48.2 метры = ДЛИНА изделия — большая сторона, не периметр)

С legacy defaults:
- `Max(0, 1075 + (-500)×3×1) = Max(0, −425) = 0` — режим X или B показывает 0.

**Пример бага (исправлен в v3.47.3):** Отлив 1000×500 в заказе,
сохранённом до v3.47.0, после upgrade → открыть заказ → выбрать X или B →
сумма показывает «0 ₽» вместо реальной.

**Решение:** В `LoadFromOrderData` — для каждого per-linear-meter товара
(`Отлив`, `Козырёк`) — расширить блок миграции строже:

```csharp
bool isLegacyLoad =
    item.InstallationMode == 0 &&
    Math.Abs(item.InstallationAdjustment) < 0.01 &&
    Math.Abs(item.InstallationDeduction + 500) < 0.01 &&
    Math.Abs(item.InstallationSurcharge + 500) < 0.01;
if (isLegacyLoad)
{
    item.InstallationMode = 1;
    item.InstallationDeduction = OrderItem.GetDefaultInstallationDeduction(item.Name);
    item.InstallationSurcharge = OrderItem.GetDefaultInstallationSurcharge(item.Name);
    item.InstallationAdjustment = OrderItem.GetDefaultInstallationAdjustment(item.Name);
}
```

Дополнительно — v3.46.1 sign-flip migration (в том же `LoadFromOrderData`,
~line 268) исключает per-linear-meter продукты:
```csharp
InstallationSurcharge = (od.InstallationSurcharge > 0 && od.InstallationMode != 0)
    && od.Name != "Отлив" && od.Name != "Козырёк"   // v3.47.0+: positive convention, no flip
    ? -od.InstallationSurcharge
    : od.InstallationSurcharge,
```

**Правило (важно при следующем расширении):** При добавлении нового good
на per-linear-meter ставку в v3.x+ **обязательно**:
1. Добавить его **в одном месте** — `ProductCatalog.PerLinearMeterProducts` (HashSet) +
   `ProductCatalog.InstallationApplicableProducts`. Это single source of truth — все остальные
   проверки (sign-flip exclusion, isLegacyLoad, IsInstallationDefaultNoInstallation,
   OrderItem.IsInstallationPerLinearMeter) автоматически подхватывают новое имя.
2. Определить per-linear-meter defaults в
   `OrderItem.GetDefaultInstallation{Deduction,Surcharge,Adjustment}`
   (плюс добавить записи в `DefaultInstallation{Deductions,Adjustments,Surcharges}`
   Dictionary'и для нового имени, иначе fallback).
3. Добавить регрессионные тесты на legacy JSON + v3.x+ JSON round-trip
   (Theory с параметрами ±500 для обеих convention, sign-flip exclusion case,
   ProductCatalog.IsPerLinearMeter consistency test).
4. Запустить `agents/scripts/what-to-update.ps1` и обновить `SYMBOL_INDEX.md` / `MODULES.md` /
   `DECISIONS.md` если product name появился в новых местах.

Без шагов 1–3 эта грабля повторится при следующем per-linear-meter product.

**Тесты:** `CalculationViewModelTests.LoadFromOrderData_Otliv_LegacyDefaults_*`,
`LoadFromOrderData_Kozyrek_LegacyDefaults_*`,
`LoadFromOrderData_LegacyOtlivKozyrek_TotalWithDeduction_NonZero_InAllThreeModes`,
`LoadFromOrderData_Otliv_NewV347Order_NotAffectedByMigration`,
`LoadFromOrderData_Otliv_CustomDeduction_NotOverridden`.

---

### 17. Поле «Сумма» в переключателе монтажа: знак нельзя терять на нулевом значении (СРЕДНИЙ)

**Где:** `MosquitoNetCalculator/MainWindow.Items.cs` — контекстное меню монтажа, обработчики `chkSign` и `CommitDeductionIfPending`.

**Симптом:** при нулевой сумме пользователь нажимает «−», но обновление поля тут же возвращает переключатель в «+», потому что математический ноль не имеет знака. Кроме того, явно введённое `-500` раньше игнорировалось проверкой `absVal >= 0`.

**Контракт UI:**
- «+» означает положительную корректировку (добавить к итогу);
- «−» означает отрицательную корректировку (вычесть из итога);
- при сумме `0` выбранный знак сохраняется, чтобы пользователь мог выбрать «−» до ввода числа;
- явно введённый минус имеет приоритет над состоянием переключателя;
- нечисловые и бесконечные значения не записываются в модель.

Модель и формула `TotalWithDeduction` не менялись: исправлено только преобразование ввода popup в signed amount. Регрессии покрыты `OrderItemTests.NormalizeInstallationAmount_PreservesSignedInput`, `NormalizeInstallationAmount_RejectsNonFiniteValues` и `ShouldRefreshInstallationSign_OnlyForMeaningfulAmount`.

---

### 18. Импост: производный флаг, сумма от ширины, дверная сетка исключена (СРЕДНИЙ)

**Где:** `MosquitoNetCalculator/Models/OrderItem.cs` (`HasImpost`, `ImpostLinearMeters`), `OrderItem.Calculations.cs` (`Recalculate`), `ProductCatalog.cs` (`ImpostApplicableProducts`).

**Симптом:** импост — **авто-надбавка** для оконных сеток (Anwis, На навесах, Оконная на метал. крепл.) при ширине >= 500 мм или высоте >= 1500 мм (по **РАСЧЁТНЫМ** размерам — тем же, что идут в площадь/цену/КП; владелец, 2026-08-24: «программа должна считать расчётный размер»).

**Критические правила:**
- `HasImpost` — **производное** свойство из `Name + Width + Height` (расчётные: для Anwis — после коррекции режима ББ60/ББ70/Проём; для остальных = введённым), **НЕ сериализуется** → убрать импост нельзя; при загрузке заказа пересчитывается сам.
- **Сумма импоста = `200 ₽/м.п. × (расчётная ширина/1000) × Кол-во`** — **всегда от ширины**, независимо от того, какой критерий сработал. Пример: Anwis ББ60, ввод 500×1500 (расчёт 502×1470) → надбавка 100,40 ₽; ввод 430×1510 (расчёт 432×1480) → импоста НЕТ (высота расчёта 1480 < 1500).
- **Смена режима сетки (AnwisSizeMode) обязана пересчитывать импост**: расчётная ширина меняется с режимом (ввод 600: ББ60 → 602, ББ70 → 598), сеттер `AnwisSizeMode` → `Recalculate()`. Регрессия: `OrderItemTests.AnwisSizeMode_Change_RecalculatesImpostSurcharge`.
- **Дверная сетка полностью исключена** из системы импоста (`ImpostApplicableProducts` не содержит её).
- Импост добавляется к `Total` в `Recalculate()`, поэтому затрагивает `TotalWithDeduction`, КП и итоги (текст «На завод» удалён в v3.54).
- Критерий и сумма — единые статические хелперы `OrderItem.ImpostApplies` / `ImpostSurchargeFor`: их использует И строка, И превью быстрого добавления (`QuickAddControl.UpdateQuickPreview` считает расчётные размеры через `AnwisSize.ОтВвода(...)` с выбранным режимом и печатает «… + Импост N ₽ = …»). Превью и добавленная строка всегда дают одну сумму; не дублируй формулу.
- В `DisplayName` добавляется суффикс `(Импост)` — печатные суффиксы обязательны в КП и PDF (`PrintPipelineSuffixTests`).

**Правило на будущее:** при добавлении нового товара-сетки решить, должен ли он участвовать в импосте, и добавить/не добавлять его в `ProductCatalog.ImpostApplicableProducts`. Регрессии покрыты `OrderItemTests.Impost*` / `HasImpost_*` / `Total_*Impost*`.

### 19. DynamicResource в Binding.Converter — краш только в рантайме (СРЕДНИЙ/ВЫСОКИЙ)

**Где:** любой XAML-шаблон с `{Binding Converter=...}`. Выявлено на заголовках колонок DataGrid
(`Themes/DataGridStyles.xaml`); рабочий фикс — `Converters/UppercaseHeaderTemplate.cs`
+ вызовы `UppercaseHeaderTemplate.Apply(grid)` в конструкторах
`OrderItemsControl` / `OrdersHistoryControl` / `PricesControl`.

**Что может случиться:** `{Binding Converter={DynamicResource SomeConverter}}` компилируется
без ошибок, но падает при построении шаблона ячейки/элемента:
`DynamicResourceExtension невозможно задать в свойстве Converter типа Binding`
(NotSupportedException из MarkupExtension). `Converter` — обычное CLR-свойство `Binding`,
НЕ DependencyProperty, поэтому DynamicResource там недопустим.

**Коварство:** компилятор XAML пропускает это — ошибка видна только в рантайме, обычно на
первом рендере грида, с непонятным стеком в `MeasureOverride`/`ApplyTemplate`. Тесты,
парсящие сырой XAML, тоже не ловят: пока шаблон реально не применён к элементу дерева,
ничего не падает.

**Решение (любой из вариантов):**
- `StaticResource` — если конвертер гарантированно загружен до словаря с шаблоном
  (см. порядок MergedDictionaries в App.xaml);
- назначение шаблона/конвертера из code-behind (`FrameworkElementFactory` +
  `new Binding { Converter = new ... }` — так сделан `UppercaseHeaderTemplate`);
- конвертер как ресурс в App.xaml + XAML-ссылка там, где возможен статический поиск.

**Правило:** В XAML `{Binding Converter={DynamicResource ...}}` запрещён. Если конвертер
должен приходить из темы — строй шаблон в коде или используй StaticResource с проверкой
порядка словарей.

**Тесты:** `MosquitoNetCalculator.Tests.Converters.UppercaseHeaderTemplateTests`
(STA-паттерн `RunOnStaThread`): фиксирует, что все колонки получают общий шаблон,
а строки `Header` остаются точными («Ширина»/«Высота» — их сравнивает `BeginningEdit`,
блокировка ячеек).

---

### 20. Вшитый шрифт: абсолютный pack-URI со «#» молча даёт системный фолбэк (СРЕДНИЙ)

**Где:** `Themes/Tokens.Typography.xaml` (токен `Font.Text`), `Services/AppFontService.cs`.
Выявлено при переходе на вшитый Inter (v3.53.0).

**Что может случиться:** шрифт лежит в сборке как `<Resource Include="Resources\Fonts\*.ttf" />`,
ресурс реально доступен (`Application.GetResourceStream` возвращает поток), но токен
`FontFamily` в «естественной» форме
`pack://application:,,,/MosquitoNetCalculator;component/Resources/Fonts/#Inter`
НЕ грузится: `Typeface.TryGetGlyphTypeface` отдаёт `Segoe UI`. Ошибки нет — просто
фолбэк на системный шрифт, то есть приложение выглядит почти так же, и подмена
остаётся незамеченной.

**Причина:** в абсолютном pack-URI символ `#` разбирается как URI-фрагмент, а не как
разделитель «папка → имя семейства» (то же значение играет роль fragment'а пакового URI).

**Замер (тест `TypographyTests`, воспроизводимо):**
```
  только pack-URI            → [не загрузился]
  pack-URI + фолбэки        → [Segoe UI]        // тихая подмена
  ctor(base, "./#Inter")   → [Inter]           // рабочая форма
```

**Решение (v3.53.0):** токен `Font.Text` в XAML объявляет только фолбэк
(`Inter, Segoe UI, Tahoma`), а вшитый Inter ставится кодом в `App.OnStartup` и в
тестовом `TestAppThemes`:
```csharp
new FontFamily(new Uri("pack://application:,,,/MosquitoNetCalculator;component/Resources/Fonts/"),
               "./#Inter");
```

**Правило:** значение подменяется в рантайме — значит, `Font.*` потребляется ТОЛЬКО
через `DynamicResource`; `StaticResource` зафиксирует фолбэк при разборе словаря.
Сторожит `DesignTokenGuardTests.FontTokens_AreConsumedViaDynamicResource`, а сам факт
загрузки Inter (а не фолбэка) — `TypographyTests.InterFont_IsActuallyBundled_NotSilentFallback`.

### 21. Одно `Application` на процесс + параллельные коллекции xUnit = «ресурс не найден» (СРЕДНИЙ)

**Где:** `MosquitoNetCalculator.Tests/Helpers/TestAppThemes.cs` (bootstrap тем для тестов).
Выявлено при добавлении новых тест-классов в v3.53.0.

**Что случилось:** прогнали 2345 тестов — 2345 pass. Добавили новый STA-класс
(`Design/MotionTests`), который тоже поднимает приложение с темами, — и полный прогон
стал падать несвязанным тестом: `ResourceReferenceKeyNotFoundException : Ресурс
"ToastBorder" не найден` в `ToastServiceTests` (тот поднимает только STA-поток,
без тем, и полагается на уже существующее приложение).

**Причина:** `Application` в WPF — один на процесс, а xUnit параллелит КЛАССЫ
разных коллекций. Два потока одновременно видели «приложения нет» — и один из них
успевал создать ПУСТОЕ (без словарей тем) приложение. Дальше первый же тест,
искавший ресурс темы, получал исключение; от порядка запуска зависело, падает ли
вся группа. Тот же класс проблемы, что «отравленные» статики WPF (GOTCHAS
о `AppLifecycleTests`), но причина — гонка, а не расхождение слотов.

**Решение (v3.53.0):** (1) весь `TestAppThemes.Ensure()` под процесс-глобальным
`lock` — второй вызов видит готовое приложение и переиспользует его; (2) всякий
новый тест-класс, который поднимает приложение или ищет ресурсы темы, обязан быть
в коллекции `[Collection("WPF_UI")]` (она `DisableParallelization`).

**Правило:** если тест читает `Application.Current` — он либо в `WPF_UI`, либо не
имеет права полагаться на чужой STA-поток.

---

### 22. Неявный стиль `Window` не достаёт до окон-наследников (ВЫСОКИЙ)

**Где:** `Themes/MiscStyles.xaml` (стиль `Window.Shared`) и 13 корневых `<Window>` в проекте.

**Что случилось:** стиль окна был неявным (`<Style TargetType="Window">` без `x:Key`) —
«чтобы один раз задать шрифт, режим рендера текста и округление для всех окон». Тест
проверял, что стиль ЛЕЖИТ В СЛОВАРЕ, и был зелёным. Замер на реальных окнах дал другое:
`AdminPasswordWindow`, `AiAssistantWindow`, `SlopeEconomyDetailsWindow` — `Style=null`,
`Segoe UI` 12px, `TextFormattingMode=Ideal`, `UseLayoutRounding=false`,
`SnapsToDevicePixels=false`. Обещание «12 вторичных окон рисуют текст одинаково» не
выполнялось ни для одного окна.

**Причина:** неявный стиль WPF сопоставляет по ТОЧНОМУ типу, а все окна приложения —
наследники (`MainWindow : Window`, диалоги тоже); стиль был зарегистрирован под
`typeof(Window)`. Проверка на голом `new Window()` даёт ложную уверенность — именно он
стиль получает. Второе следствие: шрифт текста наследуется ОТ ОКНА, поэтому без стиля
вшитый `Inter` до большинства `TextBlock` не доходил вообще (в разметке `Font.Text` не
упоминался ни разу, работали только `FieldLabel`/`SectionLabel`, у которых `FontFamily`
есть в самом стиле) — на одном экране соседствовали `Inter` 11 и `Segoe UI` 12–13.

**Решение (v3.53.0):** стиль именован (`x:Key="Window.Shared"`) и объявлен ЯВНО в
каждом окне (`Style="{DynamicResource Window.Shared}"`), неявный дубль удалён;
14 жёстких семей в разметке (`Segoe UI`, `Consolas`) переведены на токены
`Font.Text`/`Font.Mono`. Тест переписан на два уровня: скан разметки (все 13 корней
обязаны объявить стиль) + рантайм-проверка настоящих окон (`Inter`, размер из
`Type.Body`, `Display`, round/снаппинг).

**Правило:** для базового типа с производными элементами проверять ПРИМЕНЕНИЕ на
реальном объекте, а не наличие ресурса в словаре. Наличие стиля в словаре и его
действие — разные утверждения.

---

### 23. Анимация нулевой длины всё равно завершается — на этом стоит гейт reduced-motion (СРЕДНИЙ)

**Где:** `Helpers/Motion.cs`, системная настройка «отключить анимации»
(`SystemParameters.ClientAreaAnimation`).

**Что случилось:** гейт `Motion.Run(storyboard)` «уважал» настройку — возвращал `false`
и НЕ запускал анимацию. В продакшене он не вызывался ни разу (все 34 места брали из
`Motion` только длительности), то есть обещание жило в комментарии, а тест проверял
мёртвый хелпер. При этом наивная «починка» сломала бы интерфейс: очистка висит на
`Completed` — убрать тост (`ToastService.ScheduleToastRemoval`), свернуть оверлей
(`OverlayManager.CloseAll/CloseSingle`), спрятать кнопку (`AiAssistantControl`),
закрыть панель режимов (`QuickAddControl.AnwisMode`), свернуть бар обновления
(`ProgressBarUpdateAnimator`). Пропущенная анимация = тост не исчезает, оверлей не
закрывается, карточка остаётся с `Opacity=0` (пре-ролл в `MainWindow.Animations`).

**Факт (замер):** анимация нулевой длины доходит до конечного значения И вызывает
`Completed` — и для `BeginAnimation`, и для `Storyboard`. Замер закреплён тестом
`MotionTests.InstantAnimation_StillCompletes`: это инвариант, а не деталь реализации.

**Решение (v3.53.0):** «мгновенно» вместо «отменено»: токены
(`Motion.Fast/Base/Slow/Emphasized`) возвращают `TimeSpan.Zero`, а `Motion.Run`
проигрывает Storyboard со сжатым временем (`SetSpeedRatio` ×1000) — конечное состояние
применяется, `Completed` срабатывает. Смена темы тоже перестаёт анимироваться. Стражи:
`NoCode_StartsStoryboardsOutsideOfMotion` (единственная точка запуска) и условная
проверка «токены = 0, когда анимации выключены».

**Что НЕ покрыто (честно):** анимации, которые стартуют из XAML-триггеров
(hover/pressed в стилях контролов), — их запускает WPF, а не код; при выключенных
анимациях они остаются. Записано и в спецификации, а не умолчано.**Правило:** если на `Completed` висит не косметика, а состояние (свернуть, удалить,
снять подписку) — анимацию нельзя отменять, её нужно сжимать.

---

### 24. У Inter ступень 13px «вырождена»: высота чернил прыгает на +22% (СРЕДНИЙ)

**Где:** `Themes/Tokens.Typography.xaml` (шкала размеров), `Type.BodyMd` (удалён в v3.53.0),
всюду, где в разметке жили литералы `FontSize="13"`.

**Что случилось:** после вшивки Inter пользователи стали видеть текст «вытянутым по
высоте» — при том что на кнопках тулбара («Печать КП», «Заказчик», 12px) шрифт
выглядел правильно. Замер тем же WPF (RenderTargetBitmap + подсчёт «чернильного» бокса
по альфа-каналу, текст «Расчёт», режим Display):

```text
размер:        11px   12px   13px   14px   16px
Inter чернила:  8      9     11     11     12
Segoe UI:       8      9      9     10     11
```

**Причина:** у Inter на 13px высота глифов прыгает с 9px на 11px (+22%), пропуская
10px, — и по пропорциям глиф «тяжелеет» (ширина/высота падает с 4.56 до 3.91).
У Segoe UI такой ступеньки нет. «Вытянутость» была видна везде, где текст жил на
13px, — а это базовый размер интерфейса (бывший `Type.BodyMd` = 13, значение по
умолчанию окон) плюс 39 литералов `FontSize="13"` в разметке и 2 в коде.

**Решение (v3.53.0):** ступень 13px исключена из шкалы. `Type.BodyMd` удалён,
базой стал `Type.Body` = 12 (чернилами 12px Inter равен старому Segoe UI 12/13,
а рисунок букв остаётся Inter'овский). Все литералы 13 → 12; дробный 13.5 у
версии в «Обновлениях» → `Type.BodyLg` (14); единственный выживший 13.5 —
`Services/FlowDocumentBuilder` (печатный слой, пункты для QuestPDF, не интерфейс).
Подводный камень второго захода: первая миграция покрыла только атрибутную форму
`FontSize="13"`, а **сеттерная** `<Setter Property="FontSize" Value="13"/>` осталась
в 12 местах — DataGrid (та самая «гигантская» таблица позиций), все поля ввода
(TextBox/ComboBox/DatePicker/CheckBox/RadioButton), контекстное меню, вкладки —
то есть на всём, что не задаёт размер явно. Страж ловил только атрибутную форму.
Теперь стерж проверяет ОБЕ формы (`FontSize="13"` и `Value="13"`) по всем XAML
плюс `FontSize = 13` в C#; бюджеты ратчета понижены (обнулены) по 9 файлам.
Страж: `TypographyTests.TypeScale_ExcludesDegenerateThirteenPixelStep` + шкала
монотонна и без дробных ступеней.

**Правило:** при смене шрифта интерфейса перемеряй фактическую высоту чернил по всей
шкале размеров, а не доверяй номинальным px: у каждого шрифта свои «вырожденные»
ступени, и номинал их не показывает.

---

### 25. Плотность таблицы: строку держит элемент управления, а не текст (СРЕДНИЙ)

**Симптом (владелец):** «Проверь плотность таблицы позиций: высота строк и шапки
против 12px текста». В таблице позиций 9 строк занимали 354px по вертикали, и она
выглядела «тяжёлой» рядом с компактной сводкой ИТОГО.

**Причина — три независимые ошибки, которые складывались:**

| элемент | было | нужно контенту | «воздух» |
|---------|------|----------------|----------|
| шапка колонок | 36 | 12,6 (подпись **10,5px**) | 23,4 (65%) |
| строка данных | 32 | 14,4 (текст 12px) | 17,6 (55%) |
| строка с суммой монтажа | 39,2 | 26 (кнопка) + 13 (подпись) | — |

1. **Пола не было — было произвольное число.** `MinRowHeight` = 32 при строке
   текста 14,4px: 55% строки — пустота. При этом строку держал НЕ текст, а элементы
   управления: включаемый тумблер (20px) и кнопка «Вкл» в клетке «Монтаж» — она
   была 26px, поэтому строку нельзя было сжать ниже 27px, даже если текст
   уменьшить. Плотность в таблице данных задаётся самым высоким элементом в
   клетке, а не типографикой.
2. **Иерархия была перевёрнута.** `ColumnHeaderHeight` = 36 — шапка ВЫШЕ строк
   данных (32) и несёт при этом самую мелкую подпись (10,5px, ниже собственного
   пола шкалы 11px). Самая «жирная» полоса — при самом мелком тексте.
3. **Ритм ломался суммой монтажа.** v3.48.3 поставил сумму за метр подписью ПОД
   бейджем — высота клетки 26+13 = 39px против 21px у остальных: одна строка из
   пяти заметно выбивалась. В компактной шкале это стало бы 33 против 26 при
   разнице всего 7px — тем заметнее.

**Решение (v3.53.1):** всё в `Themes/DataGridStyles.xaml` + клетка «Монтаж»:
`MinRowHeight` и `ColumnHeaderHeight` → **26** (симметрия полос: содержимое 21px +
5px воздуха), подпись шапки → `Type.Caption` (11px — и на один дробный литерал
меньше), паддинг шапки 10,6 → 10,4, бар «Позиции заказа» 12,7 → 12,5, кнопка
«Вкл» 26 → 20px, а сумма монтажа переехала В СТРОКУ к бейджу
(`StackPanel Orientation="Horizontal"`). Замер после правки: строки 26, шапка 26,
9 строк + шапка + бар = 286px вместо 354px (−19%, +2,6 строки на том же экране).

**Правило:** высоту строки таблицы данных задаёт самый высокий элемент в клетке
(тумблер, кнопка, бейдж), а не размер шрифта. Меняя кнопки в клетках, перемеряй
плотность таблицы: строка молча вырастет. И шапка таблицы не должна быть выше её
строк — иначе самая заметная полоса несёт самый мелкий текст.

Страж — `Design/GridDensityTests` (открывает реальную таблицу вне экрана):
пустота вокруг строки текста ≤ 12px, шапка не выше строк, ритм не ломается суммой
монтажа.

---

### 26. Дробный и вне-шкальный размер шрифта «вытягивает» текст (СРЕДНИЙ)

**Симптом (владелец):** «Вот здесь тоже шрифт вытянутый по высоте» — меню печати
в попапе каретки «Печать КП» (три пункта).

**Причина (замирена, не догадка):** `PrintMenuItem` в `ActionBarControl.xaml`
задавал `FontSize="12.5"` — и это рисуется КАК 13, то есть на ступень выше
задуманного. При `TextFormattingMode=Display` и 100% DPI растеризатор квантует
размер в целую ступень, поэтому дробный размер никогда не даёт «чуть-чуть
больше» — он молча поднимает текст на следующую ступень. Замер
(RenderTargetBitmap, вшитый Inter, строка «Печать без предпросмотра»):

| задано | 10 · 10.5 · 11 | 11.5 · 12 | 12.5 · 13 | 13.5 · 14 | 15 | 16 |
|---|---|---|---|---|---|---|
| высота чернил | 10px | 12px | **14px** | 14px | 14px | 15px |
| ширина чернил | 145px | 159px | **177px** | 188px | 201px | 214px |

То есть автор писал 12.5 в надежде «между Body (12) и BodyLg (14)», а получал 13:
чернила на 17% выше и на 11% шире соседнего 12px-текста — ровно то, что владелец
назвал «вытянутым» и «огромным». Тот же механизм объясняет и прошлую жалобу на
13px (GOTCHAS §24): 13-я ступень даёт скачок чернил с 12 до 14px.

**Масштаб (замер по всему проекту):** 46 дробных вхождений (7.5 · 8.5 · 9.5 ·
10.5 · 11.5 · 12.5 · 13.5 · 14.5) и 64 вне-шкальных целых (8 · 9 · 10 · 15 · 17 ·
22 · 26) в интерфейсе — всего **110 в 29 файлах**. Вне-шкальное целое не даёт
мыла, но ломает иерархию: 10px подписей, 15px «заголовков» и 26px цифр жили рядом
с токенами 11/16/24 и спорили с ними.

**Решение (v3.53.1):** шкала стала обязательной, а не рекомендательной —
`12.5→12`, `11.5→12`, `10.5→11`, `9.5→11`, `10→11`, `14.5→14`, `15→16`, `17→16`,
`22→20`, `26→24`, монограммы бейджей `8→9` (Type.Monogram). Исключение одно и
осознанное — печатный слой `Services/FlowDocumentBuilder.cs`: там пункты QuestPDF,
дробные нужны для точной вёрстки листа и не проходят через экранный рендер.

Стражи: `DesignTokenGuardTests.FontSizes_LiveOnTheScale` (любой размер вне
`9/11/12/14/16/18/20/24/32/42` — сразу ошибка) плюс бюджет
`fractionalFontSizes = 0` (было 46).

**Правило:** размер шрифта в интерфейсе — только целой ступенью шкалы. Нужен
«размер между ступенями» — это повод пересмотреть шкалу для всего продукта, а не
писать половинку в одном месте: половинка не «немного меньше», а именно СЛЕДУЮЩАЯ
ступень, и рядом с обычным текстом видна как разнобой кеглей.

---

### 27. Радиусы мимо шкалы: «почти одинаковые» скругления и правило выбора токена (СРЕДНИЙ)

**Симптом.** Соседние элементы скругляются «чуть-чуть по-разному»: карточка
радиусом 10, её шапка — `10,10,0,0`, а соседняя такая же карточка — 12; бейдж 7px
рядом с бейджем 10px; тумблер 40x20 (r=10) и тумблер 48x26 (r=13) — один компонент
с двумя разными «полувысотами». Глаз читает это как неаккуратность, объяснить
словами трудно — потому что причины разные.

**Причина (замирена по файлам, не на глаз).** После первой миграции радиусов (226 → 113
в восьми плотных файлах) в разметке остались 113 литералов — и они делились на
четыре разных класса дефекта:

| Дефект | Факт |
|---|---|
| Карточки не на токене | 6 карточек-панелей жили на 10, хотя `Radius.Card` = 12: соседи по экрану скруглялись по-разному |
| Шапка ≠ корень | `10,10,0,0` у шапки против 12 у корня карточки — на стыке видна ступенька |
| Семейство без общего правила | бейджи-чипы `ChipBg` — 5 / 7 / 10; тумблеры — 10 / 13; прогресс-бар 34x5 — 2.5; скроллбар 6px — 3 |
| Окна разъехались | 11 модальных окон на 12, два (`AdminPasswordWindow`, `SendToFactoryWindow`) на 14 |

Отдельно: в C# радиусы задавались числами на месте (`new CornerRadius(2)` и
`(12)` в тостах, `(4)` в «Истории обновлений») — разметка уже жила на токенах, а код
оставался единственным местом, где шкала могла разойтись, и стражи его не видели.

**Решение (v3.53.1).** 113 литералов разметки и 5 в коде → 0. Токен выбирался по
правилу «ближайшее значение шкалы, при равном расстоянии — семантика, но не крупнее
родителя»:

| Литералы | Токен | Почему так |
|---|---|---|
| `0` | `Radius.None` (новый, 0) | Прямой угол — решение (плоский actionbar, `WindowChrome`), а не забытый литерал |
| `1.5` · `2.5` · `3` (полосы 3–6px: прогресс, скроллбар, индикаторы) | `Radius.CapsuleSm` (3) | На 5px полосе 2.5 и 3 дают одинаковое покрытие (радиус клампится по меньшей стороне) |
| `10` / `13` (треки тумблеров 40x20 и 48x26) · `8` / `11` (бегунки 16x16 и 22x22) · `9` (радио 18x18) · `7` (точка 6x6) | `Radius.Capsule`/`CapsuleLg` у треков, `Radius.Pill` у квадратов | Радиус капсулы = ровно половина высоты; у КВАДРАТА Pill пиксель-в-пиксель равен ей |
| `4` · `5` (пункты меню, вкладки, элементы строк) | `Radius.Sm` / `Radius.Element` | Попап 8 с паддингом 5 → вложенный пункт 4 (правило вложения) |
| `6` · `7` | `Radius.Control` — поля ввода, `Radius.Md` — кнопки/попапы/панели | Оба 8; разница только в семантике ключа |
| `8` | `Radius.Md` | Панель/попап шире поля ввода: значение сохраняем как есть |
| `10` (карточки) | `Radius.Card` (12) | Приводим к общей карточной дуге (+2px) |
| `10,10,0,0` · `14,14,0,0` | `Radius.CardHeader` | Шапка обязана повторять дугу корня |
| `0,0,10,10` | `Radius.CardFooter` (новый) | Парный к `CardHeader`: раньше токена для подвала не было вовсе |
| `12` / `14` (корни окон) | `Radius.Lg` (12) | Большинство окон уже на 12; два окна съезжают на −2px вместо одиннадцати на +4 |
| `6,0,0,6` · `0,6,6,0` · `0,7,7,0` | `Radius.StripeLeft` / `Radius.StripeRight` (новый) | Сегмент, склеенный с соседом: округлён только внешний край |
| `14,0,0,0` | `Radius.StripeLeft` | Полоса 4px у левой кромки окна |
| `5` · `7` · `10` (бейджи `ChipBg`, счётчики, статус) | `Radius.Capsule` (10) | Бейдж — капсула высотой 18–25px: 10 ≈ полувысота, остальные подтягиваем к тому же виду. Ставить сюда Pill НЕЛЬЗЯ — см. ниже |

**Находка — `Radius.Pill` на широком элементе даёт ЭЛЛИПС, а не капсулу.**
Комментарий к токену гласил «999 больше любой реальной высоты элемента» — как
будто WPF клампит радиус до полусферы. Замер (тот же WPF, RenderTargetBitmap,
96 dpi, сравнение пиксель-в-пиксель и по числу закрашенных пикселей):

| элемент | r = полувысота | r = 999 (Pill) | вердикт |
|---|---|---|---|
| 16x16, 22x22, 18x18, 24x24, 6x6 | круг | **отличий 0 байт** | Pill честен только на квадрате |
| 60x23 (бейдж) | капсула, 1317px | эллипс, +1264 отличия, −63px | Pill ломает бейдж |
| 40x20 (трек тумблера) | капсула, 737px | эллипс, +668 отличий, −69px | Pill ломает тумблер |
| 48x26 (крупный трек) | капсула, 1140px | эллипс, +932 отличия, −104px | Pill ломает тумблер |
| 6x40 (трек скроллбара) | капсула, 240px | сужающиеся концы, +404 отличия, −24px | Pill ломает скроллбар |
| 34x5: r=2.5 против r=3 | закрашено 170/170 одинаково | — | дробная ступень 2.5 не нужна, CapsuleSm (3) её заменяет |

Поэтому в шкале появились капсулы фиксированной высоты (`Radius.CapsuleSm` = 3,
`Radius.Capsule` = 10, `Radius.CapsuleLg` = 13), а `Pill` остался кругам — и это
записано прямо в комментарии токена, чтобы следующий агент не «упростил» капсулу
до Pill.

В коде — `Helpers/Radii` (`Card` / `Control` / `Element` / `Pill`): те же ключи
`Radius.*` через `TryFindResource` с запасным значением (радиус не зависит от темы,
поэтому тост может собраться до загрузки словарей).

**Проверка (не вакуумная).** Бюджет `cornerRadius` обнулён по всем 33 файлам;
`DesignTokenGuardTests.PartialRadiusTokens_MatchTheirCardEdges` держит инвариант
стыка, `DesignTokenGuardTests.CornerRadiusInCode_UsesTokens` — код (комментарии
из скана вырезаются: в пояснениях числа упоминаются как примеры). Форму держит
`Design/RadiusShapeTests`: Pill на квадрате пиксель-в-пиксель равен полувысоте и
НЕ равен капсуле на широком элементе (рендер вне экрана), а Pill в разметке
разрешён только тегам, у которых явные `Width` и `Height` равны — именно так
бейдж с `Padding` вместо размеров и ловится. Стражи проверены пробой:
`_ProbeRadius.xaml` с `Value="4"` и `_ProbeRadius.cs` с `new CornerRadius(9)` дали
падения с точным именем файла, `CardFooter` со значением `0,0,8,8` уронил инвариант
стыка, а собственный страж формы сначала уронил сам себя на определении ключа в
`Tokens.Radius.xaml` (ложное срабатывание убрано исключением словарей токенов).

**Правило.** Радиус — из токена, и первым делом по СМЫСЛУ элемента (карточка,
поле, бейдж, пункт меню), а не по ближайшему числу: значение токена вторично.
Бейдж — капсула, пункт меню — 4, поле ввода — 8, карточка — 12, и её шапка/подвал
повторяют её дугу. `Radius.Pill` — только круги (квадратные элементы), на широком
элементе он даёт эллипс. Нужен новый тип поверхности — сначала токен, потом
разметка.

---

### 28. Числа в таблице «зажёваны»: при правом выравнивании воздух даёт ЛЕВЫЙ отступ (СРЕДНИЙ)

**Симптом (владелец):** «Суммы зажёваны» — скриншот таблицы позиций, в кадре
числа в 5–6 знаков (суммы) стоят вплотную к числу соседней колонки.

**Замер по реальному кадру** (1200x760, чёрнильные боксы чисел, зазор между
соседними числами — самый узкий случай в таблице):

| Граница чисел | Было | Стало |
|---|---|---|
| ПЛОЩ./ДЛ. → ЦЕНА | **11px** | 28px |
| ЦЕНА → СУММА (самая длинная сумма) | **18px** | 26px |
| ЦЕНА → СУММА (короткая сумма) | 24px | 26px |
| Остальные колонки таблицы | 26–36px | не менялись |

**Причина.** Все числовые клетки были с правым выравниванием и СИММЕТРИЧНЫМ
`Margin="6,0"`. При правом выравнивании число прижато к правой границе своей
колонки, поэтому расстояние до числа соседней колонки равно сумме правого отступа
левой клетки и левого отступа правой — 12px, — и НЕ зависит от длины чисел. А вот
левая кромка самого числа съезжает влево тем сильнее, чем длиннее число: сумма в
5–6 знаков (60px против 50px у цены) съедала этот запас почти целиком. Колонка
«Площ./Дл.» вообще была без отступа (inline-стиль вместо общего `RightCell`), давая
6px у границы.

**Решение.** У правого выравнивания воздух даётся СЛЕВА: `Margin="14,0,6,0"`
вынесен в общий стиль `RightCell` и продублирован у клеток, которые задают отступ
явно; «Площ./Дл.» и «Высота» переведены на `RightCell` вместо своих inline-стилей.
Колонки при этом не съезжают: лишние 8px на число забирает звезда-колонка
«Наименование» (её MinWidth 80), а числовой блок остаётся на месте (правый край
суммы 1149px — как было).

**Проверка не вакуумная.** Страж
`GridDensityTests.NumericCells_KeepAirFromTheirLeftNeighbour` требует у всех клеток
с правым выравниванием левый отступ ≥ 12px и правый ≤ 8px и запрещает симметричную
форму `Margin="X,0"`. Проба «вернуть 6,0» дала падение с точным диагнозом
«симметричный Margin="6,0" — числа соседних колонок слипнутся».

**Правило.** Число в таблице — правое выравнивание, воздух 14px слева и 6px справа.
Симметричный отступ при правом выравнивании не работает: он отодвигает число от
СВОЕЙ границы и приближает к соседней. И проверять это нужно замером зазора между
чернилами соседних чисел, а не глазом: 6px отступа выглядят достаточно, пока в
колонке не появится длинное число.

---

### 29. Попапы живут в своём дереве: шрифт окна до них не доходит (ВЫСОКИЙ)

**Симптом (владелец):** «А вот это окно подверглось „редизайну“ с новым шрифтом?» —
скриншот контекстного меню карточек «Заказы» («Открыть заказ / Изменить статус… /
Экспорт заказа / Копировать / Удалить заказ»). Меню скруглённое, с новыми отступами
и hover — то есть редизайн применён, — а буквы системные.

**Замер по кадру владельца** (132x197, 1:1; чернильный бокс строки, порог по
яркости 40; шрифт тот же, что в приложении — 12px):

| Строка меню | Кадр владельца | Inter (вшитый) | Segoe UI |
|---|---|---|---|
| Открыть заказ | 78px | 87px | **78px** |
| Изменить статус... | 99px | 109px | **97px** |
| Экспорт заказа | 82px | 92px | **82px** |
| Копировать | 64px | 69px | **64px** |
| Удалить заказ | 73px | 85px | **75px** |

Совпадение с Segoe UI построчное (в пределах антиалиасинга), Inter шире на 10–15% —
меню рисовалось системным шрифтом.

**Причина.** Стиль `MenuItem` задавал `FontSize`, но не `FontFamily`, а умолчание
`Control.FontFamily` — это `SystemFonts.MessageFontFamily`, то есть Segoe UI. Стиль
`Window.Shared` тут не помогает: контекстное меню и подсказки живут в отдельном
Popup-дереве. Замер пробой (окно со стилем + кнопка внутри; окно показано):

| Элемент | FontFamily |
|---|---|
| Окно | `./#Inter` |
| `Popup.Child` с инлайновым содержимым (меню печати в ActionBar) | `./#Inter` |
| Кнопка-цель меню | `./#Inter` |
| `ContextMenu`, назначенное этой кнопке | **Segoe UI** |
| `└ MenuItem` внутри | **Segoe UI** |
| `ToolTip` с указанным `PlacementTarget` | **Segoe UI** |
| `└ TextBlock` внутри подсказки | **Segoe UI** |

То есть инлайновый `Popup` содержимое окна наследует (оно остаётся в логическом
дереве), а `ContextMenu`/`ToolTip` — нет, даже после `Show()`. Попап наследует
`DataContext` (поэтому биндинги в меню работают), а свойства оформления — нет;
это разные механизмы, и «биндинги работают» не означает «шрифт дошёл».

**Второй дефект той же природы.** У `ToolTip` не было стиля вообще: системный
светлый прямоугольник с Segoe UI поверх тёмного интерфейса (в тёмной теме —
заметное пятно).

**Решение.** `FontFamily="{DynamicResource Font.Text}"` добавлен и в стиль
`ContextMenu`, и в `MenuItem` (второй — не «на всякий случай»: пункты подменю
получают контейнеры в своём ItemsHost, и опираться только на наследование от корня
меню нельзя). Для подсказок в `Themes/MiscStyles.xaml` заведён неявный стиль
`ToolTip` на токенах: шрифт, размер `Type.Body`, поверхность `Surface`/`Border`,
радиус `Radius.Md`, паддинг `Pad.Row`, шаблон с `ContentPresenter`.

**Проверка не вакуумная.** `Design/PopupTypographyTests` — три уровня.
(1) Скан разметки: у каждого неявного стиля типов `ContextMenu`/`MenuItem`/`ToolTip`
обязан быть токен шрифта. (2) Рантайм: стили берутся из ресурсов по типу и
разрешение `FontFamily` проверяется у живых объектов. (3) Контрольная группа: пункт
СО СНЯТЫМ стилем обязан остаться на системном шрифте. Проба со снятием сеттеров
уронила обе первые проверки с диагнозом `FontFamily=Segoe UI` — ровно то, что на
кадре владельца. Отдельно: в контрольной группе стиль снимается явно (`Style = null`) —
без этого WPF подставит неявный стиль по типу, и контроль ничего не покажет
(пустой `new MenuItem()` в этом приложении уже получает Inter).

**Правило.** Стиль, чьё содержимое хостится в Popup — `ContextMenu`, `MenuItem`,
`ToolTip` и любой новый попап-тип, — обязан задавать шрифт сам. Проверять это
нужно рантайм-разрешением: «стиль лежит в словаре» проходит и когда сеттера в нём
нет (GOTCHAS §22, та же ловушка на окнах).

---

### 30. Смок-харнесс на занятом столе: клик и кадр обязаны доказать, что они «наши» (ВЫСОКИЙ)

**Симптом.** Прогон 2026-09-16 записал кадры 05 и 06 в чужом состоянии: на столе
работал второй экземпляр приложения, он держал фокус, клик по навигации не дошёл
(ушёл в чужое окно или в никуда), и харнесс молча снял ГЛАВНОЕ окно вместо
оверлея — записал его поверх базлайна. Тот же день, светлая тема: клик закрытия
промахнулся, кадры 04b и 09a записаны с открытым сайдбаром (235 426 и 204 898
пикселей скрима там, где в базлайне его нет). Ни одна из четырёх записей не
упала — тихий брак.

**Причина.** Кадры снимаются с ЭКРАНА (`CopyFromScreen`), а не из окна, поэтому
чужое окно поверх нашего попадает в базлайн как есть. Клик и клавиши
адресуются по координатам/фокусу, и Windows отдаёт их тому, кто сверху и
спереди — не факт, что нашему процессу. Ничего из этого харнесс не проверял.

**Решение (`.tools/uiverify.ps1`).**
(1) Страж «экран здесь наш»: сетка 5×4 точек по прямоугольнику окна (не «угол
и центр» — перекрытие бывает полосой), для каждой точки `WindowFromPoint` →
`GA_ROOT` → `GetWindowThreadProcessId` сравнивается с pid приложения. Не наша
точка → окно поднимается (`ShowWindow`/`BringWindowToTop`/`SetForegroundWindow`,
при отказе foreground-lock — `AttachThreadInput`, последний рубеж `HWND_TOPMOST`)
и проверка повторяется; не удалось — сцена ПАДАЕТ с диагнозом «какое окно
мешает» и кадр НЕ записывается. `Shot` проверяет область ДО захвата и ПОСЛЕ.
(2) `Click-At`/`Move-At` перед каждым кликом проверяют владельца точки: чужой
pid — отмена с диагнозом, клик не уходит в чужую программу.
(3) `Send-Keys-Safe` не отправляет клавиши, пока переднее окно не наше.
(4) Состояние сцены ждут по маркерам UIA (`Assert-SceneReady`), действие
повторяют до 3 раз; закрытие оверлея проверяется ПО ЭФФЕКТУ (`Close-Overlay`),
кадры «главное окно» требуют `Assert-NoOverlay`.
(5) Запись атомарная (tmp + `Move-Item` с 10 повторами — файл в shots может
мигом держать читатель) и с уборкой мусорных `*.tmp.png`.

**Самопроверка (`-SelfTest`) — страж не вакуумный.** Поверх окна кладётся
WinForms-форма самого харнесса (чужой pid) с магентой; подставной предикат
«в прямоугольнике всегда чужое» и точка внедрения «закрытие без эффекта».
Проверяется РЕЗУЛЬТАТ: при перекрытии `Shot` отказался писать (кадра нет),
клик по чужой точке отменён, незакрытый оверлей блокирует кадр главного окна,
настоящий путь закрытие делает, поднятый кадр без магенты (0/25). Без чужого
окна страж молчит — ложных срабатываний нет.

**Попутный дефект доступности.** Кнопка закрытия slide-over'а не имела UIA-имени
(только глиф) — Диктор читает пустоту, а UIA-Invoke был невозможен. Исправлено
(`AutomationProperties.Name` в `MainWindow.xaml`, страж в `AccessibilityTests`):
семантическое закрытие работает именно поэтому.

**Правило.** Любой новый экранный сценарий харнесса обязан идти через
`Assert-ScreenIsOurs` + маркеры состояния: «нажали и сняли через секунду» — это
не тест, а генератор тихого брака. Расхождение нового кадра с базлайном сначала
разбирайте по плиткам (где именно разошлось), а не перезаписывайте.

**«Что нового» появляется ПОЗЖЕ, чем находится главное окно.** Прогон
2026-09-18: семь кадров тёмной темы (01/02/03/04a/08a-d) разошлись с
базлайнами на 7,5% — поверх области быстрого добавления висело «Что
нового», которое показывается ОДИН раз на версию (то есть только в первом
прогоне после обновления) и попадает в UIA уже после одиночной проверки.
Страж «экран здесь наш» тут бессилен: окно принадлежит НАШЕМУ процессу,
поэтому и кадр считается своим. Теперь закрытие ждёт ФАКТИЧЕСКОГО
исчезновения окна (до 12 попыток: UIA-кнопка «Закрыть», затем ESC), а если
окно не ушло — прогон падает с диагнозом, а не пишет кадры с чужим окном.
Правило: стартовые окна проверяются не «один раз на старте», а ждут
устойчивого состояния перед первым кадром (улика — `01-main-dark` после
починки снова байт-в-байт равен прежнему базлайну).

**Вводное состояние кадра = часть детерминизма (2026-09-18).** Даже при
«экран здесь наш» и закрытом «Что новом» два прогона могли расходиться на
13 кадров: расхождение давало НЕ вид, а ИСТОРИЯ ВВОДА. Рамка фокуса
(FluentFocusVisual) и подсказка рисовались на том элементе, который получил
клавиатурный фокус раньше — а это зависит от того, показывалось ли окно
«Что нового» и чем его закрыли. Замеры: два прогона ПОДРЯД совпадали
пиксель-в-пиксель, а «обычный» против «первого после обновления» — нет
(до 14 000 px на кадр).

Разобранные тупики (чтобы не повторять): (а) инъекция движения мыши «в ту же
точку» — Windows не постит `WM_MOUSEMOVE` на перемещение без смещения, флаг
«последнее устройство ввода» не переключается; (б) `AutomationElement.SetFocus()`
на окно — пустое действие, когда фокус у чужого процесса (проверено логом:
фокус не менялся); (в) Win32 `SetFocus(hwnd)` — WPF понимает его как «окно
снова активно» и ВОЗВРАЩАЕТ каретку в элемент с логическим фокусом (расхождение
уехало из поля 03 в поле 06b); (г) каретка «мигает» — ложный след: SPI
`CaretBlinkTime` на машине вернул 0–2 мс (каретка статична), а различалось ПОЛЕ,
в котором она осталась.

Рабочий рецепт `Reset-InputState` (перед КАЖДЫМ кадром):
(1) настоящий клик через `mouse_event` по ИНЕРТНОЙ точке клиентской области
(инертность доказывается через UIA: ни одного живого контрола вверх 4 уровня;
клик по нефокусируемому фону переносит клавиатурный фокус на окно и гасит
рамку/подсказку); (2) UIA `SetFocus` на сам ЭЛЕМЕНТ ОКНА — окно focusable, но
без каретки и рамки (работает только после клика, поднявшего окно); (3) курсор
в фиксированную точку шапки; hover-сцены (`-KeepCursor`) снимаются с возвратом
курсора на место сцены, диалоги — без клика по чужой разметке.

Следствие: базлайны после внедрения изменяются ОДИН РАЗ — снимается накопленный
вводный шум прежних прогонов (рамки фокуса, «залипшие» подсказки, каретки).
После этого расхождение базлайна означает РЕАЛЬНОЕ изменение вида: «обычный» и
«первый после обновления» прогоны совпадают пиксель-в-пиксель (проверено на обеих
темах: 17/17 и 17/17).

---

### 31. Семья шрифта мимо токена: tofu без единого падения теста (ВЫСОКИЙ)

**Симптом.** Полный аудит «везде один шрифт» нашёл семьи, которые заданы
литералами в обход токенов: 80 мест в разметке с
`FontFamily="Segoe Fluent Icons, Segoe MDL2 Assets"` (токен `Font.Icon`
существовал и использовался 4 раза), `Consolas, Courier New` в рендере маркдауна
чата (мимо каскада `Font.Mono` с Cascadia Mono) и три места в C# с собственными
`new FontFamily(...)`. Ничего из этого не ловил ни один тест: страж семей
**сам разрешал иконочные литералы** (`IconFamiliesMayStayLiteral`).

**Реальный дефект из этого ряда.** Глиф закрытия в `DialogService` был задан как
`new FontFamily("Segoe Fluent Icons")` — БЕЗ второго имени в списке. «Segoe Fluent
Icons» поставляется с Windows 11; продукт заявлен для Win10, где этой семьи нет,
и глиф рисуется пустым квадратом (tofu). WPF не падает и не пишет в лог — просто
квадрат. Список семей в WPF — это каскад фолбэков: первое существующее имя
побеждает, поэтому правильная строка —
«Segoe Fluent Icons, Segoe MDL2 Assets».

**Решение.** (1) Код берёт семьи из одной точки — `AppFontService.CreateIconFamily()`
и `CreateMonoFamily()`, строки-источники — константы `Font.IconFamilyString`/
`MonoFamilyString` рядом. (2) Разметка: все 80 литералов →
`{DynamicResource Font.Icon}` (DynamicResource, не StaticResource — по той же
причине, что и у `Font.Text`: токен подменяется в рантайме). (3) Страж семей
ужесточён: литерал `FontFamily="..."` в разметке — ошибка ВСЕГДА, без исключений
для иконок (опечатка в имени семьи иначе даст tofu, который не поймает ни один
тест; токен же проверяется на существование). (4) Новый страж `IconFontToken_KeepsWin10Fallback`
держит фолбэк MDL2 в токене. (5) Новый страж `FontFamiliesInCode_UseAppFontService_ExceptPrintLayer`:
в C# литералы семьи разрешены только в печатном слое (`FlowDocumentBuilder`,
`FixedDocumentBuilder`, `DrawingService` — SVG-схемы проёма, `PdfExportService`) —
бумага всегда белая, шрифт печати темой не переключается, Inter там не живёт.

**Проверка не вакуумная.** Вставка `new FontFamily("Segoe UI")` в UI-сервис
дала падение нового стража с точным именем файла и диагнозом; удаление — зелёный
прогон. Полный прогон после миграции: 2382/2382, verify-pixels чист — кадры
не изменились ни на пиксель (токен и литерал давали одну и ту же строку семей —
миграция меняет ownership, а не вид).

**Правило.** Новому глифу — `{DynamicResource Font.Icon}`, моно-тексту —
`{DynamicResource Font.Mono}`, тексту — `{DynamicResource Font.Text}`. Новая
семья в C# — только через `AppFontService`. Исключение одно и записано:
печатный слой.

---

### 32. Per-user самоустановка шрифта: три ловушки GDI и одна using (ВЫСОКИЙ)

**Задача.** После обновления шрифт должен появиться на устройстве сам —
без установщика и прав администратора. Решение — `FontSelfInstallService`:
при старте (фоном, после создания окна) проверяется наличие семьи Inter
через GDI; нет — комплект из вшитых ttf ставится per-user: файлы в
`%LocalAppData%\MosquitoNetCalculator\fonts\<версия>\` + `AddFontResource`
+ ключ `HKCU\...\Fonts`. Это страховка для печатного слоя и внешних
просмотрщиков — сам интерфейс рисует Inter напрямую из сборки через
`AppFontService`, поэтому отказы установки глотаются полностью.

**Ловушка 1: вшитые ttf не лежат рядом с exe.**
`<Resource Include="Resources\Fonts\*.ttf">` — это WPF Resource: файлы
компилируются в `.g.resources` сборки и НЕ копируются в вывод. Путь через
`AppContext.BaseDirectory` не работает. Извлекать надо ключ
`resources/fonts/inter-regular.ttf` (строчными!) из `.g.resources`
через `ResourceReader` — значение там `Stream`, иногда `byte[]`.

**Ловушка 2: GDI держит файлы открытыми.** `AddFontResource` загружает
шрифт в процесс и держит ttf открытым. Перезаписать зарегистрированный
файл в том же прогоне нельзя (IOException «being used by another
process»). Поэтому установка идёт в подпапку ВЕРСИИ комплекта:
при новой версии файлы пишутся в новую папку, ключи реестра
перезаписываются на новый путь, старая папка остаётся мусором (безвредно).

**Ловушка 3: using съедает ключ реестра.** Если «opener» ключа возвращает
ОДИН и тот же объект, а вызов обёрнут в `using` — после первого файла
ключ закрыт, второй файл получает `ObjectDisposedException: Cannot access
a closed registry key`. Opener обязан возвращать НОВЫЙ открытый ключ на
каждый вызов (или возвращать дубликат `OpenBaseKey`-стиля).

**Ловушка 4 (тестовая): тесты обязаны изолировать реестр.** Прогон тестов
с настоящим HKCU оставил в реальном профиле пять значений, указывающих на
удалённую тестовую папку. Тесты подменяют `FontsKeyOpener` на одноразовый
куст `Software\MosquitoNetCalculator\Tests\...` и удаляют его в Dispose;
`SettingsPath` тоже перенаправляется.

**Проверка.** 7 тестов: извлечение всех пяти ttf из сборки с проверкой
magic; формат имён реестра («Inter (TrueType) Bold (Inter-Bold.ttf)»);
семья есть → ничего не копирует; семья отсутствует → 5 файлов + версия в
settings + значения в подменном кусте; пустой комплект → false без
исключения; ключ строго HKCU; состав BundleFiles не разъехался с фактами.
Живой прогон приложения: Inter уже стоит → сервис молчит.

**Правило.** Любой новый вшитый шрифт для per-user установки — добавить в
`BundleFiles` и поднять `BundleVersion`; имена файлов — точное имя ресурса
в `Resources/Fonts/`. Установка всегда фоновая и best-effort: шрифт —
страховка, а не условие запуска.

---

### 33. MinWidth колонки DataGrid перезаписывается автосайзером молча (ВЫСОКИЙ)

**Симптом.** «Не полностью видно поле с адресом» — колонка со звездой
(`Width="*"`) и `MinWidth="170"` в XAML сжималась до ~90px, заголовок
под многоточием, перенос посреди слова. При этом XAML был «правильный».

**Причина.** `OrderGridPresenter.RefreshOrdersGrid` перед каждым
заполнением вызывает `DataGridColumnAutoSizer.SetColumnMinWidth` для
каждой колонки. Для колонки без `cellValues` минимум = ширина ЗАГОЛОВКА
+ паддинг (≈60px) — и это значение молча ПЕРЕЗАПИСЫВАЕТ XAML-минимум: WPF не мешает программно поставить MinWidth ниже заданного. Второй
удар: Auto-колонка телефона растягивалась под весь текст
(«+7 994 948 53 24» ≈ 190px), отнимая ширину у звезды; кап
ограничивал только MinWidth, но не фактическую auto-ширину.

**Правило.** Любой программный `MinWidth` колонки обязан уважать
XAML-минимум (берётся как пол) и капаться по содержимому: у колонок с
потенциально длинным текстом (телефон, адрес, статус) — явный cap в
вызове автосайзера. Если колонка звезда — её минимум не опускается.

**Остаток той же ошибки на остальных колонках (v3.53.1, живые кадры).**
Правило «минимум из разметки — пол» было применено только к адресу,
поэтому на узком окне владельца (~790 DIP) шапка «Заказов» рисовалась
как «№…» и «СУММА, Р…». Замер по кадру: колонка «№ КП» сжималась до
51px при подписи **50,8px** — т.е. не хватало 0,21px; «Сумма, руб.» —
ровно 95,0px под подпись 95,0px. Причина не «мало места», а НОЛЬ
запаса: замер `FormattedText` (подпись 11px SemiBold + паддинг 10+10)
ложится впритык, и автосайзер присваивал колонке именно его.
Теперь объявленный в разметке `MinWidth` — пол для ЛЮБОЙ колонки и
любого грида: `DataGridColumnAutoSizer` запоминает объявленное значение
при первом обращении к колонке и не даёт его опустить (запоминается
ПЕРВОЕ значение, а не текущее — иначе после длинного содержимого
минимум остался бы раздутым, храповик). Стражей два:
`SetColumnMinWidth_DoesNotDropBelowDeclaredMinWidth` (на старом коде
падает: 60 → 50,59) и `Заказы_ОбъявленныйMinWidthКолонок_ВмещаетПодписьШапки`
— он мерит каждую подпись ТЕМ ЖЕ инструментом, что и колонка
(`MeasureHeaderWidth`), и требует запас, чтобы страж и код не разъехались.
Живая проверка — кадры 06/06b харнесса до/после в обеих темах
(«№…» 22px → «№ КП» 31px; «СУММА, Р…» 67px → «СУММА, РУБ.» 74px).

**Сопутствующее — многострочные строки сливаются.** Когда строки
выросли в высоту (перенос адреса), выяснилось, что `GridLine` тёмной
темы `#26292F` на фоне строки `#1E2025` — контраст почти нулевой.
Разделители существовали, но были невидимы, и таблица выглядела
«кашей». Подняты до `#34383F` (тёмная) / `#E4E6EC` (светлая).
Правило: при повышении плотности/многострочности таблицы контраст
разделителей проверяется по реальным цветам темы, а не «линии есть».

---

### 34. Шкала отступов без стража: токены есть — принуждения нет (СРЕДНИЙ)

**Симптом.** Из четырёх шкал дизайн-системы три (размеры шрифта, радиусы,
движение) имели ратчет-бюджеты и стражей, а отступы — нет: токены `Gap.*`/`Pad.*`
существовали с запуска шкалы, но в разметке продолжали жить **694 литеральных
Margin/Padding** (36 файлов), из них **407 — значения вне шкалы** (5/6/7/9/10/14…
— те самые «почти одинаковые» отступы, против которых и вводилась шкала).
Никто не мешал добавить новый.

**Решение (v3.53.0, шаг 6).** (1) Ратчет-бюджет `margins` в
`design-token-budget.json` + страж `SpacingLiterals_DoNotGrow` (число может
только убывать; `Margin="0"` литералом не считается — обнуление не несёт
расстояния). (2) Шкала значений: `SpacingValues_LiveOnTheScale` требует
4·8·12·16·24·32·48 по каждому компоненту Thickness; вне-шкальные остатки —
через бюджет `totals.offScaleSpacings` (каждое видно в списке падения).
(3) Отрицательные отступы — отдельная категория `negativeSpacings` (осознанная
оптическая компенсация: глиф/рамка выходят за границу контейнера; их три —
выделение вкладки, кнопка на краю карточки, рамка диалога).
(4) Мигрированы точные совпадения токенов: 157 литералов → `Gap.*`/`Pad.*`
(добавлены недостающие 12px-направления `Gap.BlockLg/BlockTopLg/InlineLg/LeftLg`);
бюджет вписан в том же шаге.

**Ловушки подсчёта (обе проверены на живых числах).** (а) `Margin="0,2,-4,0"`
НЕ матчится паттерном значения `[0-9.,]+` (минус), но МАТЧИТСЯ детектором
«литерала» `[0-9.]` после кавычки — счётчик бюджета и детектор литералов
разъехались на 1, и страж падал «миграция развернулась назад» на честно
пересчитанном бюджете. Лечится: сначала ТЕБЕ реши, что делать с отрицательными,
потом выписывай бюджет — детектор и счётчик должны видеть одно и то же.
(б) Скан для бюджета делай ТЕМ ЖЕ regex, что и страж, а не «похожим» —
иначе получишь расхождение в 1–2 литерала на файл с минусами/нулями.

**Проверка:** проба вставки `Margin="6"` в чистый файл — падают ОБА стража
с точным файлом и значением (`6 > бюджета 5`; `Margin="6"` вне шкалы);
полный прогон 2394/2394; обе темы по 17 кадров — **базлайны не изменились
ни на один пиксель** (токены = те же числа, миграция эквивалентна по виду).

---

### 35. Кадр обязан зависеть от вида, а не от часов: дата и каретка (ВЫСОКИЙ)

**Симптом.** Ровно через сутки после перегенерации базлайнов прогон без единой правки
кода разошёлся на 5 кадров из 35: `04a-sidebar-open` (dark+light) — «18.09.2026» в
базлайне против «20.09.2026» в прогоне, `05-print-toolbar` (dark+light) — та же дата
в шапке печатного КП, `03-quickadd-invalid-light` — 15 пикселей каретки. То есть
контракт «расхождение базлайна = изменение вида» (§30) ломался сам по себе, раз в
сутки, ещё до того, как кто-то трогал код.

**Причины.** (а) Приложение печатает СИСТЕМНУЮ дату: дата договора
(`ClientInfo.ContractDate` = `DateTime.Today` для нового заказа) видна в сайдбаре
«Заказчик», а та же дата уходит в шапку КП («№ 2-51 от <дата договора>»,
`FlowDocumentBuilder`); харнесс её не фиксировал, поэтому кадр зависел от суток
прогона. (б) Каретка: приложение САМО фокусирует поле с ошибкой
(`QuickAddControl.AddItem.cs`), а каретка живёт по таймеру `CaretBlinkTime` (на этой
машине 0–2 мс — «горит» почти постоянно, а в кадр попадает по случайной фазе).
Важно: пересечение двух прогонов В ОДИН ДЕНЬ ничего не доказывает — прошлая проверка
§30 сравнивала кадры одного дня, поэтому дефект и не всплыл.

**Решение (`.tools/uiverify.ps1`).**
(1) Фиксация входных данных кадра: дата договора ставится харнессом через штатное
поле приложения (`DpContractDate`, `ValuePattern.SetValue`) и **читается обратно**
(выбрано `05.05.2025` — день равен месяцу, поэтому значение не зависит от порядка
«дд.мм»/«мм.дд» в культуре системы); не удалось зафиксировать — прогон падает, кадр
не пишется. Приложение при этом не меняется: дата фиксируется только на время
прогона.
(2) Перед КАЖДЫМ кадром `Assert-FocusNotInTextEdit`: фокус в `Edit`/`Document` —
ОШИБКА, а не предупреждение (в кадре была бы каретка). Снятие фокуса доводится до
факта: клик по инертной точке, повторные попытки, а если фокус всё равно в поле —
перевод на нейтральную КНОПКУ (`BtnAdd`): у неё нет ни каретки, ни шаблонной рамки
«в фокусе», а `FluentFocusVisual` гасится инъекцией мыши.

**Проверка (2026-09-20).** Базлайны перегенерированы ОДИН раз: изменились 4 кадра
тёмной темы (03/04a/05/06b) и 3 светлой (04a/05/06b), и все разобраны глазами —
04a: дата 18.09 → 05.05 плюс чип «Есть изменения» (появился потому, что дату
выставляет харнесс), 05: дата в шапке КП, 03: ушла каретка, 06b: ушло кольцо
фокуса в поле поиска. Ни одного «необъяснённого» пикселя из-за миграции отступов
(шаг 6) нет. Затем два прогона ОДНОГО дня из РАЗНЫХ стартовых состояний — обычный
и «первый запуск после обновления» (`LastSeenVersion` понижается в `settings.json`,
приложение показывает «Что нового», харнесс его закрывает; улика — версия в
`settings.json` после прогона снова текущая): **17/17 и 17/17 пиксель-в-пиксель**
(плюс третий прогон тёмной темы — тоже совпал).

**Стражи не вакуумные (две точки внедрения в параметрах харнесса).**
`-InjectNoDateFix` (дата не фиксируется) — расходятся РОВНО 04a и 05, остальные 15
совпадают (вырезка: «№ 2-51 от 05.05.2025» против «№ 2-51 от 20.09.2026»);
`-InjectFocusLeak` (снятие фокуса отключено) — прогон ПАДАЕТ на кадре 03 с диагнозом
`фокус стоит в текстовом поле (id='TxtQuickWidth')`, и кадра с кареткой не появляется
(записаны только 01 и 02).

**Правило.** Всё, что кадр берёт из окружения (дата, время, фокус, курсор, тема),
либо фиксируется харнессом И проверяется чтением обратно, либо объявляется входным
данным сцены. «Сегодня совпало» — не доказательство: совпадение надо показывать на
разных стартовых состояниях и на разных сутках, иначе базлайны гниют сами, а первый
же реальный дефект спишут на «шум базлайна».

### 36. Перегенерация update-log.json: BOM, несортированный json и формат секции релиза (ВЫСОКИЙ)

**Симптом.** Перед релизом 3.53.0 `tools/release/generate-update-log.ps1` перестал
запускаться: `TerminatorExpectedAtEndOfString`, «отсутствует закрывающий знак }».
А json после прогона выглядел протухшим («новейшая запись 3.48.7») — при том, что
в хвосте файла лежали актуальные 3.49–3.53.

**Причины.** (а) Скрипт — UTF-8 БЕЗ BOM и с кириллическими строками («Исправление»):
Windows PowerShell 5.1 читает его как ANSI, мультбайтовые последовательности съедают
терминаторы строк — парс падает (то же правило, что у всех .ps1 с кириллицей —
см. §1–§2; здесь оно было нарушено в release-инструментах). (б) `update-log.json`
ХРАНИТСЯ НЕОТСОРТИРОВАННЫМ: сортирует в рантайме `UpdateLog.AllNewestFirst` (date
desc, version desc), поэтому «первая запись файла» — не «новейшая версия», и оценка
свежести по `items[:5]` врёт. (в) Генератор парсит только секции формата
`## X.Y.Z — YYYY-MM-DD`: секция `## Unreleased — v3.53.0: …` в json не попала бы
ВООБЩЕ, и «Что нового» после обновления осталось бы пустым.

**Решение (семантика скрипта).** Датированные секции CHANGELOG — источник истины
для даты/заголовка/пунктов (иначе устаревшая запись 3.53.0 от 14.09 пережила бы
финализацию секции), но поле `type` остаётся курируемым из json: таксономию чипов
(«Новинка»/«Улучшение»/«Исправление»/«Техническое») эвристика по тексту не
восстанавливает. Версии без датированной секции переносятся в json как есть.
Скрипт идемпотентен (повторный запуск байт-в-байт) и падает, если ни одной
датированной секции нет. Замер: 73 записи (67 + 3.49–3.53), дублей версий 0.

**Правило.** Перед релизом: (1) секция версии в CHANGELOG обязана иметь формат
`## X.Y.Z — YYYY-MM-DD` и `###`-заголовок; (2) запуск `generate-update-log.ps1`,
проверка «новейшая запись = релизная версия» по ОТСОРТИРОВАНному списку; (3)
`extract-release-notes.ps1` берёт последнюю запись — она обязана совпасть с версией
в csproj.

### 37. AppSettingsService.SaveSettings глотает ошибки записи (СРЕДНИЙ)

**Симптом.** Тест на переустановку шрифта при устаревшей версии комплекта падал
странно: `SaveInstalledFontVersion("0.9")` не бросил ничего, но запись в settings
не появилась, и сервис честно решил «записи нет — шрифт ставили не мы».

**Причина.** `SaveSettings` оборачивает `File.WriteAllText` в try/catch и пишет
ошибку только в Debug-лог. Каталог в тесте создаёт `InstallBundle` — а тест звал
Save ДО него: `DirectoryNotFoundException` проглотился молча.

**Следствия.** (а) В тестах каталог под SettingsPath надо создавать явно (сделано
в ctor `FontSelfInstallServiceTests`). (б) В продакшене «тихая» потеря записи
означает: маркер версии шрифта не сохранится, и при следующем старте
`EnsureInstalled` сочтёт запись отсутствующей и НЕ переустановит устаревший
комплект — поэтому проверка версии написана так, что пустая запись трактуется как
«нет доверия» (не трогаем), а не «надо ставить».

**Правило.** Тихое глотание ошибок в персистентном слое — не «устойчивость», а
скрытая потеря данных: для записи настроек обязателен тест на «каталога нет», а
семантика «пустая запись» должна быть явно решена для каждого читателя.

### 38. Календарь DatePicker: попапу нужен СВОЙ ребёнок, а клеткам — СВОИ свойства (ВЫСОКИЙ)

**Симптом.** В тёмной теме выпадающий календарь поля «Дата» — белый квадрат из
другой ОС: светлая сетка, чёрные цифры. При этом фон и рамку `Calendar` стиль
задавал правильно, а тесты дизайн-системы были зелёными.

**Причина — две независимые ловушки, обе видны только на живом приложении.**

1. **`PART_Popup` требует ребёнком САМ `Calendar`.** DatePicker берёт календарь как
   `popup.Child as Calendar`; если в шаблоне положить обёртку (например, `Border`
   с хромом попапа и `Calendar` внутри), фреймворк заменит ребёнка СВОИМ
   календарём — без стиля вообще. Наружу это выглядит как «стиль не применился»,
   а причина в структуре дерева. Хром попапа (поверхность/рамка/скругление)
   поэтому рисует шаблон самого `Calendar`.
2. **Клетки календаря создаёт код.** 42 `CalendarDayButton` и 12 `CalendarButton`
   добавляет в сетку шаблона `CalendarItem` его код, а не разметка. До таких
   элементов не доходят НИ неявные стили из ресурсов приложения, НИ стили из
   ресурсов шаблона (замер: `Style=null`, применяется дефолт Aero2), а
   `Style.Resources` внутри стиля `Calendar` — тем более. Единственный рабочий
   путь — свойства `Calendar.CalendarDayButtonStyle` / `CalendarButtonStyle`
   (именно для этого они и существуют).

**Как проверять.** Только `popup.Child as Calendar` настоящего `DatePicker`:
`Design/CalendarThemeTests` открывает календарь попапа без окна и проверяет
42 клетки с моим шаблоном (пилюля `Radius.Pill`, акцент на выбранном дне),
7 приглушённых подписей дней (`DayTitleTemplate` по компонентному ключу),
12 клеток режима года и хром. Плюс живой замер: съёмка области попапа в обеих
темах (средняя яркость 39 против 246; доля почти-белых 0,5% против 94,9%;
доминирующий насыщенный цвет — акцент темы, то есть заливка выбранного дня).

**Правило.** Стиль, приложенный к контролу, и стиль, дошедший до его
код-созданных частей, — разные утверждения. Проверять надо на НАСТОЯЩЕМ
контроле (попап/диалог из шаблона), а не на экземпляре, собранном рукой в тесте:
первый покажет подмену ребёнка, второй — нет.

### 39. update-log.json — пользовательский текст, CHANGELOG.md — технический (ВЫСОКИЙ)

**Симптом.** Владелец: «я же говорил, что не нужно писать в „историю обновлений“
то, что вообще не касается обычного пользователя!» Запись 3.53.0 в
`update-log.json` состояла из 22 пунктов технического разбора CHANGELOG: пути
(`Themes/Tokens.Spacing.xaml`), токены (`Radius.StripeInner`), замеры (26px против
36px), счётчики прогонов (2394/2394), ссылки на GOTCHAS §20–§38. Ровно этот текст увидел бы пользователь в окне «Что нового» сразу после обновления — и это повторное
нарушение: правило «только пользовательские изменения, без техжаргона» уже стояло в
RELEASE_PROCESS (шаг 1.6), но инструмент ему противоречил. Тем же проходом владелец
попросил убрать мусор из всего, что написано после 3.49.0, и записи 3.50.0–3.52.0
переписаны на язык результата («Playtest-раунд», «Архитектурный проход», счётчики
прогонов, кадры `.tools/shots`, «+22 теста» — всё это читал заказчик). Следом тем же
вычищен и сам 3.49.0: 5 пунктов на 4489 знаков (имена тестов, отступы штампа в
DIP/мм, 2128/2128) → 7 пунктов на 1595 знаков про то, что видит и трогает заказчик.
Третьим заходом — весь ряд 3.48.x: 3.48.5 держал 149 пунктов на 44 821 знак
(журнал разработки: имена модулей, TFM, счётчики 2102/2102 и 1602/1602, миграция
папки agents/, утёкший в текст встроенный админ-пароль), 3.48.7 — 9 пунктов на
3987 знаков (XPS-сериализация, `mirrorUrl`, внутренние константы картинки) → 13
пунктов на 3548 знаков и 4 на 942. 3.48.3, 3.48.4 и 3.48.6 уже были
пользовательскими — их не трогали. Четвёртый проход накрыл 3.44.0–3.47.4 (11
записей): два рекордсмена — 3.44.0 (66 пунктов / 8987 знаков) и 3.44.2 (69 /
13 162) — дублировали друг друга и вели диалог о тестах и ширинах колонок печатного
КП; 3.45.0 был рефакторинг-журналом с именем файла в заголовке. Теперь 3.44.0 —
13/1916, 3.44.2 — 7/1191, 3.45.0 — 3/373, остальные одиннадцати записей переведены
в тот же голос. Пятый, последний проход — хвост 3.40.0–3.43.2 (11 записей): 3.41.0
держал 130 пунктов на 36 265 знаков, а его заголовок был перечитан в чужой кодировке
— «РЈР»СѓС‡С€РµРЅРёСЏ» вместо «Улучшения» (двойной mojibake, восстановлен обратным
decode, cp1251→utf-8); 3.43.0/3.43.2 — по 32/33 пункта с именами тестов и счётчиками
(709/711, 789/789); в 3.42.1 — пути вида %AppData% и .bat-скрипты. Теперь 3.41.0 —
9/1275, 3.43.0 — 6/711, 3.43.2 — 6/748; почти чистые 3.40.x заодно избавлены от
«opt-in» и потерянных «до/после». Порог опущен до 3.40.0 — самой старой записи
журнала: страж теперь покрывает update-log.json ЦЕЛИКОМ, опускать дальше некуда.
Попутно выяснилось, что при опускании порога грязь всплывает в `releases.json`, а не
в переписанной записи (её читаешь и чистишь первой, а releases.json лежит рядом) —
там жили те же девжурналы 3.40.0–3.40.3, и их пришлось чистить тем же заходом.

**Причина.** `tools/release/generate-update-log.ps1` при финализации релиза брал
title/changes ИЗ CHANGELOG (решение §36 — «иначе устаревшая запись переживёт
финализацию секции»). То есть документированный процесс «написать пользовательский
текст руками» затирался запуском генератора: человеческая формулировка и
технический разбор живут по разные стороны от скрипта, и скрипт вёл в неправильную.

**Решение.** Голос разделён по источникам: `CHANGELOG.md` — технический журнал
(файлы, замеры, GOTCHAS, тесты), `update-log.json` — текст для пользователя.
Генератор: version/date всегда из CHANGELOG (там финализируется дата релиза), а
title/changes/type — из json, если запись этой версии там уже есть (курированный
текст не подменяется); запись, которой в json нет, создаётся из CHANGELOG как
ЧЕРНОВИК и печатает warning. Страж `Services/UpdateLogVoiceTests.cs` (5 тестов)
роняет сборку на техжаргоне в пользовательских записях (`update-log.json` и
`releases.json` с версии 3.40.0 — самой старой записью журнала, порог покрывает его
целиком): маркеры — обратные кавычки, `§`/GOTCHAS, имена
файлов, идентификаторы вида `Radius.Card`, px, счётчики прогонов, hex-цвета, классы
платформы и список техжаргона; плюс бюджет карточки (≤14 пунктов, ≤480 знаков на
пункт — прежние пункты были до 2000 знаков). Два теста держат сам детектор живым:
вырезанный текст прежней записи 3.53.0 обязан ловиться, а пользовательская
формулировка — нет. Проверено пробой: вставленный пункт с `Radius.Card`, GOTCHAS
§39, 2394/2394 pass и 26px уронил тест с версией, номером пункта и маркером; тот же
прогон генератора сохраняет курированный текст байт-в-байт (26 записей, черновиков 0).

**Правило.** Пользовательская запись отвечает на «что стало лучше для меня», а не на
«что изменено в коде». Технический разбор остаётся в CHANGELOG.md и GOTCHAS; в json
попадает только то, что заказчик заметит сам. Пишешь новый пункт — спроси себя,
поймёт ли его замерщик в офисе.

### 41. Хук, который «перекладывает файл в индекс», утаскивает чужие правки (ВЫСОКИЙ)

**Симптом.** Рабочее дерево обычно смешанное: в одном документе лежат правки разных
задач, застейджена только часть. Хук даты «Last verified» вызывал `git add -- <файл>`
и тем самым клал в индекс ВСЁ содержимое рабочего файла, а не свою строку.

**Замер сценарием (не чтением кода).** Одноразовый репозиторий, документ с двумя
независимыми правками — A в индексе, B только в рабочем дереве, — плюс посторонний
незастейдженный файл. Коммит запускается командой `git commit`, хук — как его
запускает git:

| | до коммита | после коммита (старый хук) |
|---|---|---|
| индекс | 2 строки (A) | — |
| рабочий файл сверх индекса | 2 строки (B) | **0** — B уехала в коммит |
| посторонний файл | 1 строка | 1 строка (не тронут) |
| содержимое коммита | — | A + строка даты + **B** (7 вставок) |

Незастейдженная правка молча становилась частью чужого коммита и из `git status`
пропадала — из рабочего дерева её уже не вернуть.

**Решение.** В индекс уходит РОВНО строка записи, и считается она по содержимому
ИНДЕКСА, а не рабочего файла (они разные): `git show :<файл>` → вставка строки →
`git hash-object -w --stdin` → `git update-index --cacheinfo <mode>,<sha>,<path>`
(mode — из `git ls-files -s`). Файл на диске по-прежнему получает дату (иначе #7
увидит старую), а правило вставки одно на оба пути (`Add-LastVerifiedStamp`), поэтому
индекс и рабочее дерево не могут разойтись молча. Замер после правки: коммит = A +
строка даты (4 вставки, 0 удалений), B остаётся незастейдженной и видна в статусе;
обычный случай (документ застейджен целиком) — 4 вставки и чистое дерево; документ с
уже сегодняшней датой — no-op.

**Вторая находка, из того же замера.** `$text.StartsWith([char]0xFEFF)` в Windows
PowerShell 5.1 НЕ детектит BOM: на строке без BOM возвращает `True` (char в этом
вызове приводится к пустой строке, а `StartsWith("")` истинно для любого текста —
замер: первый символ `#`, ответ `True`). Верный ответ даёт сравнение кода символа:
`([int]$text[0]) -eq 0xFEFF`. Цена ошибки: скрипт писал файл с `UTF8Encoding($true)` и
добавлял BOM тому, у кого его не было — лишняя правка первой строки в коммите (так
BOM появился в `agents/README.md` в коммите `9bcf1b7`: `23 20 41` → `ef bb bf`).
Исправлено в обоих скриптах (`sync-last-verified.ps1`, `sync-version.ps1`).

**Ещё ловушка.** Счётчик в скрипте нельзя назвать `$staged`: PowerShell не различает
регистр, и `$staged = 0` — это сам switch `$Staged`; скрипт падал на присваивании до
первого файла.

**Правило.** Хук, который правит файл и «перекладывает» его в индекс, обязан
перекладывать ТОЛЬКО свою правку (plumbing по blob'у индекса), а не файл целиком.
Проверка — сценарий staged+unstaged в одноразовом репозитории: если после коммита
рабочее дерево чистое, хук утащил чужие правки.

### 40. Дата «Last verified»: ручной шаг, который валидатор ловит только после коммита (СРЕДНИЙ)

**Симптом.** Правишь `agents/docs/*.md` — `validate-docs.ps1` #7 ругается
«STALE: MODULES.md - doc says 2026-09-14, git says 2026-09-21», и дату приходится
проставлять руками в каждом тронутом документе. На этой ручной простановке агент
спотыкался дважды за одну задачу.

**Причина.** Механизм был один и релизный: `sync-version.ps1` вставляет запись
только когда в csproj сменилась ВЕРСИЯ. При правке текста версия та же → документ
пропускается молча, а дата остаётся прошлой.

**Решение.** `agents/scripts/sync-last-verified.ps1` (дата + версия из csproj в
первую запись секции, идемпотентно) и `install-git-hooks.ps1` — локальный
`pre-commit`, который зовёт его в режиме `-Staged` и кладёт в индекс ТОЛЬКО строку
записи (почему именно так — §41). Дата ставится ДНЁМ КОММИТА: именно с ней сравнивает #7, поэтому правка,
закоммиченная через полночь, не «отстаёт» от собственной даты. `-Check` — проверка
без записи (exit 1) для ручного прогона и CI; `arc-check.ps1` синхронизирует даты
шагом [6] (проверено пробой: испорченная на 2020-01-01 дата в GOTCHAS даёт exit 1 с
диагнозом, а хук на staged-документе вставил дату и положил в индекс строку записи).

**Две ловушки.** (1) Хуки git НЕ версионируются: после клона и в новом worktree
`.git/hooks/pre-commit` отсутствует — запусти `install-git-hooks.ps1` заново (скрипт
откажется перезаписывать чужой хук без `-Force`, а путь берёт через
`git rev-parse --git-path` — в worktree это общий git-dir, а не файл `.git`).
(2) Окончания строк в `agents/docs` НЕ едины: `GOTCHAS.md`/`CURRENT_STATE.md` живут
на LF, `MODULES.md`/`RELEASE_PROCESS.md`/`MULTI_AGENT_ARC_CALC_CONTROL.md` — на CRLF
(git правит их на коммите), поэтому вставка строки с «своим» переводом строк даёт
смешанные окончания и шумный diff — скрипт берёт окончание из самого файла.

**Правило.** Дату «Last verified» руками не правят: её ставит инструмент в день
коммита. Ручная простановка — признак того, что хук не установлен.

---

### 42. build.bat из bash/Git Bash: кириллический путь в cmd-батнике молча убивает сборку (СРЕДНИЙ)

**Симптом.** `build.bat`, запущенный из bash-терминатора (`cmd //c "build.bat"`),
отрабатывает `dotnet publish`, копирует tessdata/x64/x86 — и умирает на копировании
`docs\images\ВПРОИЗВОДСТВО.png` с exit code 1. В выводе ни одного сообщения об ошибке,
ZIP не создаётся, повторный запуск падает ровно там же.

**Причина.** cmd парсит батник в OEM-кодировке (cp866), а файл сохранён в UTF-8:
кириллический литерал в пути внутри батника не совпадает с реальным именем файла.
`copy /y` не находит источник, `if %errorlevel% neq 0 exit /b 1` молча завершает bat;
само сообщение cmd («Системе не удается найти указанный путь») теряется при
перекодировании вывода в bash. В PowerShell и CI проблема не воспроизводится.

**Решение.** `chcp 65001 >nul` в шапке самого `build.bat` (сразу после `@echo off`):
кодовая страница меняется до первого кириллического литерала, и тот же cmd дальше
парсит батник в UTF-8. Комментарий над `chcp` — только ASCII, чтобы cmd не встретил
не-ASCII байты раньше смены страницы. Починено в `build.bat` 2026-09-22: контрольная
сборка из чистого bash (`cmd //c ".\build.bat"`) даёт exit 0 и ZIP — обёртка больше не нужна.

**Правило.** Для релиза RELEASE_PROCESS рекомендует прямые команды вместо `build.bat`
(он в конце делает `start ""` приложения). Шапка `chcp 65001` в `build.bat` обязательна
и не удаляется: без неё bat снова молча умирает из bash/CI на копировании штампа.

---

### 43. Тест с местным временем автора роняет CI в другом поясе (ВЫСОКИЙ)

**Симптом.** Локально 2402/2402 зелёные, а CI-релиз падает на шаге Test:
`DeviceLastSeenHintTests.Yesterday_ShowsLocalTime` ожидал «10:10» — литерал,
верный только в поясе автора (+03). Раннер GitHub — UTC → рендер «07:10» → красный.

**Причина.** `DeviceLastSeenHint.Text` рендерит локальное время машины
(`ToLocalTime()`) — по дизайну (админ смотрит чип «последняя связь» в СВОЁМ
времени). Тест же строил ожидание от фиксированного `+03:00` в строке даты:
на машине в другом поясе ожидание и рендер расходятся. Локальный полный прогон
такой тест не ловит никогда — прогон идёт в том же поясе, что и написание.

**Решение.** Оба `DateTimeOffset` строить от `TimeZoneInfo.Local` (инстанс —
его собственное смещение, ожидание «вчера 23:59» стабильно в любом фиксированном
поясе). Общее правило: в тестах времени литерал смещения не должен кодировать
пояс автора; ожидание выводится по построению, а не хардкодится. Поймано
релизным CI-прогоном v3.53.0 (единственный красный из 2402).

**Правило.** CI-гейт релиза обязан быть зелёным ДО пуша тега, когда это возможно;
зонно-чувствительные тесты проверять глазами на CI-поведение (UTC), а не только
локально. Рантайм-код «локальное время машины» — легитимен, ломаются только тесты.

### 44. «Оптимизация под отключённые анимации» молча отключает применение темы (ВЫСОКИЙ)

**Симптом.** После обновления до 3.53.0 на «некоторых устройствах» приложение
осталось в дефолтной палитре `Brushes.xaml`: у тёмных пользователей — светлый
контент с тёмным сайдбаром и панелью «ИТОГО» (светлые дефолты неотличимы от
светлой темы, виден только сайдбар). На машинах разработки не воспроизводится.

**Причина.** `ThemeService.ApplyTheme` создаёт кисть slow-path **в старом
цвете** — «чтобы анимация интерполировала от старого к новому» — а цвет двигает
только `BeginAnimation`. Коммит a11y (ad39a0d) добавил gate
`animate = … && !Motion.ReducedMotion` (системная настройка «отключить
анимации», `ClientAreaAnimation=false`): на таких машинах ветка анимации
отключилась, и кисть навсегда осталась в старом цвете. Взаимодействие двух
правильных по отдельности правок — гейт и «стартовый цвет для интерполяции».

**Решение.** Без анимации кисть создаётся сразу в целевом цвете:
`(animate && oldColor.HasValue) ? old : new`. Страж —
`ThemeApplyTests.ApplyTheme_SetsBrushesToTargetColors_WithoutAnimation`:
прогоняет `ApplyTheme(TimeSpan.Zero)` в обе стороны и проверяет `Surface`/`SidebarBg`
в целевых цветах; проверен на откате фикса — ловит баг.

**Правило.** Любая ветка «если анимация отключена — делаем без анимации»
обязана гарантир��вать конечное состояние тем же способом, что и анимированная
(у анимации есть `To=`; у не-анимации ничего нет). Аудит: искать пары
`BeginAnimation` + условный гейт вокруг создания начального значения.

---

### 45. Deadlock-класс «фон ↔ UI»: обе половины условия и аудит 2026-10-01 (ВЫСОКИЙ)

**Где:** фоновые события → UI (`UpdateService`/`FireUpdateDetected`, `ToastService`, `AiAssistantViewModel.Streaming.InvokeOnUi`, `FixedDocumentBuilder`) и синхронные ожидания на UI-потоке (`.Result`, `.Wait()`, `SynchronizationContext.Send`).

**Что может случиться.** Deadlock этого класса требует ЦИКЛА: UI-поток синхронно ждёт фоновую работу, а та — UI-поток (блокирующий `Dispatcher.Invoke` на неперекачиваемый dispatcher). Один конец цикла без другого не виснет. История: v3.54.1 — сеттеры `UpdateService` делали блокирующий `Invoke` с threadpool-нити, а STA-воркер тестов между запросами стоял в `Queue.GetConsumingEnumerable()` — вечный вис полных прогонов (фикс: idle-pump `PushFrame` в воркере + `BeginInvoke` в сеттерах).

**Аудит (2026-10-01, обе половины чисты; что проверено и почему):**
- *Первая половина (фон → UI).* `MainWindow.OnUpdateDetected` — sync `Dispatcher.Invoke`, но событие `UpdateDetected` пожарится ВСЕГДА на UI-потоке (оба источника — continuations через `ConfigureAwait(true)` от DispatcherTimer/стартапа/кнопки) → инлайн, ожидания нет; инвариант зафиксирован в XML-доке события. `FixedDocumentBuilder` использует `Dispatcher.CurrentDispatcher` — dispatcher САМОЙ вызывающей нити, Invoke на нём инлайн по определению. AI-стриминг `InvokeOnUi(wait:true)` — единственный настоящий блокирующий Invoke с фоновой нити: безопасен, пока ВСЕ `SendMessageAsync` — `await` (sync-over-async на UI его и убьёт). `ToastService` — само-маршалинг `DeferToUiThread` (см. ниже).
- *Вторая половина (UI → фон).* Поиском по продакшену: ноль `.Wait()`, `GetAwaiter().GetResult()`, `SynchronizationContext.Send/Post`, `WaitOne`, `Task.WaitAll/Any`, `Thread.Join`, `SpinUntil`. Оба `.Result` (`AdminPanelControl.RefreshAsync`, `AiApiKeyDialog.BtnTestKeys_Click`) — post-await чтения УЖЕ завершённых тасков (не блокируют). `Thread.Sleep` ×3: FontSelfInstall (в `Task.Run`), `WatchdogService.ExtractWithRetry` (ждёт внешний AV-лок, bounded 250/750/1500 мс — freeze-класс перед рестартом, не deadlock), AppSettingsService device-id (ждёт другой процесс). Тесты: `WpfTestHelper.RunOnSta` — timeout 30 с + `ReplaceWorker` — любой вис становится красным тестом, а не вечным hang'ом.
- *Найденный и исправленный баг:* `NotifyIfMissingOnPortable` из `Task.Run` → `ShowToast` → VerifyAccess → исключение тонуло в catch → тост «Скачать VC++» никогда не показывался. Фикс — `ToastService.DeferToUiThread` во всех публичных точках входа: фоновый вызов ставит `BeginInvoke` на dispatcher владельца и возвращается (UI-вызовы инлайн, рекурсии нет — на UI CheckAccess()==true). Страж `DependencyCheckerServiceTests.NotifyIfMissingOnPortable_FromBackgroundThread_QueuesToastOnUiThread`.

**Правило.** Никогда не создавать второй конец цикла: (1) новый fire-site события с фонового потока — marshal'ить САМ FIRE (`BeginInvoke(() => Fire...)`), не полагаясь на Invoke подписчика; (2) UI-потоку — только `await`, никаких `.Result`/`.Wait()` на тасках, зависящих от UI (модальные `ShowDialog` и idle-pump воркера качают dispatcher — блокирующий Invoke обслуживается); (3) сервис, трогающий UI, маршализует себя в точке входа (`DeferToUiThread`, сеттеры `UpdateService`), а не требует дисциплины от каждого вызывающего; (4) правка, добавляющая любой из этих паттернов, обязана пройти обе половины аудита.

---

### 46. Пароль админ-панели вшит в сборку и уже опубликован: принятый риск, а не защита (СРЕДНИЙ — ПРИНЯТЫЙ РИСК)

**Где:** `AppSettingsService.cs` — `EmbeddedAdminPassword` и `VerifyAdminPassword`; вход в панель: `AdminPasswordWindow`, `TitleBarControl`, `MainWindow.AI`, `MainWindow`. Рядом — вшитый токен gist: `MosquitoNetCalculator.csproj` (target `GenerateOfficeReportToken`) → `OfficeReportService`.

**Состояние (аудит 2026-10-02):** пароль `AZ123123Az` лежит константой в сборке, проверка — обычное `==`, без задержки и счётчика попыток. Значение **уже опубликовано** и лежит в публичной истории минимум дважды: `OfficeAdminPasswordTests.cs` (`EmbeddedAdminPassword_IsNewOwnerPassword`) и `CHANGELOG.md` (v3.53.1). Поэтому замена константы на хеш ничего не скрывает — секрет остаётся grep-абельным.

**Почему принято как риск.** Панель закрывает только UI (напоминания, ручная очистка дублей); реальная запись в gist идёт автоматически при старте и по планировщику (`MainWindow` → `OfficeReportService.SendReportAsync`) с токеном, вшитым в ту же сборку. У кого есть бинарь — уже имеет доступ к gist без пароля. `FixedTimeEquals` и lockout в локальном однопользовательском приложении модель угроз не меняют: тайминг-атака требует кода в процессе, а блокировка бьёт по менеджеру офиса, забывшему пароль.

**Правило.** Пароль панели — дверца от случайного клика, а не граница безопасности; не считать его защитой офисных данных и не «укреплять» хешем/lockout ради вида. Настоящая граница — вынос токена gist из сборки (ввод один раз на ПК, хранение через DPAPI) и/или локальный override пароля через `settings.json` по образцу override'а токена (`OfficeReportService` читает settings раньше вшитой константы).

### 47. Обрезание («зажёвывание») чисел слева и шапок в DataGrid: tabular-шрифт, капс шапок и MinWidth (ВЫСОКИЙ)

**Где:** `OrderItemsControl.xaml`, `DataGridColumnAutoSizer.cs`, `MainWindow.GridColumns.cs`, `MainWindow.Totals.cs`.

**Симптом.** В таблице позиций заказа («Позиции заказа») число в колонках с правым выравниванием («СУММА», «ЦЕНА») обрезается слева (зажёвывается первая цифра: вместо `1 579,40` отображается `. 579,40` или `! 579,40`). Одновременно заголовок короткой колонки вроде «Площ./Дл.» превращается в `ПЛОЩ./...` с многоточием при стандартной ширине окна (1200 DIP) или при минимальной (1000 DIP).

**Причина.** Наложение трёх факторов:
1. *Шапки в капсе vs строчные замеры.* Заголовки DataGrid выводятся через `UppercaseHeaderTemplate` в верхнем регистре (`"ПЛОЩ./ДЛ."`), но `DataGridColumnAutoSizer` и тесты производили замер по исходным строкам (`"Площ./Дл."`), давая заниженную ширину (71.3px вместо реальных 84.9px). Объявленный в XAML `MinWidth="70"` был меньше ширины капса шапки.
2. *Табличные моноширинные цифры (`NumeralAlignment="Tabular"`) и правое выравнивание.* Шрифт Inter в режиме Tabular делает цифры моноширинными (цифра `1` становится шире пропорциональной единицы на ~2.5px). Число `1 579,40` с учётом паддингов ячейки (`14,0,6,0`) и межэлементных отступов требует минимум 76px. При узком `MinWidth="70"` ячейка клиппирует контент: правое выравнивание фиксирует правый край числа, выталкивая левый край за пределы видимой области ячейки (в координаты `-5.5px`), срезая цифру `1`. При суммах `31 382,50` и выше дефицит достигает 18+ px.
3. *Пропуск пересчёта при изменении строк.* Метод `RecalculateOrderGridColumnWidths()` вызывался только при добавлении/удалении строк (`CollectionChanged`), но НЕ вызывался при редактировании размеров, количества, монтажа или цен в существующих строках (`ExecuteUpdateTotal`), а также отсутствовал в `MainWindow_Loaded`.

**Решение.**
1. В `OrderItemsControl.xaml` повышены безопасные полы `MinWidth` колонок с запасом под капс и четырёх-/пятизначные суммы:
   - `Сумма`: `95` (было 70)
   - `Цена`: `85` (было 70)
   - `Площ./Дл.`: `90` (было 70)
   - `Монтаж`: `78` (было 60)
   - `Ширина`: `76` (было 70)
   - `Высота`: `74` (было 70)
   - `Кол-во`: `70` (было 55)
   - `№`: `38` (было 32)
   Суммарная ширина таблицы составляет 827 DIP, что с огромным запасом укладывается в окно 1000 DIP (и стандартное 1200 DIP).
2. В `MainWindow.GridColumns.cs` замер заголовка переведён на `UpperHeader(header)` (через `ToUpperInvariant()`), а паддинг контента `contentPad` для числовых колонок поднят до 28–30px с учётом веса SemiBold/Medium и моноширинности цифр.
3. Добавлен вызов `RecalculateOrderGridColumnWidths()` в `MainWindow_Loaded` и в `ExecuteUpdateTotal()`.
4. Автотесты-стражи в `OrderGridPresenterTests`:
   - `Позиции_ОбъявленныйMinWidthКолонок_ВмещаетПодписьШапки` (проверяет все колонки `OrderItemsControl.xaml` на вместимость подписи в верхнем регистре);
   - `ЧисловыеКолонки_ОбъявленныйMinWidth_ВмещаетЧетырехзначныеСуммы` (проверяет вместимость сумм и цен).

**Правило.** В любой таблице с капсом в шапке и моноширинными (Tabular) числами:
(1) замерять шапку строго в том регистре, в котором она рендерится (`ToUpperInvariant()`);
(2) учитывать, что моноширинная единица в Tabular шире обычной пропорциональной;
(3) правое выравнивание при нехватке ширины срезает число СЛЕВА (старшие разряды), делая число искажённым без визуального намёка на ошибку — поэтому объявленный `MinWidth` числовой колонки обязан гарантировать показ чисел максимального ожидаемого порядка;
(4) пересчитывать авторазмеры колонок не только на изменение списка, но и при смене значений в строках.

---

### 48. Примечания: редактор с форматированием поверх хранимой разметки — цикл модель↔документ, вставка и drop (СРЕДНИЙ)

**Где:** `Controls/SidebarControl.xaml(.cs)`, `Services/NotesDocumentBuilder.cs`, `Services/NotesMarkupWriter.cs`, `Themes/InputStyles.TextBox.xaml`.

**Симптом (жалоба владельца).** «Я ставлю жирный и вижу **12141**» — разметка показывалась пользователю прямо в поле; отдельная область «Предпросмотр:» рвалась (свой шрифт и интервал внутри карточки).

**Почему маркеры были видны.** Поле было обычным `TextBox`, а формат хранился ЛЁГКОЙ РАЗМЕТКОЙ прямо в строке (`**жирный**`, `*курсив*`, `[color=#RRGGBB]…[/color]`, `- ` в начале строки). Кнопки тулбара вставляли маркеры в текст — иначе формат было не задать, а скрыть подстроку внутри `TextBox` невозможно: у него нет модели форматирования.

**Решение.** Поле стало `RichTextBox`; разметка осталась ЕДИНСТВЕННЫМ хранимым форматом (её читают печать КП, PDF и сохранённый заказ — обратная совместимость не тронута), а редактор конвертирует её в обе стороны: `NotesDocumentBuilder.Build` (markup → `FlowDocument`) и `NotesMarkupWriter.ToMarkup` (`FlowDocument` → markup). Кнопки применяют формат к выделению (`EditingCommands.ToggleBold/ToggleItalic/ToggleBullets`, `TextSelection.ApplyPropertyValue`), отдельный предпросмотр удалён — редактор и есть предпросмотр.

**Ловушки (каждая закрыта тестом):**
1. *Смена форматирования НЕ поднимает `TextChanged`.* Синхронизация только по `TextChanged` оставила бы заказ без формата, который пользователь видит на экране. Поэтому модель обновляется ещё и после каждой команды, и на `LostFocus`; Ctrl+B/Ctrl+I перехватываются и идут тем же путём (встроенные команды модель не трогают), Ctrl+U заглушён — подчёркивание формат не хранит.
2. *Цикл «модель → документ → модель».* Программная перестройка документа поднимает `TextChanged`, а запись в `ClientInfo.Notes` — `PropertyChanged`; без флага `_syncingNotes` получается цикл. Тот же флаг гасит эхо собственной записи.
3. *Вставка из Word И ПЕРЕТАСКИВАНИЕ заносит чужие атрибуты* (шрифт, размер, подчёркивание), которых формат не знает — при сохранении они молча исчезли бы. Framework поднимает ОДНО И ТО ЖЕ событие `DataObject.Pasting` и на Ctrl+V, и на drop (`DataObjectPastingEventArgs.IsDragDrop`), поэтому фильтр `NotesPastingFilter` (internal static — его зовёт и тест) один на оба входа; присвоение `e.DataObject = new DataObject(UnicodeText, …)` заодно перевыбирает `FormatToApply` на единственный формат нового объекта. ОТДЕЛЬНЫЙ обработчик `Drop` ЗАПРЕЩЁН: он получил бы `DragEventArgs` вместо выбранного формата и превратил бы родной перенос выделения внутри редактора (Move без дублирования) во вставку копии. Payload без текста (картинка, файл) фильтр отменяет (`CancelCommand`), а `PreviewDragOver` гасит эффекты ДО дропа — иначе курсор обещает вставку, которой не будет. Страж — `SidebarNotesDropTests` (4): дроп-шов через `TextEditorCopyPaste._DoPaste(isDragDrop: true)` (reflection; `RaiseEvent(DropEvent)` без визуального дерева падает с NRE в `TextEditorDragDrop.OnDrop`, а окно `Show()` — ловит крест-поточную флакающность общего STA-воркера).
4. *Цвет темы нельзя писать тегом.* Writer сравнивает эффективный цвет Run'а с цветом редактора (`RtfNotes.Foreground`): унаследованный цвет темы тега не получает, иначе каждый обычный Run уезжал бы в `[color=…]` текущей темы.
5. *Дробление текста на Run'ы.* WPF дробит текст как угодно (в т.ч. по символу); без слияния соседних кусков с общим форматом в заказе появлялся бы мусор вида «**a****b**».
6. *Список — только настоящий WPF `List`.* Иначе команда «Список» (`ToggleBullets`) и сериализатор говорили бы на разных языках; writer ставит префикс `- ` по `ListItem`.
7. *Пункты списка в `TextRange.Text` не видны* — «Очистить» нельзя делать одним `ClearAllProperties` (структура списка переживёт снятие свойств); чистка собирает текст документа и строит его заново.

**Ограничение формата (было и раньше).** Литеральная звёздочка в тексте («10*20») трактуется как маркер курсива и при перезагрузке съедается: в разметке нет экранирования. Лечится только новым синтаксисом (escape) вместе с парсером, промптом AI и тестами — отдельная задача.

### 49. Токен-рефакторинг молча меняет отступы: имя токена ≠ прежнее значение (СРЕДНИЙ)

**Где:** `Controls/SlopePanelControl.xaml`, `Themes/Tokens.Spacing.xaml`, `Tests/Design/design-token-budget.json`.

**Симптом (жалоба владельца).** «Чуть сломалась UX» в оверлее «Откосы из сэндвича»: карточки слиплись вертикально, шапка таблицы «Позиция/Кол-во/Цена/Сумма» прилипла к заголовку «Материалы», строки материалов сжались.

**Root cause.** Механическая замена литералов на токены подбирала «похожие по духу» имена без сверки значений: `0,12,0,12` (карточки-секции) → `Gap.PanelSection` (16,12 — плюс 16px по горизонтали), карточка «Материалы» → `Gap.BlockLg` (0,0,0,12 — потерян верхний 12), `0,14,0,6` (шапка таблицы) → `Gap.Block` (0,0,0,8 — потерян верхний 14), `0,5,0,5` → `Gap.BlockSm` (10→4), `4,0,4,0` (поле «Цена») → `Gap.InlineSm` (0,0,4,0 — потерян левый 4). FontSize-замены совпали по пикселям, а Thickness-замены — НЕТ: у шрифтов шкала покрывает все используемые размеры, у отступов семантические имена (Block/Inline/Panel) не обязаны совпадать с литералом. Ратчет-бюджет это не ловит: он считает ЛИТЕРАЛЫ, а токен с чужим значением литералом не является.

**Правило.** При замене литерального Margin/Padding на токен сравнивай ЧЕТЫРЕ компонента Thickness, а не имя; нет точного токена — добавь новый в Tokens.Spacing.xaml (имя по семантике места, например `Gap.TableHeader` = 0,14,0,6) и проверь коллизию `x:Key` по всем словарям. Проверка рендером: скриншот до/после + пиксельный diff по зоне панели (харнесс `.tools/_slope-shot/`, скрипты в /tmp/shot-slope2.ps1 + /tmp/pixdiff-fixed.ps1) — глазом «почти одинаково» не отличается от «сломан ритм на 10px».

**Стража нет (сознательно).** Тест «токен X обязан равняться старому литералу места» закрепил бы случайное совпадение в закон; компенсирует ревью diff'а по правилу выше + пиксельный diff харнессом.

### 50. Шлюз, который отвечает 200 на что угодно: адрес FreeLLMAPI без /v1 выглядит как рабочее подключение (СРЕДНИЙ)

**Где:** `ai-settings.json` → `FreeLlmApiEndpoint`, `Services/AiKeyValidator.cs` (`BuildFreeLlmApiChatUrl`/`BuildFreeLlmApiModelsUrl`/`NormalizeFreeLlmApiBase`), `Services/AiAssistantService.cs` (`DescribeEmptyCompletion`), `Services/AiModelCatalogClient.cs` (`IsFreeLlmChatModel`), `Controls/AiApiKeyDialog.xaml(.cs)`.

**Симптом (жалоба владельца).** «В тесте он пишет, что всё ок. А при реальном запросе — ошибка»: диалог настроек показывал «✓ шлюз доступен · 12 мс», а чат отвечал «Все доступные модели недоступны… FreeLLMAPI: модели вернули пустой ответ».

**Root cause.** Поле URL — БАЗОВЫЙ адрес шлюза (Desktop-сборка живёт на `http://127.0.0.1:31415`), а OpenAI-совместимый API у freellmapi смонтирован строго под `/v1` (`app.use("/v1", …)`). Сразу за API-роутерами стоит SPA-fallback `app.use((req,res,next) => { if (path.startsWith("/api/")||path.startsWith("/v1/")||path.startsWith("/v1beta/")) next(); else res.sendFile(index.html); })` — БЕЗ проверки метода. Поэтому `GET /models` возвращал 200 + HTML (старый тест считал любой 2xx успехом → ложное «✓»), а `POST /chat/completions` тоже 200 + HTML → SSE-парсер не видел ни одной строки `data:` → «модели вернули пустой ответ». Каталог `/models` не парсился (нет `data[]`) → в списке оставались 5 встроенных виртуальных моделей, автоанализ давал «0/17». В логе самого шлюза (`%APPDATA%\FreeLLMAPI\logs\freeapi.log`) за время сессии — ни одной строки `[Proxy]`/`[FallbackLoop]`: запросы вообще не доходили до `/v1`.

**Правило.** Адрес локального шлюза — база; API-префикс (`/v1`) добавляет код, а не пользователь (`NormalizeFreeLlmApiBase`), явные `…/v1`, `…/v1beta`, `…/chat/completions`, `…/models` уважаются как есть. Успех проверки подключения — РАЗБИРАЕМЫЙ ответ API (JSON-каталог с `data[]` + живой чат с `choices`), а не код 2xx: у шлюза 200 означает и страницу дашборда. Пустой SSE-поток при 2xx диагностируется по `Content-Type` (`text/html` → «веб-страница, а не API — нужен /v1») и НЕ ретраится.

**Вторая помеха того же случая.** Даже с правильным URL шлюз может не отвечать: `[proxy] Configured → http://127.0.0.1:3067 (source: system(Windows))` + `ECONNREFUSED … via proxy` в его логе — при выключенном системном прокси/VPN upstream'ы шлюза молчат, и «пустой ответ» приходит уже из шлюза. Разбирая такие жалобы, смотри лог и БД шлюза (`freeapi.db`: таблицы `requests`/`server_logs`, `created_at` в UTC!), а не только приложение.

### 51. Карточка уточнения описывала ОДНУ позицию: запрос с двумя размерами выполнялся наполовину (ВЫСОКИЙ — деньги)

**Где:** `Models/AiClarificationForm.cs` (`TryBuildCommands`, `SizeRows`), `Models/AiClarificationSizeRow.cs`, `Services/AiClarificationPrefill.cs`, `Services/AiKeywordLexicon.cs` (`ParseSizeEntries`), `ViewModels/AiAssistantViewModel.Streaming.cs` (интерцепт `AiPlanSafetyPolicy`), `ViewModels/AiAssistantViewModel.Plans.cs` (`SubmitClarificationForm`).

**Симптом (жалоба владельца).** «Скинул ему 2 задачи, он сделал только 1»: на фото две строки заказа — «ПМС Anwis, бел. 1 304x1593» и «ПМС Anwis, бел. 1 724x1593», — а в расчёт попала одна позиция; в чате — «Выполнено 1 из 1 действий».

**Root cause (три слоя, каждый сам по себе достаточен).** (1) Когда в запросе не назван режим Anwis или монтаж, защита «не выдумывай» (`AiPlanSafetyPolicy.Classify`) выбрасывает уже разобранный план и строит карточку уточнения — из ПЕРВОЙ команды: `GetKnownAddItemParams` возвращала `FirstOrDefault(c => c.Type == AddItem).Params`. Даже если модель поняла фото и вернула две команды, вторая исчезала здесь. (2) Сама карточка описывала одну тройку «тип/цвет/мода/монтаж + ширина/высота/количество»: `TryBuildCommand(out AiCommand? command, …)` мог собрать ровно одну команду, а `SubmitClarificationForm` заворачивал её в `AiPlanBuilder.FromCommand` → план из одного шага. Сколько бы размеров ни содержал запрос, заказ получал первый. (3) Предзаполнение брало ПЕРВОЕ совпадение `DimensionRegex.Match(text)` — второй размер не попадал в карточку даже как подссказка.

**Правило.** Карточка уточнения — это ПРЕДПРОСМОТР пользовательского запроса, а не форма добавления одного товара: всё, что запрос назвал позициями, должно доехать до плана. Тип/цвет/режим/монтаж — общие параметры (выбираются один раз), размеры — СПИСОК строк, по команде на строку (`TryBuildCommands` → `AiPlanBuilder.FromCommands`). Защита «не выдумывай» остаётся, но передаёт в карточку ВСЕ разобранные позиции, а выдуманный режим по-прежнему не подставляется (его выбирает пользователь, и он применяется ко всем строкам).

**Ловушки при разборе размеров из текста (`ParseSizeEntries`).** Количество принадлежит СВОЕМУ размеру («4 шт 739х1116», «739х1116 4 шт», «4 739х1116»), а число с другой строки («сетка 700х1400» → «герметик 2 шт») ему не принадлежит; один и тот же размер, продублированный в имени файла и в OCR одного и того же заказа, — это ОДНА позиция (иначе заказ раздувается); слитные цифры `3711217` не разрезаются никогда — такое фото открывает карточку с пустыми размерами для ручного ввода.

**Стражи.** `AiKeywordLexiconTests` (`ParseSizeEntries`), `AiClarificationFormTests` (команда на строку, позиции модели, пустая/сломанная строка, удаление строки), `AiAssistantViewModelOcrCardTests` (карточка с двумя строками из OCR-скриншота → план из двух шагов; две команды модели не схлопываются в одну) и playtest `AiClarificationCardPlaytestTests` — реальная карточка на STA-потоке с темами App.xaml: две строки, видимая «✕» у каждой, клики «＋ Добавить размер» и удаление строки через визуальное дерево. Регрессия ловится только вместе: тест «одна позиция добавляется» проходил и с багом.

**Ловушка самих таких тестов.** Карточка каждого сообщения существует в визуальном дереве ВСЕГДА и лишь свёрнута (Collapsed) через `HasClarificationForm` — поэтому поиск элементов «по всему дереву» находит кнопки невидимых карточек (первый заход дал «две кнопки Добавить размер» на одну форму). Обходи только видимые ветви: свёрнутый элемент не пускает в своих детей.

### 52. «Стекло» вне темы: белая плёнка невидима на белом и съедает контраст (СРЕДНИЙ)

**Где:** `Themes/ButtonStyles.xaml`, `Themes/Brushes.xaml`, `Themes/InputStyles.CheckBox.xaml`.

**Симптом (жалоба владельца).** После «придания кнопкам стекла» интерфейс стал хуже: в светлой теме вторичные кнопки читались как простой текст без границ, выключенный тумблер почти исчез, а залитые кнопки выглядели «молочными».

**Root cause.** Стекло собрали из фиксированных белых alpha-градиентов (`GlassSurface`, `GlassBorder`, `GlassSheen`), а `ThemeService` переключает только `SolidColorBrush`. На белой карточке белая плашка и белая рамка невидимы; на заливке блик 15% поднимает светлоту так, что белый текст на `Accent #3574C3` падает с 4.73:1 до ≈3.6:1 (AA — 4.5:1). Плюс блик лежал на ВСЕЙ поверхности — отсюда «молочная» полоса с шагом 45%.

**Правило.** В WPF нет дешёвого backdrop-blur для отдельного контрола (`BlurEffect` в живом дереве запрещён правилом движения). Стекло делается хромом, а не плёнкой: тематическая плашка (`GhostBg`/`GhostBorder`), 1px спекулярная кромка `GlassSpecularBorder` (рисуется рамкой, не под текстом) и общая вуаль нажатия `GlassPressVeil`. Полупрозрачная накладка не кладётся под текст никогда. Все action-кнопки делят один `GlassButtonTemplate` — иначе hover/press/disabled/focus снова разойдутся по девяти копиям.

**Стражи.** `GlassChromeTests` (нет theme-blind токенов в ButtonStyles, все ссылки на `Glass*` определены, все action-стили делят один шаблон и имеют `FocusVisualStyle`) + пары контраста `TextPrimary/GhostBg`, `OnSuccess/SuccessHover`, `OnDanger/DangerHover` в `ContrastTests`. Разбор — `docs/specs/design-system-v3.53.md §5д`.

---

### 53. Смена темы с не-STA нити «крадёт» кисти: падают не виновник, а следующие 10–30 тестов (ВЫСОКИЙ)

**Где:** `ThemeService.ApplyTheme`/`ToggleTheme`, `MosquitoNetCalculator.Tests/Helpers/TestAppThemes.cs`, `WpfTestHelper.cs`; триггер — unit-тест без STA (`ManualChecklistTests.Check1_ToggleTheme…`).

**Симптом.** Полный прогон выдавал «случайную простыню» из 10–30 падений: `ThemeApplyTests`, `ToastServiceTests`, `AnwisContextMenuBuilderTests`, `SidebarNotesDropTests.Drop_…` — все в `InvalidOperationException: Вызывающий поток не может получить доступ к данному объекту…` внутри `StyleHelper.SealIfSealable` / `Freezable.ISealable.get_IsSealed`, иногда со сбоем хост-процесса. Каждый тест в изоляции зелёный, повторный прогон давал другой набор падений.

**Root cause.** Кисти темы — `DispatcherObject`/`Freezable`: поток, прочитавший или создавший объект первым, становится его владельцем. Тест, зовущий `ThemeService.ToggleTheme()` с нити xUnit, применял тему там же: `ApplyTheme` пересоздавал ВСЕ ~60 цветовых кистей на нити раннера (`sta-diag.log`: `THIEF-DETECTED surfaceOwner=t4 probe=t14`). Дальше STA-воркер получал чужие объекты из `Application.Resources` и падал на первом же запечатывании стиля — а сам виновник оставался зелёным.

**Правило.**
1. `ApplyTheme`/`ToggleTheme` маршалят себя на `Application.Current.Dispatcher` (`Invoke`, не `BeginInvoke`: порядок «флаг → кисти → `ThemeChanged`» обязан остаться атомарным). Мёртвый dispatcher — тихий выход БЕЗ касания ресурсов.
2. Тест, меняющий тему или ресурсы приложения, идёт на общем STA-воркере (`WpfTestHelper.RunOnSta` / `TestAppThemes.RunOnSta`); unit-тест чистого состояния может полагаться на маршалинг, но не создаёт WPF-объекты на нити раннера.
3. `TestAppThemes.HasThemedApplication` детектит чужого владельца `Surface` и пересобирает приложение на воркере (самовосстановление): иначе один «вор» остаётся ядовитым до конца прогона.
4. Кешировать WPF-объекты в тестах только `[ThreadStatic]` (см. `AnwisContextMenuBuilderTests.MenuStyle`): `static readonly Style` переживает замену воркера и валит весь класс.

**Стражи.** `ThemeApplyTests.ToggleTheme_FromNonStaThread_AppliesOnTheUiDispatcher` (без маршалинга красный: `Expected 14, Actual 4`), `TestAppThemesTests`, `WpfTestHelper.ReplaceWorker`.

### 54. Кадр-харнесс: молчаливый промах выбора пункта и счётчик, взятый у отфильтрованного вида (СРЕДНИЙ)

**Где:** `.tools/uiverify.ps1` (`Select-ComboItem`, сцены 03 и 08a–08d), `MainWindow.xaml.cs` (`RefreshNavBadges`), `Controls/OrdersHistoryControl.xaml.cs` (`TotalOrders`).

**Симптом.** Прогон `-Verify` светлой темы дал «расхождение 186 000–194 000 px» на восьми кадрах при ЧИСТОМ логе: 03 — пустые «Тип/Цвет/Цена» и тост «Выберите тип изделия» вместо красной рамки ширины; 08a–08d унаследовали это состояние. Отдельно 06b разошёлся ровно на 2163 px — на плашке «Заказы • N заказов»: в одном прогоне она есть, в другом нет. Тёмная тема при этом дала 16/17 кадров с тем же 06b.

**Root cause — два разных.**
1. `Select-ComboItem` разворачивал список, искал `ListItem` по имени и, НЕ найдя его (попап ещё не развернулся, элемент пересоздан), тихо выходил. Сцена снимала кадр с пустым полем, дальше все последующие кадры наследовали это состояние. Ни ошибки, ни записи в лог.
2. Плашка счётчика заказов считалась по `OrdersGrid.Items` — это ОТФИЛЬТРОВАННЫЙ вид: как только поиск отсекал все строки, `Items.Count` = 0 и плашка исчезала. Проявлялось только после очередного `RefreshNavBadges` (30-секундный таймер или ручное «Обновить»), поэтому один прогон ловил плашку, другой — нет.

**Правило.**
1. Сцена ХАРНЕССА обязана доказать результат действия, а не только факт клика: выбор пункта подтверждается по `SelectionPattern` и повторяется (3 попытки), не подтвердился — сцена падает. Молчаливый no-op в сцене равен подменённому базлайну.
2. Счётчик в ШАПКЕ — это «сколько всего», поэтому берётся загруженное число (`OrdersHistoryControl.TotalOrders`, тот же источник, что у чипа «Найдено: X из Y»), а не `Items` отфильтрованного `CollectionView`. Поиск обязан менять только чип «Найдено», но не плашку.
3. Расхождение >100 000 px при чистом логе — это почти всегда НЕЗАВЕРШЁННОЕ действие сцены (поле осталось пустым), а не косметика. Мелкое расхождение в одном углу — наоборот, ищи один контрол по области из `BASELINE-GATE`.

**Фикстура заказов.** Профиль изолируется давно, а каталог `%APPDATA%\MosquitoNetCalculator\orders` читался живым: любой заказ, сохранённый менеджером, сдвигал номер договора (04a), плашку «Заказы • N» и строки списка (06/06b) — гейт показывал «изменился вид» там, где изменились только рабочие данные. Теперь на время прогона подставляется `.tools/fixtures/orders` (3 заказа), реальный каталог копируется в `%TEMP%\uiverify-orders-<pid>` и возвращается в `finally` с проверкой хеша дерева; хеш ФИКСТУРЫ снимается до/после — сцена не имеет права сохранять заказы. Контрактный номер считается из фикстуры: нет `order_counter.json` — нет и скрытой зависимости (этот файл в коде только объявлен, `GetNextOrderNumber` сканирует заказы).

**Прерывание — самый опасный сценарий.** Ctrl+C/закрытая консоль не проходят через `finally`: в `%TEMP%` остаётся копия реальных данных, а на её месте — фикстура (реальный случай 2026-10-22: остановленный прогон оставил фикстурный `settings.json`, и следующие прогоны честно «восстанавливали» уже его). Поэтому КАЖДЫЙ старт начинается с `Restore-Leftovers`: остатки `uiverify-orders-*`/`uiverify-profile-*` возвращаются на место, а то, что появилось после аварии (заказы, правки настроек), откладывается в `uiverify-orders-aside-*` / `*.pre-recovery-*` и называется в логе — ничего не удаляется молча. Проверка — убить харнесс посреди прогона и запустить следующий: в логе должны быть две строки «прерванный прогон: … возвращены/возвращён».

**Запуск.** Файл харнесса — UTF-8 без BOM, кириллица в нём: Windows PowerShell 5.1 разбирает его как ANSI и падает на парсинге до первой строки, поэтому только `pwsh` 7. Сборка во временный каталог (`dotnet build -o`) обязана содержать ВСЕ зависимости: прерванная сборка оставляет 5 файлов, приложение умирает на `FileNotFoundException: QuestPDF`, а харнесс рапортует «main window not found for pid …».

**Стражи.** `uiverify.ps1 -Theme dark|light -Verify` (по 17 кадров, обе темы), `verify-pixels.ps1`; регрессию счётчика проверяет кадр 06b — в нём поиск без совпадений ОБЯЗАН идти вместе с плашкой.

---

## Риски по категориям

| Категория | Риск | Уровень |
|-----------|------|---------|
| Расчёты | Утечка Anwis-формул на не-Anwis | КРИТИЧНЫЙ |
| Расчёты | Изменение формул без согласования | КРИТИЧНЫЙ |
| Расчёты | Сохранение derived-полей в JSON | КРИТИЧНЫЙ |
| Цены | Потеря пользовательских цен при обновлении | ВЫСОКИЙ |
| КП | Сломанная вёрстка из-за неэкранированных символов | ВЫСОКИЙ |
| КП | Изменение формата без согласования | ВЫСОКИЙ |
| Завод | Неправильные размеры в тексте для производства | КРИТИЧНЫЙ |
| Автообновление | Рассинхронизация версий | ВЫСОКИЙ |
| Автообновление | Неправильный SHA-256 в releases.json | ВЫСОКИЙ |
| Данные | Потеря заказов при миграции путей | ВЫСОКИЙ |
| UI | Краш при переключении темы | СРЕДНИЙ |
| UI | `Width="Auto"` колонки не растёт при наборе (`LostFocus` без `PropertyChanged`) | СРЕДНИЙ |
| UI | Программный MinWidth колонки перезаписывает XAML-минимум; кап содержимого Auto-колонки (§33) | ВЫСОКИЙ |
| UI | Минимум колонки «впритык» к подписи (ноль запаса): шапка режется многоточием при объявленном MinWidth (§33) | СРЕДНИЙ |
| UI | DataGridTextColumn SelectAll race (отложенный BeginInvoke проигрывает первому keystroke, текст дописывается) | СРЕДНИЙ |
| UI | `{Binding Converter={DynamicResource ...}}` — компилируется, краш в рантайме (Converter не DP) | СРЕДНИЙ |
| UI | Неявный стиль базового типа не применяется к производным (стиль `Window` и наследники) | ВЫСОКИЙ |
| UI | Очистка на `Completed`: отмена анимации оставляет элемент в промежуточном состоянии | СРЕДНИЙ |
| UI | Вторая палитра литералами в C# (бейджи/статусы) не видна страху по XAML | СРЕДНИЙ |
| UI | Смена шрифта: «вырожденная» ступень размера даёт скачок высоты чернил (Inter@13: 9→11px) | СРЕДНИЙ |
| UI | Высоту строки таблицы задаёт элемент в клетке: кнопка/тумблер раздувают строку, шкала строк «не действует» | СРЕДНИЙ |
| UI | Дробный размер шрифта (12.5/10.5/11.5): субпиксельная шкала «вытягивает» глиф | СРЕДНИЙ |
| Дизайн | Шкала отступов без стража: токены есть — принуждения нет; счётчик бюджета и детектор литералов разъезжаются на отрицательных значениях (§34) | СРЕДНИЙ |
| UI | Вне-шкальный целый размер (10/15/17/26) мимо токенов ломает иерархию | СРЕДНИЙ |
| UI | Карточка 10 против шапки `10,10,0,0` и карточки-соседа 12 — ступенька на стыке | СРЕДНИЙ |
| UI | Радиусы в C# числами на месте: разметка на токенах, код — вне шкалы и вне стражей | СРЕДНИЙ |
| UI | `Radius.Pill` (999) на широком элементе: WPF не клампит радиус до полусферы — выходит эллипс вместо капсулы | СРЕДНИЙ |
| UI | Симметричный отступ у правого выравнивания: длинные числа слипаются с соседней колонкой | СРЕДНИЙ |
| Тесты | Смок на занятом столе: клик/кадр без доказательства «своего» окна — тихий брак базлайнов (§30) | ВЫСОКИЙ |
| Тесты | Кадр зависит от часов и истории ввода: базлайны гниют раз в сутки (дата в 04a/05), каретка в 03 (§35) | ВЫСОКИЙ |
| UI | Семья шрифта литералом мимо токена: tofu (глиф без MDL2-фолбэка на Win10), опечатка в семье не ловится никем (§31) | ВЫСОКИЙ |
| Обновления | Per-user установка шрифта: GDI держит файлы (перезапись), using закрывает ключ, тесты пишут в реальный HKCU (§32) | ВЫСОКИЙ |
| Обновления | update-log.json не перегенерирован перед релизом (формат секции/BOM/несортированный файл): «Что нового» после обновления пустое (§36) | ВЫСОКИЙ |
| Обновления | Технический разбор из CHANGELOG уезжает в «Что нового»: генератор берёт title/changes из CHANGELOG вместо курированной записи json; битая кодировка заголовка (двойной mojibake) остаётся незамеченной без прогона (§39) | ВЫСОКИЙ |
| Документация | Дата «Last verified» проставляется руками: правка документа и валидатор #7 расходятся, пока кто-то не вспомнит; при правке текста `sync-version.ps1` документ пропускает (§40) | СРЕДНИЙ |
| Документация | Хук даты кладёт в индекс файл целиком: незастейдженные правки уезжают в чужой коммит и исчезают из `git status`; `StartsWith([char]0xFEFF)` не детектит BOM и дописывает его в файл (§41) | ВЫСОКИЙ |
| Данные | SaveSettings глотает ошибки записи: тихая потеря маркеров в settings.json; в тестах каталог обязателен заранее (§37) | СРЕДНИЙ |
| UI | Попап в шаблоне: не-`Calendar` ребёнок `PART_Popup` молча заменяется своим календарём без стиля; клетки создаёт код — нужны `CalendarDayButtonStyle`/`CalendarButtonStyle` (§38) | ВЫСОКИЙ |
| Доступность | Кнопка без UIA-имени: Диктор читает глиф, UIA-Invoke невозможен | СРЕДНИЙ |
| Сборка | Удалённый из шапки `build.bat` `chcp 65001` возвращает тихий exit 1 из bash/CI: cmd парсит батник в cp866 и не находит путь ВПРОИЗВОДСТВО.png (§42) | СРЕДНИЙ |
| Тесты | Хардкод смещения автора в тестах времени: локально зелёный, CI в UTC красный — ожидание строить от `TimeZoneInfo.Local`, не литералом (§43) | ВЫСОКИЙ |
| Тема | Ветке «без анимации» нужен свой путь конечного состояния: кисть без `BeginAnimation` остаётся в стартовом цвете — на машинах с выключенными анимациями тема не применялась (§44) | ВЫСОКИЙ |
| UI | Deadlock-класс «фон ↔ UI»: новый фоновый fire-site или sync-over-async на UI (`.Result`/`.Wait`) — цикл и вечный вис; наивный Invoke вместо marshal'а fire/choke-point (§45) | ВЫСОКИЙ |
| Безопасность | Пароль админ-панели вшит и опубликован (тесты/CHANGELOG): закрывает только UI, а gist-запись идёт автоотправкой с вшитым токеном — укреплять хешем/lockout бессмысленно (§46) | СРЕДНИЙ |
| UI | Обрезание («зажёвывание») чисел слева и шапок в DataGrid: tabular-шрифт, капс шапок и MinWidth (§47) | ВЫСОКИЙ |
| UI | Примечания: смена формата не поднимает `TextChanged` — модель останется без правки, которую видно на экране; цикл модель↔документ и чужие атрибуты при вставке и drag&drop (§48) | СРЕДНИЙ |
| UI | Токен-рефакторинг подбирает токены по имени, не по значению: Thickness меняется молча, ратчет-бюджет литералов это не видит (§49) | СРЕДНИЙ |
## Source files

- `MosquitoNetCalculator/Models/OrderItem.cs`
- `MosquitoNetCalculator/Models/AnwisSize.cs`
- `MosquitoNetCalculator/Controls/OrderItemsControl.xaml`
- `MosquitoNetCalculator/Helpers/DataGridColumnAutoSizer.cs`
- `MosquitoNetCalculator/MainWindow.GridColumns.cs`
- `MosquitoNetCalculator/Services/PriceService.cs`
- `MosquitoNetCalculator/Services/UpdateService.cs`
- `MosquitoNetCalculator/Services/WatchdogService.cs`
- `MosquitoNetCalculator/Services/PrintService.cs`
- `MosquitoNetCalculator/Services/ThemeService.cs`
- `MosquitoNetCalculator/Services/AppSettingsService.cs`
- `MosquitoNetCalculator/Helpers/Motion.cs`
- `MosquitoNetCalculator/Themes/MiscStyles.xaml`
- `MosquitoNetCalculator/Themes/DataGridStyles.xaml`

---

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

2026-10-23 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-22 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-21 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-20 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-19 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-18 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-12 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-11 (v3.55.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-11 (v3.55.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-08 (v3.55.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-08 (v3.54.3) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-06 — §49 токен-рефакторинг: замена литералов на Gap-токены по имени молча изменила отступы SlopePanel (правило сверки 4 компонентов Thickness + пиксельный diff).
2026-10-06 — §48 примечания: редактор с форматированием поверх хранимой разметки (SidebarControl, NotesDocumentBuilder/NotesMarkupWriter); барьер «как текст» расширен на drag&drop (NotesPastingFilter, PreviewDragOver).
2026-10-05 (v3.54.3) — §47 DataGrid tabular-числа и капс шапок (OrderItemsControl.xaml, DataGridColumnAutoSizer).

2026-10-04 (v3.54.3) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-01 (v3.54.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-30 (v3.53.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-27 (v3.53.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-24 (v3.53.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-23 — §18 скорректирован: текст «На завод» и его тесты удалены вместе с кнопкой (v3.54); заводские размеры (−20 мм) остаются в модели Anwis и объяснении режимов — при работе в «заводской» зоне не путай удалённый генератор текста с живой размерной моделью.

2026-09-22 (v3.53.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-21 (v3.53.0) — хвост 3.40.0–3.43.2 переписан пользовательским языком, заголовок 3.41.0 восстановлен из двойного mojibake, порог стража опущен до 3.40.0 (страж покрывает журнал целиком), вычищен и releases.json 3.40.0–3.43.0; §39.

2026-09-21 (v3.53.0) — хук даты «Last verified» кладёт в индекс только свою строку (сценарий staged+unstaged больше не утаскивает чужие правки), BOM-детект исправлен в обоих скриптах; §41.

2026-09-21 (v3.53.0) — запись 3.53.0 в update-log.json переписана пользовательским языком, генератор больше не затирает курированный текст, страж `UpdateLogVoiceTests`; §39.

2026-09-20 (v3.53.0) — релизная подготовка: CHANGELOG датирован, update-log.json перегенерирован; §36–§37.

2026-09-21 (v3.53.0) — календарь DatePicker тематизирован целиком (клетки дня/месяца, хром попапа); §38.

2026-09-14 (v3.53.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.52.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.51.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-11 (v3.50.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-06 (v3.49.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.7) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.6) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.4) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-27 (v3.47.4) — auto-synced from csproj (sync-version.ps1, CONTROL#13).


2026-08-20 — maintenance pass (CONTROL#13): дата верификации синхронизирована с git-историей; содержимое сверено с текущим состоянием (v3.47.3, 1511/1511 tests pass).

2026-07-22 (v3.47.3 — URGENT bugfix per-linear-meter legacy JSON для Отлив/Козырёк:
строгий `isLegacyLoad` детектор + sign-flip exclusion для per-linear-meter +
5 регрессионных тестов. **1253/1253 tests pass**.)
