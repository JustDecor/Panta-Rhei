entity-condition-guidebook-total-damage =
    { $max ->
        [2147483648] у нього щонайменше {NATURALFIXED($min, 2)} загальної шкоди
        *[other] { $min ->
                    [0] у нього щонайбільше {NATURALFIXED($max, 2)} загальної шкоди
                    *[other] у нього від {NATURALFIXED($min, 2)} до {NATURALFIXED($max, 2)} загальної шкоди
                 }
    }

entity-condition-guidebook-type-damage =
    { $max ->
        [2147483648] у нього щонайменше {NATURALFIXED($min, 2)} шкоди типу {$type}
        *[other] { $min ->
                    [0] у нього щонайбільше {NATURALFIXED($max, 2)} шкоди типу {$type}
                    *[other] у нього від {NATURALFIXED($min, 2)} до {NATURALFIXED($max, 2)} шкоди типу {$type}
                 }
    }

entity-condition-guidebook-group-damage =
    { $max ->
        [2147483648] у нього щонайменше {NATURALFIXED($min, 2)} шкоди типу {$type}.
        *[other] { $min ->
                    [0] у нього щонайбільше {NATURALFIXED($max, 2)} шкоди типу {$type}.
                    *[other] у нього від {NATURALFIXED($min, 2)} до {NATURALFIXED($max, 2)} шкоди типу {$type}
                 }
    }

entity-condition-guidebook-total-hunger =
    { $max ->
        [2147483648] у цілі щонайменше {NATURALFIXED($min, 2)} загального голоду
        *[other] { $min ->
                    [0] у цілі щонайбільше {NATURALFIXED($max, 2)} загального голоду
                    *[other] у цілі від {NATURALFIXED($min, 2)} до {NATURALFIXED($max, 2)} загального голоду
                 }
    }

entity-condition-guidebook-reagent-threshold =
    { $max ->
        [2147483648] є щонайменше {NATURALFIXED($min, 2)}u {$reagent}
        *[other] { $min ->
                    [0] є щонайбільше {NATURALFIXED($max, 2)}u {$reagent}
                    *[other] є від {NATURALFIXED($min, 2)}u до {NATURALFIXED($max, 2)}u {$reagent}
                 }
    }

entity-condition-guidebook-mob-state-condition =
    істота в стані { $state }

entity-condition-guidebook-job-condition =
    посада цілі — { $job }

entity-condition-guidebook-solution-temperature =
    температура розчину { $max ->
            [2147483648] щонайменше {NATURALFIXED($min, 2)}k
            *[other] { $min ->
                        [0] щонайбільше {NATURALFIXED($max, 2)}k
                        *[other] від {NATURALFIXED($min, 2)}k до {NATURALFIXED($max, 2)}k
                     }
    }

entity-condition-guidebook-body-temperature =
    температура тіла { $max ->
            [2147483648] щонайменше {NATURALFIXED($min, 2)}k
            *[other] { $min ->
                        [0] щонайбільше {NATURALFIXED($max, 2)}k
                        *[other] від {NATURALFIXED($min, 2)}k до {NATURALFIXED($max, 2)}k
                     }
    }

entity-condition-guidebook-organ-type =
    орган, що метаболізує, { $shouldhave ->
                                [true] є
                                *[false] не є
                           } органом {INDEFINITE($name)} {$name}

entity-condition-guidebook-has-tag =
    ціль { $invert ->
                 [true] не має
                 *[false] має
                } тег {$tag}

entity-condition-guidebook-this-reagent = цей реагент

entity-condition-guidebook-breathing =
    метаболізатор { $isBreathing ->
                [true] дихає нормально
                *[false] задихається
               }

entity-condition-guidebook-internals =
    метаболізатор { $usingInternals ->
                [true] використовує кисневий балон
                *[false] дихає атмосферним повітрям
               }
