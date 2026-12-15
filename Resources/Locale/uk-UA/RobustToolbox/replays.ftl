# Команди відтворення

cmd-replay-play-desc = Відновити відтворення запису.
cmd-replay-play-help = replay_play

cmd-replay-pause-desc = Призупинити відтворення запису
cmd-replay-pause-help = replay_pause

cmd-replay-toggle-desc = Відновити або призупинити відтворення запису.
cmd-replay-toggle-help = replay_toggle

cmd-replay-stop-desc = Зупинити та вивантажити запис.
cmd-replay-stop-help = replay_stop

cmd-replay-load-desc = Завантажити та запустити запис.
cmd-replay-load-help = replay_load <тека запису>
cmd-replay-load-hint = Тека запису

cmd-replay-skip-desc = Перемотати вперед або назад у часі.
cmd-replay-skip-help = replay_skip <тік або проміжок часу>
cmd-replay-skip-hint = Тіки або проміжок часу (ГГ:ХХ:СС).

cmd-replay-set-time-desc = Перейти вперед або назад до певного моменту часу.
cmd-replay-set-time-help = replay_set <тік або час>
cmd-replay-set-time-hint = Тік або проміжок часу (ГГ:ХХ:СС), починаючи з

cmd-replay-error-time = "{$time}" не є цілим числом або проміжком часу.
cmd-replay-error-args = Неправильна кількість аргументів.
cmd-replay-error-no-replay = Наразі жоден запис не відтворюється.
cmd-replay-error-already-loaded = Запис уже завантажено.
cmd-replay-error-run-level = Не можна завантажити запис, поки ви підключені до сервера.

cmd-replay-toggle-screenshot-mode-desc = Перемикає режим скриншота для записів, приховуючи віджет керування записом.
cmd-replay-toggle-screenshot-mode-help = replay_toggle_screenshot_mode

# Команди запису

cmd-replay-recording-start-desc = Починає запис повтору, за бажанням із обмеженням за часом.
cmd-replay-recording-start-help = Використання: replay_recording_start [назва] [перезапис] [ліміт часу]
cmd-replay-recording-start-success = Запис повтору розпочато.
cmd-replay-recording-start-already-recording = Запис повтору вже триває.
cmd-replay-recording-start-error = Сталася помилка під час спроби розпочати запис.
cmd-replay-recording-start-hint-time = [ліміт часу (хвилини)]
cmd-replay-recording-start-hint-name = [назва]
cmd-replay-recording-start-hint-overwrite = [перезапис (bool)]

cmd-replay-recording-stop-desc = Зупиняє запис повтору.
cmd-replay-recording-stop-help = Використання: replay_recording_stop
cmd-replay-recording-stop-success = Запис повтору зупинено.
cmd-replay-recording-stop-not-recording = Запис повтору наразі не ведеться.

cmd-replay-recording-stats-desc = Показує інформацію про поточний запис повтору.
cmd-replay-recording-stats-help = Використання: replay_recording_stats
cmd-replay-recording-stats-result = Тривалість: {$time} хв, тіків: {$ticks}, розмір: {$size} МБ, швидкість: {$rate} МБ/хв.


# Інтерфейс керування часом
replay-time-box-scrubbing-label = Динамічна перемотка
replay-time-box-replay-time-label = Час запису: {$current} / {$end}  ({$percentage}%)
replay-time-box-server-time-label = Час сервера: {$current} / {$end}
replay-time-box-index-label = Індекс: {$current} / {$total}
replay-time-box-tick-label = Тік: {$current} / {$total}
