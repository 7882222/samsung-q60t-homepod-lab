# Происхождение и лицензии

- **airplay-fox**, Pritesh Kedar: https://github.com/priteshkedar789/airplay-fox — основа C# протокола AirPlay. MIT, уведомление сохранено в `src/tv-airplay/LICENSE.airplay-fox` и корневом LICENSE. Адаптация включает совместимость со старой средой, ALAC, цифровой захват и управление на телевизоре.
- **airplay2-sender-cpp**, akustikrausch: https://github.com/akustikrausch/airplay2-sender-cpp — контрольный передатчик и источник сравнения формата ALAC/порядка протокольных сообщений. Весь репозиторий и готовые исполняемые файлы не включены.
- **Free My TV** (https://github.com/simbasjungles/free-my-tv) — внешний проект оболочки; полный исходный код и пакеты не включены. Дополнения используют его интерфейсы Data/Prefs и DOM.
- **BouncyCastle.Cryptography** и **plist-cil** — зависимости NuGet; их лицензии применяются отдельно. Пакеты и бинарные зависимости не включены.
- Исследование root опиралось на публичные tiz0wn и другие проекты; индивидуальный установщик, firmware-specific патчи и образы не включены.

Это независимый исследовательский проект. Он не является продуктом Samsung или Apple и не утверждает одобрения с их стороны.

- `recovery/vendor-window.bin` — небольшой оригинальный фрагмент ПО Samsung (1024 байта). Не подпадает под MIT-лицензию исходного кода проекта; см. recovery/README.md.
