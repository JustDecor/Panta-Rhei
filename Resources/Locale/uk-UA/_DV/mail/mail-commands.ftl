# Mail-related commands

## mailto
cmd-mailto-hint-recipient = EntityUid отримувача (має мати MailReceiverComponent)
cmd-mailto-hint-container = EntityUid контейнера (сутність з вмістом для передачі)
cmd-mailto-hint-fragile = Крихке? (true/false)
cmd-mailto-hint-priority = Пріоритетне? (true/false)
cmd-mailto-hint-large = Велике? (true/false, необов'язково)
cmd-mailto-description = Поставити посилку в чергу доставки до сутності. Вміст цільового контейнера буде перенесено у справжню поштову посилку.
cmd-mailto-help = Використання: {$command} <recipient entityUid> <container entityUid> [is-fragile: true or false] [is-priority: true or false] [is-large: true or false, optional]
cmd-mailto-no-mailreceiver = Цільовий отримувач не має {$requiredComponent}.
cmd-mailto-no-blankmail = Прототип {$blankMail} не існує. Щось дуже не так. Зверніться до програміста.
cmd-mailto-bogus-mail = {$blankMail} не мав {$requiredMailComponent}. Щось дуже не так. Зверніться до програміста.
cmd-mailto-invalid-container = Сутність контейнера не має контейнера {$requiredContainer}.
cmd-mailto-unable-to-receive = Цільовий отримувач не зміг бути налаштований для отримання пошти. Можливо, відсутній ID.
cmd-mailto-no-teleporter-found = Цільового отримувача не вдалося прив'язати до телепортера жодної станції. Отримувач може бути поза станцією.
cmd-mailto-success = Успіх! Поштову посилку поставлено в чергу на наступну телепортацію за {$timeToTeleport} секунд.

## mailnow
cmd-mailnow = Примусити всі поштові телепортери доставити ще один раунд пошти якомога швидше. Це не обійде ліміт недоставленої пошти.
cmd-mailnow-help = Використання: {$command}
cmd-mailnow-success = Успіх! Усі поштові телепортери скоро доставлять ще один раунд пошти.
