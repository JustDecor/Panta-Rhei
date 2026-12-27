-create-3rd-person = { $chance ->
        [1] Створює
        *[other] створити
    }

-cause-3rd-person = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    }

-satiate-3rd-person = { $chance ->
        [1] насичує
        *[other] наситити
    }

entity-effect-guidebook-spawn-entity = { $chance ->
        [1] Створює
        *[other] створити
    } { $amount ->
        [1] {INDEFINITE($entname)}
        *[other] {$amount} {MAKEPLURAL($entname)}
    }

entity-effect-guidebook-destroy = { $chance ->
        [1] Знищує
        *[other] знищити
    } об'єкт

entity-effect-guidebook-break = { $chance ->
        [1] Перерви
        *[other] розрив
    } об'єкт

entity-effect-guidebook-explosion = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } вибух

entity-effect-guidebook-emp = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } електромагнітний імпульс

entity-effect-guidebook-flash = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } сліпучий спалах

entity-effect-guidebook-foam-area = { $chance ->
        [1] Створює
        *[other] створити
    } велика кількість піни

entity-effect-guidebook-smoke-area = { $chance ->
        [1] Створює
        *[other] створити
    } велика кількість диму

entity-effect-guidebook-satiate-thirst = { $chance ->
        [1] насичує
        *[other] наситити
    } { $relative ->
        [1] спрага середня
        *[other] спрага при {NATURALFIXED($relative, 3)}x середній показник
    }

entity-effect-guidebook-satiate-hunger = { $chance ->
        [1] насичує
        *[other] наситити
    } { $relative ->
        [1] голод середній
        *[other] голод при {NATURALFIXED($relative, 3)}x середньому показнику
    }

entity-effect-guidebook-health-change = { $chance ->
        [1] { $healsordeals ->
                [heals] Лікує
                Угоди [deals]
                *[both] Змінює здоров'я на
             }
        *[other] { $healsordeals ->
                    [heals] зцілити
                    Угода [deals]
                    *[both] змінити здоров'я на
                 }
    } { $changes }

entity-effect-guidebook-even-health-change = { $chance ->
        [1] { $healsordeals ->
            [heals] Рівномірно лікує
            [deals] Рівномірні угоди
            *[both] Рівномірно змінює здоров'я на
        }
        *[other] { $healsordeals ->
            [heals] рівномірно заживає
            [deals] рівномірна угода
            *[both] рівномірно змінює здоров'я шляхом
        }
    } { $changes }

entity-effect-guidebook-status-effect-old = { $type ->
        [update]{ $chance ->
                    [1] Спричиняє
                     *[other] спричинити
                 } {LOC($key)} принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        [add] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } {LOC($key)} принаймні для {NATURALFIXED($time, 3)} {MANY("second", $time)} з накопиченням
        [set] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } {LOC($key)} для {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        *[remove]{ $chance ->
                    [1] Видаляє
                    *[other] видалити
                } {NATURALFIXED($time, 3)} {MANY("second", $time)} з {LOC($key)}
    }

entity-effect-guidebook-status-effect = { $type ->
        [update]{ $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                 } {LOC($key)} принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        [add] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } {LOC($key)} принаймні для {NATURALFIXED($time, 3)} {MANY("second", $time)} з накопиченням
        [set] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } {LOC($key)} принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        *[remove]{ $chance ->
                    [1] Видаляє
                    *[other] видалити
                } {NATURALFIXED($time, 3)} {MANY("second", $time)} з {LOC($key)}
    } { $delay ->
        [0] негайно
        *[other] після секундної затримки {NATURALFIXED($delay, 3)}
    }

entity-effect-guidebook-status-effect-indef = { $type ->
        [update]{ $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                 } постійний {LOC($key)}
        [add] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } постійний {LOC($key)}
        [set] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } постійний {LOC($key)}
        *[remove]{ $chance ->
                    [1] Видаляє
                    *[other] видалити
                } {LOC($key)}
    } { $delay ->
        [0] негайно
        *[other] після секундної затримки {NATURALFIXED($delay, 3)}
    }

entity-effect-guidebook-knockdown = { $type ->
        [update]{ $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                    } {LOC($key)} принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        [add] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } нокдаун принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} з накопиченням
        *[set] { $chance ->
                    [1] Спричиняє
                    *[other] спричинити
                } нокдаун принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)} без накопичення
        [remove]{ $chance ->
                    [1] Видаляє
                    *[other] видалити
                } {NATURALFIXED($time, 3)} {MANY("second", $time)} нокдауну
    }

