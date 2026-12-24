## Survivor

roles-antag-survivor-name = Той, хто вижив
# It's a Halo reference
roles-antag-survivor-objective = Поточна ціль: вижити

survivor-role-greeting =
    Ви — той, хто вижив. Понад усе вам треба дістатися Центрального командування живим.
    Зберіть стільки вогневої сили, скільки потрібно для гарантованого виживання.
    Не довіряйте нікому.

survivor-round-end-dead-count =
{
    $deadCount ->
        [one] [color=red]{$deadCount}[/color] той, хто вижив, загинув.
        *[other] [color=red]{$deadCount}[/color] тих, хто вижив, загинули.
}

survivor-round-end-alive-count =
{
    $aliveCount ->
        [one] [color=yellow]{$aliveCount}[/color] той, хто вижив, залишився на станції.
        *[other] [color=yellow]{$aliveCount}[/color] тих, хто вижив, залишилися на станції.
}

survivor-round-end-alive-on-shuttle-count =
{
    $aliveCount ->
        [one] [color=green]{$aliveCount}[/color] той, хто вижив, врятувався.
        *[other] [color=green]{$aliveCount}[/color] тих, хто вижив, врятувалися.
}

## Wizard

objective-issuer-swf = [color=turquoise]Федерація космічних чарівників[/color]

wizard-title = Чарівник
wizard-description = На станції є чарівник! Ніколи не знаєш, що він зробить.

roles-antag-wizard-name = Чарівник
roles-antag-wizard-objective = Дайте їм урок, який вони не забудуть.

wizard-role-greeting =
    Час чарів, вогняна кулю!
    Між Федерацією космічних чарівників і NanoTrasen була напруга. Федерація обрала вас, щоб ви відвідали станцію і «нагадали», чому з чаклунами не варто жартувати.
    Сійте хаос і руйнування! Робіть що хочете, але пам'ятайте: Федерація хоче, щоб ви вийшли живим.

wizard-round-end-name = чарівник

## TODO: Wizard Apprentice (Coming sometime post-wizard release)
