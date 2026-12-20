cmd-whitelistadd-desc = Додає гравця у вайтліст.
cmd-whitelistadd-help = whitelistadd <нік>
cmd-whitelistadd-existing = {$username} вже є у вайтлісті!
cmd-whitelistadd-added = {$username} додано у вайтліст
cmd-whitelistadd-not-found = Не вийшло знайти '{$username}'
cmd-whitelistadd-arg-player = [player]

cmd-whitelistremove-desc = Видаляє гравця з вайтлісту.
cmd-whitelistremove-help = whitelistremove <нік>
cmd-whitelistremove-existing = {$username} не у вайтлісті!
cmd-whitelistremove-removed = {$username} видалено з вайтліста
cmd-whitelistremove-not-found = Неможливо знайти '{$username}'
cmd-whitelistremove-arg-player = [player]

cmd-kicknonwhitelisted-desc = Виганяє з сервера всіх гравців, які не входять до білого списку.
cmd-kicknonwhitelisted-help = Використання: kicknonwhitelisted

ban-banned-permanent = Цього бану можна позбавитись лише оскарежнням.
ban-banned-permanent-appeal = Цього бану можна позбутись лише поданням апеляції. Ви можете подати апеляцію в {$link}
ban-expires = Цей бан триватиме {$duration} хвилин і він скінчиться в {$time} UTC (час Лондона).
ban-banned-1 = Ви або інший користувач цього пристрою або мережі забанені на цьому сервері.
ban-banned-2 = Причина бану: "{$reason}"
ban-banned-3 = Спроби обійти цей бан, наприклад створенням нового акаунта, буде зафіксовано.

soft-player-cap-full = Сервер повний!
panic-bunker-account-denied = Сервер у режимі бункер. Нові підключення не будуть прийняті. Спробуйте пізніше
panic-bunker-account-denied-reason = Сервер у режимі бункер, вас не підключило. Причина: "{$reason}"
panic-bunker-account-reason-account = Акаунт SS14 має бути старшим за {$minutes} хвилин
panic-bunker-account-reason-overall = Ваш загальний ігровий час на сервері має бути більшим за {$minutes} хв

whitelist-playtime = У вас недостатньо ігрового часу, щоб приєднатися до цього сервера. Потрібно щонайменше {$minutes} хв ігрового часу.
whitelist-player-count = Цей сервер зараз не приймає гравців. Будь ласка, спробуйте пізніше.
whitelist-notes = Наразі ви маєте занадто багато приміток адміністратора, щоб приєднатися до цього сервера. Ви можете перевірити свої нотатки, набравши /adminremarks у чаті.
whitelist-manual = Вас не внесено до білого списку на цьому сервері.
whitelist-blacklisted = Вас внесено до чорного списку цього сервера.
whitelist-always-deny = Вам не дозволено приєднатися до цього сервера.
whitelist-fail-prefix = Не внесено до білого списку: {$msg}

cmd-blacklistadd-desc = Додає гравця з вказаним іменем користувача до чорного списку сервера.
cmd-blacklistadd-help = Використання: blacklistadd <ім'я користувача>
cmd-blacklistadd-existing = {$username} вже в чорному списку!
cmd-blacklistadd-added = {$username} додано до чорного списку
cmd-blacklistadd-not-found = Не вдалося знайти '{$username}'
cmd-blacklistadd-arg-player = [player]

cmd-blacklistremove-desc = Видаляє гравця з заданим іменем користувача з чорного списку сервера.
cmd-blacklistremove-help = Використання: blacklistremove <ім'я користувача
cmd-blacklistremove-existing = {$username} не в чорному списку!
cmd-blacklistremove-removed = {$username} видалено з чорного списку
cmd-blacklistremove-not-found = Не вдалося знайти '{$username}'
cmd-blacklistremove-arg-player = [player]

baby-jail-account-denied = Це сервер для новачків, призначений для нових гравців і тих, хто хоче їм допомогти. Нові підключення від акаунтів, які є надто старими або не входять до білого списку, не приймаються. Перевірте інші сервери та побачте все, що може запропонувати Space Station 14. Приємної гри!
baby-jail-account-denied-reason = Це сервер для новачків, призначений для нових гравців та тих, хто хоче їм допомогти.Нові підключення від занадто старих акаунтів або акаунтів, які не входять до білого списку, не приймаються.Перевірте інші сервери та побачите все, що може запропонувати Space Station 14.Приємної вам гри!Причина: "{$reason}"
baby-jail-account-reason-account = Ваш акаунт Space Station 14 занадто старий. Він має бути молодшим за {$minutes} хв
baby-jail-account-reason-overall = Ваш загальний ігровий час на сервері не повинен перевищувати {$minutes} хв

generic-misconfigured = The server is misconfigured and is not accepting players. Please contact the server owner and try again later.

ipintel-server-ratelimited = This server uses an auditing system with external verification, but the server has reached its maximum verification limit with the external service. Please contact the administration team of the server to inform them and for further assistance, or try again later.
ipintel-unknown = This server uses an auditing system with external verification, but an error was encountered while verifying your connection. Please contact the administration team of the server to inform them and for further assistance, or try again later.
ipintel-suspicious = You seem to be attempting to connect using a datacenter, proxy, VPN or otherwise suspicious connection. For administrative reasons, we do not allow these connections to play. If you have a VPN or similar enabled, please turn it off and attempt to reconnect or contact the administration team of the server for assistance on how to continue if you believe this is false or require using these services to play.

hwid-required = Your client has refused to send a hardware id. Please contact the administration team for further assistance.
