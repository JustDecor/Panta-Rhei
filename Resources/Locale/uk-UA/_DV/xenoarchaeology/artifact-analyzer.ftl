analysis-console-extract-value = [font="Monospace" size=11][color=orange]Вузол:{$id} Дослідження:+{$value}[/color][/font]
# DeltaV - modified analysis-console-glimmer-value
analysis-console-glimmer-value = [font="Monospace" size=11][color=orange]Вузол:{$id} Мерехтіння:+{$value}[/color][/font]
analysis-console-extract-none = [font="Monospace" size=11][color=orange]Немає відкритих вузлів із балами для видобутку [/color][/font]
# DeltaV - modified analysis-console-total-research-value
analysis-console-extract-sum = [font="Monospace" size=11][color=orange]Усього досліджень:{$value}[/color][/font]
# DeltaV - modified analysis-console-total-glimmer-value
analysis-console-glimmer-sum = [font="Monospace" size=11][color=orange]Усього мерехтіння:{$value}[/color][/font]
# DeltaV - modified analysis-console-multiplier-value
analysis-console-glimmer-mult = [font="Monospace" size=11][color=orange]Поточний множник:{$value}[/color][/font]

analysis-console-info-effect-value = [font="Monospace" size=11][color=gray]{ $state ->
    [vagueandspecific] {$vagueInfo} ({$specificInfo})
    [vagueonly] {$vagueInfo} (деталі не визначаються)
    [simple] {$specificInfo}
    [hidden] Не вдається визначити (відкрийте вузол)
    *[noinfo] Відкрийте вузли, щоб отримати інформацію
}[/color][/font]
