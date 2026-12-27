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
baby-jail-account-denied-reason = Це сервер для новачків, призначений для нових гравців та тих, хто хоче їм допомогти. Нові підключення від занадто старих акаунтів або акаунтів, які не входять до білого списку, не приймаються.Перевірте інші сервери та побачите все, що може запропонувати Space Station 14.Приємної вам гри!Причина: "{$reason}"
baby-jail-account-reason-account = Ваш акаунт Space Station 14 занадто старий. Він має бути молодшим за {$minutes} хв
baby-jail-account-reason-overall = Ваш загальний ігровий час на сервері не повинен перевищувати {$minutes} хв

generic-misconfigured = Сервер налаштовано неправильно, і він не приймає гравців. Зверніться до власника сервера та спробуйте пізніше.

ipintel-server-ratelimited = Сервер використовує систему перевірки із зовнішнім підтвердженням, але досяг ліміту перевірок у зовнішньому сервісі. Повідомте про це адміністрацію сервера та спробуйте пізніше.
ipintel-unknown = Сервер використовує систему перевірки із зовнішнім підтвердженням, але під час перевірки вашого з'єднання сталася помилка. Повідомте про це адміністрацію сервера та спробуйте пізніше.
ipintel-suspicious = Схоже, ви підключаєтеся через дата-центр, проксі, VPN чи інше підозріле з'єднання. З адміністративних причин ми не дозволяємо так грати. Якщо у вас увімкнено VPN чи подібне, вимкніть його та підключіться знову. Якщо ви вважаєте, що це помилка, або вам потрібні ці сервіси для гри, зверніться до адміністрації сервера.

hwid-required = Ваш клієнт відмовився надсилати ідентифікатор обладнання. Зверніться до адміністрації сервера.
