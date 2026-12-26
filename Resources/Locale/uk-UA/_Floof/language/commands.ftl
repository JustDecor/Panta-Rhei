command-list-langs-desc = Показати мови, якими ваша сутність може говорити зараз.
command-list-langs-help = Використання: {$command}

command-saylang-desc = Надіслати повідомлення певною мовою. Щоб обрати мову, використайте її назву або позицію у списку мов.
command-saylang-help = Використання: {$command} <language id> <message>. Example: {$command} TauCetiBasic "Hello World!". Example: {$command} 1 "Hello World!"

command-language-select-desc = Обрати мову, якою зараз говорить ваша сутність. Можна використати назву мови або її позицію у списку.
command-language-select-help = Використання: {$command} <language id>. Example: {$command} 1. Example: {$command} TauCetiBasic

command-language-spoken = Говорить:
command-language-understood = Розуміє:
command-language-current-entry = {$id}. {$language} - {$name} (поточна)
command-language-entry = {$id}. {$language} - {$name}

command-language-invalid-number = Номер мови має бути від 0 до {$total}. Або використайте назву мови.
command-language-invalid-language = Мова {$id} не існує або ви нею не говорите.

# toolshed

command-description-language-add = Додає нову мову до сутності. Два останні аргументи вказують, чи її говоритимуть/розумітимуть. Приклад: 'self language:add "Canilunzt" true true'
command-description-language-rm = Видаляє мову з сутності. Працює аналогічно language:add. Приклад: 'self language:rm "TauCetiBasic" true true'.
command-description-language-lsspoken = Показує всі мови, якими сутність може говорити. Приклад: 'self language:lsspoken'
command-description-language-lsunderstood = Показує всі мови, які сутність розуміє. Приклад: 'self language:lssunderstood'

command-description-translator-addlang = Додає нову цільову мову до сутності-перекладача. Див. language:add.
command-description-translator-rmlang = Видаляє цільову мову з сутності-перекладача. Див. language:rm.
command-description-translator-addrequired = Додає нову обов'язкову мову до сутності-перекладача. Приклад: 'ent 1234 translator:addrequired "TauCetiBasic"'
command-description-translator-rmrequired = Видаляє обов'язкову мову з сутності-перекладача. Приклад: 'ent 1234 translator:rmrequired "TauCetiBasic"'
command-description-translator-lsspoken = Показує мови, якими говорить сутність-перекладач. Приклад: 'ent 1234 translator:lsspoken'
command-description-translator-lsunderstood = Показує мови, які розуміє сутність-перекладач. Приклад: 'ent 1234 translator:lsunderstood'
command-description-translator-lsrequired = Показує обов'язкові мови сутності-перекладача. Приклад: 'ent 1234 translator:lsrequired'

command-language-error-this-will-not-work = Це не спрацює.
command-language-error-not-a-translator = Сутність {$entity} не є перекладачем.
