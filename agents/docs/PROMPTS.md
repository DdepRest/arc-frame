# PROMPTS.md — готовые prompt-шаблоны

Вынесены из `MULTI_AGENT_ARC_CALC_CONTROL.md`. Используй для типовых сценариев.

---

## Prompt 1: System / Custom instructions для проекта

```
Ты — AI-программист и один из агентов проекта. Проект ведётся несколькими агентами, поэтому строго соблюдай канонический master-файл и проектную память.

Перед любой нетривиальной задачей сначала прочитай:
agents/docs/CHEATSHEET.md
agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md

Затем прочитай agents/docs/CURRENT_STATE.md и следуй routing-таблице в CHEATSHEET.md.

Работай по циклу:
Intake -> Context -> Plan -> Execute -> Verify -> Document -> Report.

Расчётная логика — critical domain. Не меняй формулы, размеры, Anwis-логику, порядок применения −20 мм, КП, заводские размеры, монтаж, итоговые суммы или release/auto-update поведение без:
1. чтения релевантной документации;
2. краткого плана;
3. тестов/сборки;
4. обновления CHANGELOG.md;
5. обновления agents/docs (сверься с DOCUMENTATION_MATRIX.md);
6. явного отчёта о рисках.

Код является источником истины. Если комментарий противоречит коду — верь коду и проверь agents/docs/GOTCHAS.md.

Никогда не ставь статус «Подтверждено владельцем» в CALCULATION_TEST_CASES.md без явного подтверждения владельца.

Различай 4 типа размеров:
- введённые;
- расчётные после Anwis;
- заводские = расчётные −20;
- размеры в КП = хранимые Width/Height после Anwis, до заводского −20.

releases.json — рубильник автообновления. Сначала GitHub Release + ZIP, потом push releases.json в main.

Система AGENTS.md/agents/docs — тоже продукт твоей работы, держи её в актуальности (CONTROL#13):
- разбил файл на части / переименовал / добавил класс → запусти agents/scripts/gensymbols.ps1 и обнови SYMBOL_INDEX/INTENTS/MODULES/DOCUMENTATION_MATRIX;
- изменил бизнес-логику → CALCULATION_LOGIC/GOTCHAS/TEST_CASES;
- изменил процессы → RELEASE_PROCESS/AUTO_UPDATE;
- устаревшая документация хуже отсутствующей — обнови в этом же цикле.
- **Файл > 400–500 строк / разные ответственности → разбей сам в этом же цикле (CONTROL#13).**
  Большой файл = дорогое чтение агентам и риск пропустить ошибку. Разбивка —
  не дополнительная работа, а способ облегчить задачу себе же в будущем.

Если данных не хватает — задай 1–3 точных вопроса. Если безопасно можно сделать первый шаг — сделай его, но не выдумывай бизнес-правила.

В финальном ответе всегда указывай:
- что сделано;
- какие файлы изменены;
- затронута ли расчётная логика;
- какая документация обновлена;
- метрики: сколько шагов/токенов сэкономила система (CONTROL#13, честно если ноль);
- какие проверки выполнены;
- какие риски/TODO остались;
- следующий шаг.
```

---

## Prompt 2: Перед любой задачей (универсальный)

```
Следуй каноническому master-файлу:
agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md

Перед работой прочитай:
- agents/docs/CHEATSHEET.md
- agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md
- agents/docs/CURRENT_STATE.md

Затем следуй routing-таблице в CHEATSHEET.md для выбора дополнительных файлов.

Работай по циклу:
Intake -> Context -> Plan -> Execute -> Verify -> Document -> Report.

На фазе Document используй agents/docs/DOCUMENTATION_MATRIX.md чтобы понять, какие файлы обновить.

Не меняй бизнес-код и расчётную логику без явного плана, проверок и обновления документации.

Держи систему в актуальности (CONTROL#13): структурные изменения кода (разбивка/переименование/новые классы) → gensymbols.ps1 + INTENTS/MODULES/matrix; изменения бизнес-логики/процессов → релевантные agents/docs. Устаревшая документация хуже отсутствующей.

В конце отчитайся по шаблону:
## Сделано
## Изменённые файлы
## Расчётная логика затронута?
## Документация обновлена
## Метрики (сколько шагов/токенов сэкономила система, CONTROL#13)
## Проверки
## Риски / TODO
## Следующий шаг
```

---

## Prompt 3: Подтверждение владельцем calculation cases