entity-effect-guidebook-set-solution-temperature-effect = { $chance ->
        Набори [1]
        Набір *[other]
    } температуру розчину точно до {NATURALFIXED($temperature, 2)}k

entity-effect-guidebook-adjust-solution-temperature-effect = { $chance ->
        [1] { $deltasign ->
                [1] Додає
                *[-1] Видаляє
            }
        *[other]
            { $deltasign ->
                [1] дод
                *[-1] видалити
            }
    } нагрівається від розчину, поки він не досягне { $deltasign ->
                [1] не більше {NATURALFIXED($maxtemp, 2)}k
                *[-1] принаймні {NATURALFIXED($mintemp, 2)}k
            }

entity-effect-guidebook-adjust-reagent-reagent = { $chance ->
        [1] { $deltasign ->
                [1] Додає
                *[-1] Видаляє
            }
        *[other]
            { $deltasign ->
                [1] дод
                *[-1] видалити
            }
    } {NATURALFIXED($amount, 2)}u з {$reagent} { $deltasign ->
        [1] до
        *[-1] від
    } рішення

entity-effect-guidebook-adjust-reagent-group = { $chance ->
        [1] { $deltasign ->
                [1] Додає
                *[-1] Видаляє
            }
        *[other]
            { $deltasign ->
                [1] дод
                *[-1] видалити
            }
    } {NATURALFIXED($amount, 2)}u реагентів групи {$group} { $deltasign ->
            [1] до
            *[-1] від
        } рішення

entity-effect-guidebook-adjust-temperature = { $chance ->
        [1] { $deltasign ->
                [1] Додає
                *[-1] Видаляє
            }
        *[other]
            { $deltasign ->
                [1] дод
                *[-1] видалити
            }
    } {POWERJOULES($amount)} тепла { $deltasign ->
            [1] до
            *[-1] від
        } тіло, в якому він знаходиться

entity-effect-guidebook-chem-cause-disease = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } хвороба { $disease }

entity-effect-guidebook-chem-cause-random-disease = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } хвороби { $diseases }

entity-effect-guidebook-jittering = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } тремтить

entity-effect-guidebook-clean-bloodstream = { $chance ->
        [1] Очищає
        *[other] очистити
    } кровотік інших хімічних речовин

entity-effect-guidebook-cure-disease = { $chance ->
        [1] Лікує
        *[other] лікування
    Хвороби }

entity-effect-guidebook-eye-damage = { $chance ->
        [1] { $deltasign ->
                Угоди [1]
                *[-1] Лікує
            }
        *[other]
            { $deltasign ->
                Угода [1]
                *[-1] лікування
            }
    } пошкодження очей

entity-effect-guidebook-vomit = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } блювота

entity-effect-guidebook-create-gas = { $chance ->
        [1] Створює
        *[other] створити
    } { $moles } { $moles ->
        [1] моль
        *[other] молі
    } з { $gas }

entity-effect-guidebook-drunk = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } пияцтво

entity-effect-guidebook-electrocute =
    { $chance ->
        [1] { $stuns ->
            [true] Вражає струмом
            *[false] Б'є струмом
            }
        *[other] { $stuns ->
            [true] вражає струмом
            *[false] б'є струмом
            }
    } метаболізатор протягом {NATURALFIXED($time, 3)} с

entity-effect-guidebook-emote = { $chance ->
        [1] Змусить
        *[other] сила
    } метаболізатор до [bold][color=white]{$emote}[/color][/bold]

entity-effect-guidebook-extinguish-reaction = { $chance ->
        [1] Гасить
        *[other] гасити
    } вогонь

entity-effect-guidebook-flammable-reaction = { $chance ->
        [1] Збільшується
        Збільшення *[other]
    } горючість

entity-effect-guidebook-ignite = { $chance ->
        [1] Запалюється
        *[other] запалити
    } метаболізатор

entity-effect-guidebook-make-sentient = { $chance ->
        [1] Робить
        *[other] марка
    } розумний метаболізатор

entity-effect-guidebook-make-polymorph = { $chance ->
        Поліморфи [1]
        *[other] поліморф
    } перетворює метаболізатор на { $entityname }

