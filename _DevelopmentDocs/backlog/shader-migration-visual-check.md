# Optional shader migration visual check

Backlog ID: `PM-MIG-001`. Priority: P4, optional candidate. Статус: planned; только intake из Tech Art Digest 30.12, без реализации или запуска.

## Основание и применимость

[Пост автора ShaderPort](https://discussions.unity.com/t/released-shaderport-built-in-to-urp-converter-for-your-own-shaders-effects-and-materials/1744357) описывает preflight, dry-run diff, before/after кадры с NVIDIA FLIP и per-item rollback. Автор сообщает о внешнем корпусе из 116 шейдеров: 100 сконвертированы, 74 визуально сходны. Это авторская оценка; указанную для отдельного внутреннего корпуса границу FLIP ≤ 0.07 не переносить в наш acceptance gate.

Полезен небольшой опциональный visual check пользовательской миграции: одна сцена, одна камера и один shader/material либо эффект. Pipeline/владелец проекта отвечает за преобразование и откат. PerfMeter может связать результаты с существующими `PM-REN-001` context и `PM-CI-001` session IDs, когда они доступны на поддержанном target. Before-кадры могут поступать из внешнего workflow; запуск PerfMeter в Built-in не требуется, его поддержка не добавляется.

В [PM-OPT-001](roadmap.md#pm-opt-001-bounded-offline-quality-and-timing-search) уже предусмотрены frozen reference, quality receipts и ручной выбор. Этот slice добавляет только migration diff, per-item решение и rollback evidence. При реализации расширять используемый проектом visual-check инструмент; отдельная общая test-инфраструктура и установка коммерческого ShaderPort не входят в задачу.

## Минимальный будущий workflow

1. **Preflight/dry-run.** Зафиксировать исходные shader/material/settings hashes, Unity/SRP versions и точный список затрагиваемых файлов. Подготовить читаемый diff без изменения assets, причину automatic/manual/unsupported для каждого item и отдельный backup/rollback reference. Применение миграции остаётся явным действием владельца Pipeline.
2. **Сопоставимые кадры.** Записать для before и after одинаковые input scene, camera transform/projection, lights, exposure mode и EV, project color space, image encoding/tonemapping policy и actual render resolution. Закрепить время/seed и warm-up/history policy для временных эффектов. Не угадывать отсутствующие параметры. Несопоставимый контекст даёт `inconclusive` либо ручной случай с объяснением.
3. **Визуальная оценка.** Использовать сохранённые before/after изображения, согласованное color/HDR преобразование и закреплённые FLIP version/settings. Сохранить FLIP summary и heatmap. Порог и способ агрегирования выбрать до сравнения; score дополняет ручной просмотр. Визуальное совпадение не доказывает performance parity или покрытие motion/temporal/device случаев.
4. **Решение по item.** Сохранить JSON receipt со ссылкой на diff и статусом `pass`, `manual`, `failed`, `inconclusive` или `skipped`. Намеренные отличия освещения между pipelines, unsupported shader/effect и отсутствующий baseline остаются явными ручными/неполными случаями. Низкий score сам по себе не разрешает массовый auto-accept.
5. **Per-item rollback.** По отдельному явному действию восстановить только item и его заранее объявленную группу зависимостей. Перед откатом проверить, что текущие hashes соответствуют результату миграции; при последующих пользовательских правках остановить откат и передать конфликт на ручной разбор. Общий reset проекта и перезапись чужих изменений исключены.

## Состав компактной JSON receipt

- `run_id`, `item_id`, tool/Unity/SRP versions и optional существующий `session_id`; отсутствие session не заменять вымышленным ID.
- Source/result hashes, before/after context и ссылки на изображения с их hashes.
- `diff_ref`, точный список изменяемых файлов и backup/rollback reference.
- FLIP version/settings, summary, ссылка на heatmap, заранее выбранный threshold и полнота доступных данных.
- Per-item status/reason, ручное решение и, если откат выполнялся, его фактический результат и восстановленные hashes.

Это требования к небольшому sidecar report, не новый обязательный runtime/bundle schema. Точный формат согласовать с используемым visual-check workflow перед реализацией.

## Готовность будущего slice

- Доказать один повторяемый before/after случай; отдельно показать, что намеренная визуальная ошибка обнаруживается заранее выбранным критерием.
- Missing baseline, несовпадающий context и ручной shader-case отражаются в receipt без ложного `pass` или численного нуля вместо missing score.
- Per-item rollback возвращает исходные hashes, сохраняя посторонние правки; конфликт при изменённом после миграции item остаётся ручным.
- Сохранить diff, пару кадров, heatmap и receipt в пределах заранее установленного output budget. Использовать существующие результаты при совпадающих входах; новые perf-замеры и F5 DLSS ради этого slice не требуются.
