# Step 3: Attack State + Simple Damage System

## Задача
Реализовать полноценное состояние атаки для врага и простую систему нанесения урона. Если в проекте уже есть универсальный скрипт атаки — сделай интеграцию через него. Если нет — создай минимальную собственную реализацию, которую легко заменить.

namespace `EnemyAI`.

## Контракты из предыдущих шагов (адаптируйся под реальный код)

**EnemyController**:
- `EnemyData data` — настройки
- `Animator animator`
- `Transform playerTransform`
- `bool IsPlayerDetected`
- `float DistanceToPlayer`
- `EnemyStateMachine StateMachine { get; }`
- `void FaceTarget(Transform target)`

**EnemyStateMachine**:
- `ChangeState(EnemyStateType type)`
- `enum EnemyStateType { Idle, Chase, Attack, Return }`

**EnemyData** — добавить/проверить наличие:
- `float attackRange = 2f`
- `float attackCooldown = 1.5f`
- `float attackDamage = 20f`
- `float attackWindUp = 0.3f` — задержка перед ударом (pre-delay)
- `float attackRecovery = 0.5f` — задержка после удара
- `string attackAnimationTrigger = "Attack"` — имя триггера в Animator

Если каких-то полей в твоём EnemyData не хватает — добавь.

## Что нужно сделать

### 1. IDamageable.cs (`Enemy/Combat/IDamageable.cs`)

Интерфейс для получения урона:
```csharp
public interface IDamageable
{
    void TakeDamage(float amount);
}
```
Простейший интерфейс, ничего лишнего.

### 2. EnemyAttackState.cs — полная замена заглушки

Поведение:
- **Enter()**:
  - Остановить движение
  - Повернуться лицом к игроку
  - Запустить анимацию атаки: `animator.SetTrigger(data.attackAnimationTrigger)`
  - Засечь время: `_stateStartTime = Time.time`
  - Установить флаг `_hasDealtDamage = false`
- **Update()**:
  - Продолжать поворачиваться к игроку во время анимации
  - `elapsed = Time.time - _stateStartTime`
  - **WindUp**: если `elapsed < data.attackWindUp` — ждать (пре-задержка)
  - **Hit**: если `elapsed >= data.attackWindUp` и `!_hasDealtDamage`:
    - Проверить дистанцию до игрока
    - Если `DistanceToPlayer <= attackRange + 0.5f`:
      - Попробовать получить `IDamageable` на игроке: `playerTransform.GetComponent<IDamageable>()`
      - Вызвать `TakeDamage(data.attackDamage)`
    - `_hasDealtDamage = true`
  - **Recovery**: если `elapsed >= data.attackWindUp + data.attackRecovery`:
    - Если игрок всё ещё в `detectionRange` → `ChangeState(EnemyStateType.Chase)`
    - Иначе → `ChangeState(EnemyStateType.Idle)` (или Return — на твой выбор)
  - Если в процессе атаки игрок умер (или компонент уничтожен) — gracefully выйти в Idle
- **Exit()**: ничего особенного, можно сбросить триггер анимации через `animator.ResetTrigger()`

**Важно**: не использовать `WaitForSeconds` или корутины для тайминга — всё через `Time.time` и проверки в Update.

### 3. SimplePlayerDamageReceiver.cs (`Enemy/Combat/SimplePlayerDamageReceiver.cs`)

MonoBehaviour для тестирования. Крепится на GameObject игрока.
- Реализует `IDamageable`
- В `TakeDamage(float amount)`:
  - Выводит в лог: `$"[Player] Taken {amount} damage"`
  - Можно завести `float currentHealth` и уменьшать её (опционально, чисто для проверки)
- **Это временный скрипт для прототипа**, явно пометь в комментарии: `// TODO: заменить на реальную систему здоровья игрока`

### 4. Доработка EnemyController (если нужно)

- Убедиться, что в `EnemyData` подтягиваются новые поля (`attackDamage`, `attackWindUp`, `attackRecovery` и т.д.)
- Если в Idle/Chase состоянии нужно учитывать, что атака может быть прервана — не нужно, оставляем как есть

### 5. EnemyData — проверить/добавить поля

Добавить в `EnemyData`:
```csharp
public float attackDamage = 20f;
public float attackWindUp = 0.3f;
public float attackRecovery = 0.5f;
public string attackAnimationTrigger = "Attack";
```

## Анимация

У врага в Animator должен быть:
- Параметр-триггер типа `Trigger` с именем `Attack` (или как укажешь в `attackAnimationTrigger`)
- Состояние анимации атаки, которое проигрывается по этому триггеру
- Длина анимации должна быть примерно равна `attackWindUp + attackRecovery`

Врагу нужен компонент `Animator` с соответствующим Controller. Создавать аниматор не нужно — только скрипты. В комментариях укажи, как должен быть настроен Animator Controller.

## Поведение: полный цикл

Итоговая логика для прототипа:
```
Idle/Patrol → (игрок в зоне) → Chase → (дистанция атаки) → Attack
                                                              ↓
                                                    (анимация: windup → hit → recovery)
                                                              ↓
                                              игрок рядом? → Chase
                                              игрок далеко? → Return/Idle
```

## Порядок файлов
1. `IDamageable.cs` — новый интерфейс
2. `SimplePlayerDamageReceiver.cs` — новый, временный MonoBehaviour
3. `EnemyAttackState.cs` — полная замена
4. `EnemyData.cs` — доработка (добавить поля)
5. `EnemyController.cs` — доработка при необходимости

## Требования
- Код должен компилироваться
- Все переходы между состояниями работают
- Damage наносится ровно один раз за атаку (флаг `_hasDealtDamage`)
- Если игрок вышел из зоны до hitscan — хит всё равно проходит (анимация уже запущена, отменять не нужно для простоты)
- Чистый код, минимум комментариев, только summary на публичных методах