entity-effect-guidebook-modify-bleed-amount = { $chance ->
        [1] { $deltasign ->
                [1] Спонукає
                *[-1] Зменшує
            }
        *[other] { $deltasign ->
                    [1] індукувати
                    *[-1] зменшити
                 }
    } кровотеча

entity-effect-guidebook-modify-blood-level = { $chance ->
        [1] { $deltasign ->
                [1] Збільшується
                *[-1] Зменшується
            }
        *[other] { $deltasign ->
                    [1] збільшується
                    *[-1] зменшується
                 }
    Рівень крові }

entity-effect-guidebook-paralyze = { $chance ->
        [1] Паралізує
        *[other] паралізувати
    } метаболізатор принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)}

entity-effect-guidebook-movespeed-modifier = { $chance ->
        [1] Змінює
        *[other] змінити
    } швидкість руху на {NATURALFIXED($sprintspeed, 3)}x принаймні {NATURALFIXED($time, 3)} {MANY("second", $time)}

entity-effect-guidebook-reset-narcolepsy = { $chance ->
        [1] Тимчасово стави
        *[other] тимчасово припинено
    } від нарколепсії

entity-effect-guidebook-wash-cream-pie-reaction = { $chance ->
        [1] Миє
        *[other] мити
    } зняти кремовий пиріг з обличчя

entity-effect-guidebook-cure-zombie-infection = { $chance ->
        [1] Лікує
        *[other] лікування
    } - постійна зомбі-інфекція

entity-effect-guidebook-cause-zombie-infection = { $chance ->
        [1] Дає
        *[other] дати
    } особина інфекція зомбі

entity-effect-guidebook-innoculate-zombie-infection = { $chance ->
        [1] Лікує
        *[other] лікування
    } — постійна зомбі-інфекція, яка забезпечує імунітет до майбутніх інфекцій

entity-effect-guidebook-reduce-rotting = { $chance ->
        [1] Регенерує
        *[other] регенерувати
    } {NATURALFIXED($time, 3)} {MANY("second", $time)} гниття

entity-effect-guidebook-area-reaction = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } реакція диму або піни для {NATURALFIXED($duration, 3)} {MANY("second", $duration)}

entity-effect-guidebook-add-to-solution-reaction = { $chance ->
        [1] Спричиняє
        *[other] спричинити
    } {$reagent} потрібно додати до внутрішнього контейнера розчину

entity-effect-guidebook-artifact-unlock = { $chance ->
        [1] Допомагає
        Допомога *[other]
        } розблокувати інопланетний артефакт.

entity-effect-guidebook-artifact-durability-restore =
    Відновлює довговічність {$restored} в активних вузлах чужорідних артефактів.

entity-effect-guidebook-plant-attribute = { $chance ->
        [1] Регулює
        *[other] налаштувати
    } {$attribute} від {$positive ->
    [true] [color=red]{$amount}[/color]
    *[false] [color=green]{$amount}[/color]
    }

entity-effect-guidebook-plant-cryoxadone = { $chance ->
        [1] Століття назад
        *[other] вік назад
    } рослина, залежно від віку рослини та часу росту

entity-effect-guidebook-plant-phalanximine = { $chance ->
        [1] Відновлює
        *[other] відновлення
    } життєздатність рослини, яка стала нежиттєздатною внаслідок мутації

entity-effect-guidebook-plant-diethylamine = { $chance ->
        [1] Збільшується
        Збільшення *[other]
    } Тривалість життя та/або базове здоров’я рослини з шансом 10% для кожного

entity-effect-guidebook-plant-robust-harvest = { $chance ->
        [1] Збільшується
        Збільшення *[other]
    } потужність рослини на {$increase} до максимуму {$limit}. Примушує рослину втрачати насіння, коли потенція досягає {$seedlesstreshold}. Спроба збільшити ефективність над {$limit} може призвести до зниження врожайності з імовірністю 10%.

entity-effect-guidebook-plant-seeds-add = { $chance ->
        [1] Відновлює
        *[other] відновити
    } насіння рослини

entity-effect-guidebook-plant-seeds-remove = { $chance ->
        [1] Видаляє
        *[other] видалити
    } насіння рослини

entity-effect-guidebook-plant-mutate-chemicals = { $chance ->
        [1] мутує
        *[other] мутує
    } завод з виробництва {$name}
