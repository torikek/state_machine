# Машина состояний в Godot

Учебный проект демонстрирует паттерн State для управления персонажем в 3D. Персонаж `Man` самостоятельно патрулирует, преследует красный шар, атакует его, отступает при низком здоровье и восстанавливается. При смене состояния внешний вид персонажа не меняется: название состояния выводится в консоль Godot.

## Запуск

1. Установите Godot 4.7 с поддержкой .NET и .NET SDK 8.0. В проекте указан `Godot.NET.Sdk` версии 4.7.2.
2. Откройте файл `project.godot` в Godot.
3. Соберите C#-проект кнопкой сборки в редакторе.
4. Запустите проект клавишей **F5**. Основная сцена — `scenes/Field.tscn`.
5. Откройте вкладку **Вывод** в нижней части редактора, чтобы наблюдать за состояниями и уроном.

Управление с клавиатуры не требуется: поведение персонажа автоматическое.

## Сцены и компоненты

```text
Field (Node3D)
├── MeshInstance3D               — видимая поверхность поля
├── FloorBody (StaticBody3D)
│   └── CollisionShape3D         — коллизия пола
├── Node3D (Ball.tscn)           — красный шар, цель персонажа
├── Man (Man.tscn)               — управляемый машиной персонаж
├── Camera3D
└── WorldEnvironment
    └── AreaLight3D

Man (CharacterBody3D)
├── MeshInstance3D               — внешний вид персонажа
├── CollisionShape3D             — коллизия персонажа
└── StateMachine (Node)
    ├── Patrol
    ├── Chase
    ├── Attack
    ├── Retreat
    └── Recover

Ball (CharacterBody3D)
├── MeshInstance3D               — внешний вид шара
└── CollisionShape3D             — коллизия шара
```

В сцене `Field` у экземпляра `Man` в свойстве **Target** задана ссылка на шар. Свойство **Initial State** узла `StateMachine` указывает на `Patrol`.

## Классы

- `Man` — физическое тело персонажа; хранит параметры движения и здоровья, обнаруживает столкновение с целью и применяет урон.
- `StateMachine` — хранит текущее состояние, обновляет его и выполняет переход по запросу состояния. При переходе вызывает `Exit()` предыдущего состояния и `Enter()` нового.
- `State` — абстрактный базовый класс с методами `Enter()`, `PhysicsUpdate()` и `Exit()` и доступом к машине и персонажу.
- `PatrolState`, `ChaseState`, `AttackState`, `RetreatState`, `RecoverState` — конкретные состояния с собственным поведением и условиями переходов.

### UML-диаграмма классов

Диаграмма содержит все поля, свойства и методы, объявленные в скриптах проекта. Унаследованные члены Godot отдельно не перечислены. Обозначения доступа: `+` — public, `-` — private, `#` — protected, `~` — internal. У свойств `State.Machine`, `StateMachine.Entity`, `StateMachine.CurrentState`, `Man.Health` и `Man.PatrolCenter` сеттер приватный; `State.Entity`, `Man.HasTarget` и `Man.DistanceToTarget` доступны только для чтения. Параметры с атрибутом `[Export]` доступны в инспекторе Godot.

```mermaid
classDiagram
    Node <|-- State
    Node <|-- StateMachine
    CharacterBody3D <|-- Man
    State <|-- PatrolState
    State <|-- ChaseState
    State <|-- AttackState
    State <|-- RetreatState
    State <|-- RecoverState
    StateMachine --> Man : управляет
    StateMachine --> State : текущее состояние
    State --> StateMachine : запрашивает переход

    class State {
        <<abstract>>
        #StateMachine Machine
        #Man Entity
        ~Initialize(StateMachine machine) void
        +Enter() void
        +PhysicsUpdate(double delta) void
        +Exit() void
    }
    class StateMachine {
        +State InitialState
        +Man Entity
        +State CurrentState
        +_Ready() void
        +_PhysicsProcess(double delta) void
        +ChangeState(State nextState) void
    }
    class Man {
        +float Gravity
        +Node3D Target
        +float MaxHealth
        +float DamageFromBall
        +float DamageInterval
        +float DetectionRadius
        +float AttackDistance
        +float LeaveAttackDistance
        +float SafeDistance
        +float LowHealthThreshold
        +float MoveSpeed
        +float PatrolRadius
        +float RecoverPerSecond
        +float MaxRetreatTime
        +float MaxRecoverTime
        +float Health
        +Vector3 PatrolCenter
        -float _damageCooldown
        +bool HasTarget
        +float DistanceToTarget
        +_Ready() void
        +HorizontalDirectionTo(Vector3 position) Vector3
        +MoveToward(Vector3 position) void
        +Heal(double delta) void
        +SetHorizontalVelocity(Vector3 velocity) void
        +_PhysicsProcess(double delta) void
    }
    class PatrolState {
        -int _direction
        +PhysicsUpdate(double delta) void
    }
    class ChaseState {
        +PhysicsUpdate(double delta) void
    }
    class AttackState {
        +float AttackInterval
        -float _attackTimer
        +Enter() void
        +PhysicsUpdate(double delta) void
    }
    class RetreatState {
        -float _elapsed
        +Enter() void
        +PhysicsUpdate(double delta) void
    }
    class RecoverState {
        -float _elapsed
        +Enter() void
        +PhysicsUpdate(double delta) void
    }
```

