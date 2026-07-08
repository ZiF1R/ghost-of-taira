# Step 2: Detection System + Behavior States (Idle, Chase, Return)

## Задача
Реализовать зону обнаружения игрока и три полноценных состояния ИИ: Idle (с патрулированием), Chase (преследование) и Return (возврат на исходную). Состояние Attack пока остаётся заглушкой.

Все файлы — в namespace `EnemyAI`. Добавляй using-и по необходимости (`UnityEngine`, `UnityEngine.AI` и т.д.).

## Предполагаемая структура из Step 1

От предыдущего шага ожидаются следующие контракты (адаптируйся под фактическую реализацию, если отличается):

**EnemyController** — MonoBehaviour, содержит:
- `EnemyData data` — настройки
- `Transform playerTransform` — ссылка на игрока
- `Animator animator` — аниматор
- `CharacterController` **или** `NavMeshAgent` (проверять через `TryGetComponent`)
- `Transform[] patrolPoints` — точки патруля
- `Vector3 StartPosition` — позиция появления
- `EnemyStateMachine StateMachine { get; }` — ссылка на FSM
- Свойства/методы для движения: `Move(Vector3 destination, float speed)`, `FaceTarget(Transform target)`
- `bool IsPlayerDetected` — игрок в зоне обнаружения
- `float DistanceToPlayer` — дистанция до игрока

**EnemyStateMachine** — FSM:
- `ChangeState(EnemyStateType type)` — смена состояния
- `enum EnemyStateType { Idle, Chase, Attack, Return }`

**EnemyData** — ScriptableObject:
- `detectionRange`, `attackRange`, `chaseSpeed`, `loseDistance`, `idleDuration`, `rotationSpeed`

Если чего-то из этого не хватает — допиши или адаптируй под существующий код.

## Что нужно сделать

### 1. EnemyDetection.cs (`Enemy/Detection/EnemyDetection.cs`)

MonoBehaviour, вешается на отдельный дочерний GameObject с коллайдером-триггером.

- `SphereCollider` (isTrigger = true), радиус — из `EnemyData.detectionRange`
- События: `event Action<Transform> OnPlayerEnter`, `event Action OnPlayerExit`
- `OnTriggerEnter(Collider other)` — если `other.CompareTag("Player")`, вызывает `OnPlayerEnter` и запоминает игрока
- `OnTriggerExit(Collider other)` — если игрок, вызывает `OnPlayerExit` и обнуляет ссылку
- `bool PlayerDetected { get; private set; }`
- `Transform PlayerRef { get; private set; }` — ссылка на обнаруженного игрока

### 2. EnemyIdleState.cs — замена заглушки

Наследует `IState`. Поведение:
- **Enter()**: запомнить время входа. Выбрать первую/следующую точку патруля (если `patrolPoints.Length > 0`). Если точек нет — просто стоять.
- **Update()**:
  - Если `controller.IsPlayerDetected` → `ChangeState(EnemyStateType.Chase)`
  - Если есть точки патруля:
    - Стоять `idleDuration` секунд, затем двигаться к следующей точке
    - Когда дошёл до точки (distance < 0.5f) — снова стоять `idleDuration`, потом к следующей
    - Циклически по точкам
  - Вызывать `FaceTarget()` на текущую точку маршрута во время ожидания для естественного поведения
- **Exit()**: без особой логики

### 3. EnemyChaseState.cs — замена заглушки

- **Enter()**: включить `NavMeshAgent` (или начать движение)
- **Update()**:
  - Если `controller.IsPlayerDetected`:
    - Двигаться к `controller.playerTransform.position` со скоростью `chaseSpeed`
    - Если `DistanceToPlayer <= attackRange` → `ChangeState(EnemyStateType.Attack)` (атака пока заглушка, но триггер должен быть готов)
    - Если `DistanceToPlayer >= loseDistance` → `ChangeState(EnemyStateType.Return)`
    - Поворачиваться лицом к игроку (`FaceTarget`)
  - Иначе → `ChangeState(EnemyStateType.Return)` (если по какой-то причине потеряли)
- **Exit()**: остановить движение

### 4. EnemyReturnState.cs — замена заглушки

- **Enter()**: запомнить `StartPosition` как цель
- **Update()**:
  - Двигаться к `StartPosition`
  - Если `IsPlayerDetected` и `DistanceToPlayer < detectionRange` (не `loseDistance`, а именно `detectionRange`, то есть игрок снова в зоне) → `ChangeState(EnemyStateType.Chase)`
  - Если достиг `StartPosition` (distance < 0.5f) → `ChangeState(EnemyStateType.Idle)`
- **Exit()**: остановить движение

### 5. EnemyAttackState.cs — заглушка

Оставить как есть (просто `Debug.Log`), но:
- В `Enter()` написать `Debug.Log("[EnemyAttackState] Enter — заглушка, атака не реализована")`
- В `Update()` через `attackCooldown` секунд переходить обратно в `Chase` (чтобы не зависнуть)

### 6. Доработка EnemyController (если нужно)

- Добавить поле `EnemyDetection detection` и в `Start()` подписаться на его события:
  - `detection.OnPlayerEnter += OnPlayerDetected` (установить флаг)
  - `detection.OnPlayerExit += OnPlayerLost` (снять флаг)
- Реализовать или убедиться, что есть:
  - `bool IsPlayerDetected`
  - `float DistanceToPlayer` — вычисляется через `Vector3.Distance`
  - `void Move(Vector3 destination, float speed)` — движение через `NavMeshAgent.SetDestination()` или `CharacterController.Move()`
  - `void FaceTarget(Vector3 target)` — плавный поворот с `rotationSpeed` через `Quaternion.Slerp` или `RotateTowards`

## Движение

Приоритет — **NavMeshAgent**. Если компонент не найден, используй `CharacterController.Move()`. У States не должно быть прямой зависимости от конкретного компонента — вся работа через методы `EnemyController.Move()` и `EnemyController.FaceTarget()`.

## Требования
- Все состояния корректно реагируют на потерю/обнаружение игрока
- Chase прерывается только если игрок ушёл за `loseDistance`
- Return проверяет зону обнаружения по пути — если игрок снова рядом, переключается обратно в Chase
- Код чистый, без дублирования
- Если используется NavMeshAgent — не забыть `NavMeshAgent.isStopped` и `NavMeshAgent.ResetPath()` при Exit
- Обрабатывать случай, когда `patrolPoints` пустой — просто стоять на месте в Idle

## Порядок файлов
1. `EnemyDetection.cs` — новый
2. `EnemyIdleState.cs` — полная замена
3. `EnemyChaseState.cs` — полная замена
4. `EnemyReturnState.cs` — полная замена
5. `EnemyAttackState.cs` — доработка (добавить переход обратно в Chase через cooldown)
6. `EnemyController.cs` — доработка (добавить интеграцию с Detection, метод Move, FaceTarget)

Все файлы должны быть полными, компилируемыми. Проверь что нет циклических зависимостей и все ссылки корректны.
