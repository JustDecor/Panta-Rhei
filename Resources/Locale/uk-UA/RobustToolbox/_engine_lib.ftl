# Службові повідомлення локалізатора рушія (граматичні функції THE(), SUBJECT() тощо).
# В українській мові немає артиклів, а займенники змінюються за відмінками,
# тому форми підібрані під найуживаніші випадки в контенті.
# Без цього файлу гра підставляє англійські "the", "he", "she", "his" тощо.

# THE(): артикля в українській немає, лишаємо просто назву.
zzzz-the = { $ent }

# SUBJECT(): називний відмінок.
zzzz-subject-pronoun = { GENDER($ent) ->
    [male] він
    [female] вона
    [epicene] вони
   *[neuter] воно
}

# OBJECT(): знахідний відмінок.
zzzz-object-pronoun = { GENDER($ent) ->
    [male] його
    [female] її
    [epicene] їх
   *[neuter] його
}

# DAT-OBJ(): давальний відмінок ("йому", "їй").
zzzz-dat-object = { GENDER($ent) ->
    [male] йому
    [female] їй
    [epicene] їм
   *[neuter] йому
}

# GENITIVE(): форма після прийменника ("у нього", "у неї").
zzzz-genitive = { GENDER($ent) ->
    [male] нього
    [female] неї
    [epicene] них
   *[neuter] нього
}

# POSS-PRONOUN(): присвійний займенник ("його", "її", "їхній").
zzzz-possessive-pronoun = { GENDER($ent) ->
    [male] його
    [female] її
    [epicene] їхній
   *[neuter] його
}

# POSS-ADJ(): присвійне слово перед іменником ("його", "її", "їхній").
# Увага: "їхній" не узгоджується з родом іменника, це обмеження системи.
zzzz-possessive-adjective = { GENDER($ent) ->
    [male] його
    [female] її
    [epicene] їхній
   *[neuter] його
}

# REFLEXIVE(): зворотний займенник.
zzzz-reflexive-pronoun = { GENDER($ent) ->
    [epicene] себе
   *[other] себе
}

# CONJUGATE-BE(): дієслово "бути" в теперішньому часі.
zzzz-conjugate-be = { GENDER($ent) ->
    [epicene] є
   *[other] є
}

# CONJUGATE-HAVE(): дієслово "мати".
zzzz-conjugate-have = { GENDER($ent) ->
    [epicene] мають
   *[other] має
}

# CONJUGATE-BASIC(): повертає першу форму для множини і другу для однини.
zzzz-conjugate-basic = { GENDER($ent) ->
    [epicene] { $first }
   *[other] { $second }
}
