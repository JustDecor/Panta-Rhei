markings-used = Використані мітки
markings-unused = Невикористані мітки
markings-add = Додати мітку
markings-remove = Видалити мітку
markings-rank-up = Вгору
markings-rank-down = Вниз
markings-search = Пошук
-markings-selection = { $selectable ->
    [0] У вас не залишилося міток.
    [one] Ви можете вибрати ще одну мітку.
   *[other] Ви можете вибрати ще {$selectable} міток.
}
marking-points-remaining = Залишилося міток: {$points}
marking-used = {$marking-name}
marking-used-forced = {$marking-name} (обов'язкові)
marking-slot-add = Додати
marking-slot-remove = Видалити

humanoid-marking-modifier-respect-limits = Дотримуватися лімітів
humanoid-marking-modifier-respect-group-sex = Дотримуватися обмежень групи та статі
humanoid-marking-modifier-base-layers = Базові шари
humanoid-marking-modifier-enable = Увімкнути
humanoid-marking-modifier-prototype-id = ID прототипу:

markings-limits = { $required ->
    [true] { $count ->
        [-1] Виберіть щонайменше одну мітку.
        [0] Ви не можете вибрати жодної мітки, але чомусь повинні? Це помилка.
        [one] Виберіть одну мітку.
       *[other] Виберіть щонайменше одну мітку і до {$count} міток. { -markings-selection(selectable: $selectable) }
    }
   *[false] { $count ->
        [-1] Виберіть будь-яку кількість міток.
        [0] Ви не можете вибрати жодної мітки.
        [one] Виберіть до однієї мітки.
       *[other] Виберіть до {$count} міток. { -markings-selection(selectable: $selectable) }
    }
}
markings-reorder = Змінити порядок міток

markings-organ-Torso = Тулуб
markings-organ-Head = Голова
markings-organ-ArmLeft = Ліва рука
markings-organ-ArmRight = Права рука
markings-organ-HandRight = Права кисть
markings-organ-HandLeft = Ліва кисть
markings-organ-LegLeft = Ліва нога
markings-organ-LegRight = Права нога
markings-organ-FootLeft = Ліва стопа
markings-organ-FootRight = Права стопа
markings-organ-Eyes = Очі

markings-layer-Special = Особливі
markings-layer-Tail = Хвіст
markings-layer-Tail-Moth = Крила
markings-layer-Hair = Волосся
markings-layer-FacialHair = Лицеве волосся
markings-layer-UndergarmentTop = Майка
markings-layer-UndergarmentBottom = Труси
markings-layer-Chest = Груди
markings-layer-Head = Голова
markings-layer-Snout = Морда
markings-layer-SnoutCover = Морда (покриття)
markings-layer-HeadSide = Голова (бік)
markings-layer-HeadTop = Голова (верх)
markings-layer-Eyes = Очі
markings-layer-RArm = Права рука
markings-layer-LArm = Ліва рука
markings-layer-RHand = Права кисть
markings-layer-LHand = Ліва кисть
markings-layer-RLeg = Права нога
markings-layer-LLeg = Ліва нога
markings-layer-RFoot = Права стопа
markings-layer-LFoot = Ліва стопа
markings-layer-Overlay = Накладання
markings-layer-TailOverlay = Накладання

# Categories

markings-category-Special = Особливі
markings-category-Hair = Волосся
markings-category-FacialHair = Лицеве волосся
markings-category-Head = Голова
markings-category-HeadTop = Голова (верх)
markings-category-HeadSide = Голова (бік)
markings-category-Snout = Морда
markings-category-SnoutCover = Морда (покриття)
markings-category-UndergarmentTop = Нижня білизна (верх)
markings-category-UndergarmentBottom = Нижня білизна (низ)
markings-category-Chest = Груди
markings-category-Arms = Руки
markings-category-Legs = Ноги
markings-category-Tail = Хвіст
markings-category-Overlay = Накладання