## Состояния и переходы

| Состояние | Поведение | Переходы |
| --- | --- | --- |
| `Patrol` | Двигается между двумя точками около начального положения. | Цель в радиусе обнаружения → `Chase`. |
| `Chase` | Двигается к цели. | Цель потеряна или слишком далеко → `Patrol`; здоровье низкое → `Retreat`; цель в радиусе атаки → `Attack`. |
| `Attack` | Продолжает двигаться к шару и периодически сообщает об атаке в консоль. Сам шар не получает урон. | Цель потеряна или слишком далеко → `Patrol`; здоровье низкое → `Retreat`; цель вышла из радиуса атаки → `Chase`. |
| `Retreat` | Удаляется от цели. | Цель исчезла, достигнута безопасная дистанция или истекло максимальное время → `Recover`. |
| `Recover` | Останавливается и восстанавливает здоровье. | При полном здоровье или по истечении времени: цель отсутствует или далеко → `Patrol`; цель в радиусе атаки → `Attack`; иначе → `Chase`. |

В `Chase` и `Attack` сначала проверяется потеря цели, затем низкое здоровье, затем дистанция атаки. Расстояния до цели измеряются по горизонтали. Для входа в атаку и выхода из неё используются разные пороги, чтобы уменьшить частоту переключений на границе.

```mermaid
stateDiagram-v2
    [*] --> Patrol
    Patrol --> Chase: цель обнаружена
    Chase --> Patrol: цель потеряна
    Chase --> Attack: цель рядом
    Chase --> Retreat: низкое здоровье
    Attack --> Patrol: цель потеряна
    Attack --> Chase: цель отошла
    Attack --> Retreat: низкое здоровье
    Retreat --> Recover: безопасная дистанция, тайм-аут или цель исчезла
    Recover --> Patrol: восстановление завершено, цель далеко или отсутствует
    Recover --> Chase: восстановление завершено, цель обнаружена
    Recover --> Attack: восстановление завершено, цель рядом
```

При столкновении с назначенной целью `Man` теряет здоровье не чаще одного раза за заданный интервал. После получения урона здоровье и его максимум выводятся в консоль. Шар урон не получает.

## Настройки

Параметры находятся в инспекторе экземпляра `Man` на сцене `Field`:

- `Target` — ссылка на цель; `Gravity` и `Move Speed` — гравитация и скорость движения.
- `Max Health`, `Damage From Ball`, `Damage Interval` — максимальное здоровье, урон при столкновении и интервал между попаданиями.
- `Detection Radius`, `Attack Distance`, `Leave Attack Distance`, `Safe Distance` — дистанции обнаружения, входа в атаку, выхода из неё и отступления.
- `Low Health Threshold` — порог здоровья для отступления; `Patrol Radius` — расстояние до точек патрулирования от начального положения.
- `Recover Per Second`, `Max Retreat Time`, `Max Recover Time` — скорость восстановления и ограничения времени состояний.

Интервал сообщений об атаке `Attack Interval` настраивается у узла `Man/StateMachine/Attack` в сцене `Man`.

## Проверка поведения

1. Запустите проект и откройте **Вывод**. Должно появиться сообщение о начальном состоянии `Patrol`, а после обнаружения шара — о переходах в `Chase` и `Attack`.
2. Дождитесь столкновения с шаром. В консоли должны появиться сообщения о полученном уроне и оставшемся здоровье.
3. При достижении порога здоровья должны появиться состояния `Retreat`, затем `Recover`. После восстановления персонаж снова выберет состояние в зависимости от расстояния до цели.
4. Чтобы проверить патрулирование без преследования, в редакторе перед запуском отодвиньте шар за пределы `Detection Radius`. Чтобы проверить потерю цели во время работы, измените её положение через вкладку **Удалённо** в дереве сцены.

Если персонаж остаётся в `Patrol`, проверьте, назначен ли шар в свойстве `Target`, и находится ли он в радиусе `Detection Radius`. Если урон не появляется, проверьте расположение и размеры коллизий персонажа и шара.
