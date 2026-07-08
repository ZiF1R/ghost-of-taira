# Step 1: FSM Infrastructure + Enemy Controller + Data

## Задача
Разработать ядро FSM для ИИ врага: интерфейс состояния, базовый класс конечного автомата, FSM врага, главный контроллер врага и ScriptableObject с настройками.

Все скрипты — обычные C# файлы для Unity. Папки создавать не нужно, только сами `.cs` файлы. Используй **namespace EnemyAI**.

## Контекст проекта
- Unity 2022+, URP, 3D изометрия
- Souls-like в сеттинге древней Японии, этап combat prototype
- У игрока уже есть своя FSM (другой разработчик), этот ИИ должен использовать схожий паттерн для совместимости
- Все скрипты разместить в мысленной иерархии: `Assets/Scripts/Enemy/`

## Требования к архитектуре

### 1. IState (`Enemy/FSM/IState.cs`)
Интерфейс состояния. Должен содержать:
- `void Enter()` — вход в состояние
- `void Update()` — каждый кадр
- `void FixedUpdate()` — физика (опционально, можно не включать)
- `void Exit()` — выход из состояния

### 2. StateMachine (`Enemy/FSM/StateMachine.cs`)
Базовый класс (можно абстрактный) для конечного автомата. Должен:
- Хранить текущее состояние (`IState currentState`)
- Иметь метод `Initialize(IState startState)` — запуск с указанного состояния
- Иметь метод `ChangeState(IState newState)` — смена состояния с вызовом `Exit()` у старого и `Enter()` у нового
- Вызывать `currentState.Update()` в `Update()` и `currentState.FixedUpdate()` в `FixedUpdate()`

### 3. EnemyStateMachine (`Enemy/FSM/EnemyStateMachine.cs`)
Наследует `StateMachine`. Должен:
- Хранить состояния в словаре: `Dictionary<EnemyStateType, IState>`
- `Enum EnemyStateType` внутри класса: Idle, Chase, Attack, Return
- Метод `AddState(EnemyStateType type, IState state)`
- Метод `ChangeState(EnemyStateType type)` — обёртка для смены по типу
- `Update()` и `FixedUpdate()` — пробрасывает в базовый класс

### 4. EnemyController (`Enemy/EnemyController.cs`)
Главный MonoBehaviour на GameObject врага. Должен:
- Публичные поля:
  - `EnemyData data` — ссылка на ScriptableObject с настройками
  - `Transform playerTransform` — ссылка на игрока (задаётся в инспекторе)
  - `Animator animator`
  - `CharacterController characterController` (или Rigidbody — на твой выбор, но пиши под CharacterController)
  - `Transform[] patrolPoints` — точки патруля
- В `Awake()` или `Start()`:
  - Создаёт экземпляр `EnemyStateMachine`
  - Создаёт экземпляры всех состояний (IdleState, ChaseState, AttackState, ReturnState) **как заглушки с простым Debug.Log**
  - Регистрирует их через `AddState()`
  - Инициализирует FSM с IdleState
- Свойство `Vector3 StartPosition` — позиция, где враг появился (запоминается в Start)
- Методы для доступа из состояний (можно через свойства):
  - `NavMeshAgent Agent` (если решишь использовать NavMesh — опционально)
  - `EnemyStateMachine StateMachine` (только get)
  - Вращай врага лицом к цели через `transform.LookAt()` с интерполяцией

### 5. EnemyData (`Enemy/EnemyData.cs`)
ScriptableObject. CreateAssetMenu attribute: "EnemyAI/Enemy Data". Поля (все публичные или сериализуемые):
- `float detectionRange = 8f` — радиус обнаружения игрока
- `float attackRange = 2f` — дистанция атаки
- `float chaseSpeed = 3.5f` — скорость преследования
- `float loseDistance = 12f` — дистанция, при которой враг теряет игрока
- `float attackCooldown = 1.5f` — кулдаун атаки
- `float idleDuration = 3f` — время ожидания в Idle перед сменой точки патруля
- `float rotationSpeed = 5f` — скорость поворота

## Требования к коду
- Чистый код: понятные названия, регионы для группировки, XML-комментарии summary на публичных методах
- Без избыточных абстракций — только то, что нужно
- Null-проверки в Awake/Start на обязательные компоненты
- Код должен компилироваться в Unity (но состояния-заглушки пока не делают логику)
- Состояния-заглушки (Idle, Chase, Attack, Return) создай как отдельные классы в папке `States` с минимальной реализацией: в `Enter()` пишут `Debug.Log($"[{GetType().Name}] Enter")` и т.д.
- CombatSystem пока не трогаем — атака будет в следующем шаге

## Формат вывода
Создай каждый файл отдельно с полным содержимым. Порядок:
1. `IState.cs`
2. `StateMachine.cs`
3. `EnemyStateMachine.cs`
4. `EnemyData.cs`
5. `EnemyController.cs`
6. `EnemyIdleState.cs`
7. `EnemyChaseState.cs`
8. `EnemyAttackState.cs`
9. `EnemyReturnState.cs`

Каждый файл должен быть полным, компилируемым, с использованием `UnityEngine` и `System.Collections.Generic`.