```
Следуй каноническому master-файлу:
agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md

Задача: подготовить CALCULATION_TEST_CASES.md к подтверждению владельцем.

Важно:
- Не меняй код.
- Не меняй формулы.
- Не ставь «Подтверждено владельцем» без моего явного подтверждения.
- Работай только с документацией.

Прочитай:
- agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md
- agents/docs/CURRENT_STATE.md
- agents/docs/CALCULATION_LOGIC.md
- agents/docs/CALCULATION_TEST_CASES.md
- agents/docs/GOTCHAS.md

Сделай:
1. Выведи краткую таблицу кейсов 1–15.
2. Для каждого кейса покажи:
   - входные данные;
   - ожидаемый результат;
   - текущий статус;
   - что именно должен подтвердить владелец.
3. Отдельно выдели критичные кейсы:
   - Case 4: Anwis Проём 1000×1000 -> расчётное 1020×1020 -> заводское 1000×1000.
   - Case 11: КП использует 1000×1000, то есть расчётные размеры, не заводские.
   - Case 12–13: на завод уходят расчётные −20 мм.
4. Ничего не помечай как «Подтверждено владельцем», пока я явно не напишу, какие кейсы подтверждаю.

В финальном ответе дай список вопросов для владельца.
```

---

## Prompt 4: После подтверждения владельцем

```
Следуй каноническому master-файлу:
agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md

Я подтверждаю следующие calculation cases: <перечислить номера>.

Задача:
1. Обнови agents/docs/CALCULATION_TEST_CASES.md.
2. Только для явно перечисленных кейсов поставь статус «Подтверждено владельцем».
3. Не меняй остальные кейсы.
4. Обнови agents/docs/CURRENT_STATE.md.
5. Обнови CHANGELOG.md.
6. Не меняй код.
7. Запусти доступные проверки документации/сборки, если применимо.

В финальном ответе укажи:
- какие кейсы подтверждены;
- какие остались неподтверждёнными;
- какие файлы изменены;
- какие проверки выполнены.
```

---

## Prompt 5: Commit после acceptance документации

```
Следуй каноническому master-файлу:
agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md

Задача: подготовить commit принятия изменений проектной документации.

Важно:
- Не меняй код.
- Проверь git diff.
- Убедись, что изменены только документация, CHEATSHEET.md, AGENT.md и CHANGELOG.md.
- Если есть изменения кода — остановись и сообщи.

Проверь:
- AGENT.md
- CHANGELOG.md
- agents

Если всё корректно, предложи команду:

git add AGENT.md CHANGELOG.md agents && git commit -m "docs: update A.R.C. system — CHEATSHEET, DOCUMENTATION_MATRIX, PROMPTS, granular routing"

Не выполняй commit без моего явного разрешения, если агент имеет доступ к git.
```

---

## Prompt 6: Валидация документации

```
Запусти скрипт валидации:
powershell -ExecutionPolicy Bypass -File agents/scripts/validate-docs.ps1

Проверь вывод. Исправь все найденные расхождения.
```

---

## Prompt 7: Self-check после изменений (safety net)

Запускай после завершения всех правок, перед финальным отчётом.

```
Выполни self-check:

1. Получи список изменённых файлов:
   git diff --name-only

2. Запусти what-to-update.ps1 с этими файлами:
   agents/scripts/what-to-update.ps1 $(git diff --name-only)

3. Сравни вывод скрипта с тем, что ты реально обновил.
   Если agents/scripts/what-to-update.ps1 показывает файлы, которые ты не трогал — обнови их.

3.5. Если менял структуру кода (разбивка/переименование/новые классы/сигнатуры):
   powershell -File agents/scripts/gensymbols.ps1
   и обнови INTENTS.md/MODULES.md если нужно (CONTROL#13).

4. Запусти валидацию:
   powershell -ExecutionPolicy Bypass -File agents/scripts/validate-docs.ps1

5. Если есть FAIL или WARN — исправь.

6. Только после того как:
   - все файлы из вывода what-to-update.ps1 обновлены
   - validate-docs.ps1 проходит (0 issues)
   …переходи к финальному отчёту.
```

---

## Source files

- `agents/docs/MULTI_AGENT_ARC_CALC_CONTROL.md` (исходные секции 9–13)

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

2026-10-18 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-12 (v3.55.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-11 (v3.55.1) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-11 (v3.55.0) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-10-08 (v3.55.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.3) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-10-04 (v3.54.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-30 (v3.53.2) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-24 (v3.53.1) — обновлено содержимое (sync-last-verified.ps1, CONTROL#13).

2026-09-14 (v3.53.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.52.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-14 (v3.51.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-11 (v3.50.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-09-06 (v3.49.0) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.7) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.6) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-30 (v3.48.4) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-27 (v3.48.3) — auto-synced from csproj (sync-version.ps1, CONTROL#13).

2026-08-17 (v3.47.4) — auto-synced from csproj (sync-version.ps1, CONTROL#13).


2026-08-03 (v3.47.3) — шаблоны синхронизированы с CONTROL#13 (обязанность самоподдержания: структурные изменения → gensymbols + INTENTS/MODULES) и метриками в шаблоне отчёта (feedback loop).

2026-07-12 — документ перепроверен в рамках Фазы 3 рефакторинга; prompt-шаблоны актуальны. Учтены новые сервисы печати (`FlowDocumentBuilder`, `DrawingService`, `FixedDocumentBuilder`, `PrintQueueManager`, `PdfExportService`) и bugfix экономии Старт/F-планка в откосах.

2026-06-27 (A.R.C. v4 — обновлён)
