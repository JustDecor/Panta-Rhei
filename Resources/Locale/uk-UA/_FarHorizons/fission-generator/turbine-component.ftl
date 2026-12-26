### Examine

gas-turbine-examine-stator-null = Схоже, бракує статора.
gas-turbine-examine-stator = Має статор.

gas-turbine-examine-blade-null = Схоже, бракує лопаті турбіни.
gas-turbine-examine-blade = Має лопать турбіни.

turbine-spinning-0 = Лопаті не обертаються.
turbine-spinning-1 = Лопаті повільно обертаються.
turbine-spinning-2 = Лопаті обертаються.
turbine-spinning-3 = Лопаті швидко обертаються.
turbine-spinning-4 = [color=red]Лопаті обертаються неконтрольовано![/color]

turbine-damaged-0 = Виглядає в доброму стані.[/color]
turbine-damaged-1 = Турбіна виглядає трохи пошкодженою.[/color]
turbine-damaged-2 = [color=yellow]Турбіна сильно пошкоджена.[/color]
turbine-damaged-3 = [color=orange]Вона критично пошкоджена![/color]

turbine-ruined = [color=red]Вона повністю зламана![/color]

### Popups

# Shown when an event occurs
turbine-overheat = {$owner} відкриває аварійний клапан скидання перегріву!
turbine-explode = {$owner} розриває себе на частини!

# Shown when damage occurs
turbine-spark = {$owner} починає іскрити!
turbine-spark-stop = {$owner} перестає іскрити.
turbine-smoke = {$owner} починає диміти!
turbine-smoke-stop = {$owner} перестає диміти.

# Shown during repairs
gas-turbine-repair-fail-blade = Спершу треба замінити лопать турбіни.
gas-turbine-repair-fail-stator = Спершу треба замінити статор.
turbine-repair-ruined = Ви ремонтуєте корпус {$target} за допомогою {$tool}.
turbine-repair = Ви ремонтуєте частину пошкоджень {$target} за допомогою {$tool}.
turbine-no-damage = У {$target} немає пошкоджень для ремонту за допомогою {$tool}.
turbine-show-damage = BladeHealth {$health}, BladeHealthMax {$healthMax}.

# Anchoring warnings
turbine-unanchor-warning = Не можна відкріпити газову турбіну, поки вона обертається!
turbine-anchor-warning = Неправильна позиція для кріплення.

gas-turbine-eject-fail-speed = Не можна виймати частини турбіни, поки вона обертається!
gas-turbine-insert-fail-speed = Не можна вставляти частини турбіни, поки вона обертається!

### UI

# Shown when using the UI
comp-turbine-ui-tab-main = Керування
comp-turbine-ui-tab-parts = Частини

comp-turbine-ui-rpm = Об/хв

comp-turbine-ui-overspeed = ПЕРЕВИЩЕННЯ ОБЕРТІВ
comp-turbine-ui-overtemp = ПЕРЕГРІВ
comp-turbine-ui-stalling = ЗУПИНКА
comp-turbine-ui-undertemp = НЕДОГРІВ

comp-turbine-ui-flow-rate = Швидкість потоку
comp-turbine-ui-stator-load = Навантаження статора

comp-turbine-ui-blade = Лопать турбіни
comp-turbine-ui-blade-integrity = Цілісність
comp-turbine-ui-blade-stress = Напруга

comp-turbine-ui-stator = Статор турбіни
comp-turbine-ui-stator-potential = Потенціал
comp-turbine-ui-stator-supply = Подача

comp-turbine-ui-power = { POWERWATTS($power) }

comp-turbine-ui-locked-message = Керування заблоковано.
comp-turbine-ui-footer-left = Небезпека: машини, що швидко рухаються.
comp-turbine-ui-footer-right = 2.0 REV 1
