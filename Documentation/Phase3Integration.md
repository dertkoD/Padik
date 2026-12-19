# Интеграция боёвки Phase 3

Рабочий пример находится в `Assets/Scenes/CombatLab.unity`. Параметры приведены в [GameplayConfigs.md](GameplayConfigs.md). Для проверки боёвки используйте сохранённую CombatLab. Интеграция в `MVPScene` выполняется отдельно.

## Оружие и аптечки

| Ассет относительно `Assets/_Project` | Назначение |
|---|---|
| `Prefabs/Items/BottlePickup.prefab` | Подбираемая бутылка. Содержит заготовленный снаряд и `BottleShatter`. |
| `Prefabs/Items/KnifePickup.prefab` | Подбираемый нож. Содержит снаряд с `WeaponProjectile`. Настройки урона и кровотечения берутся из `KnifeWeaponConfig` и `KnifeBleedConfig`. |
| `Prefabs/Items/PipeWeaponView.prefab` | Вид и анимации трубы. Отладочная клавиша O экипирует её при свободных руках. Для будущего сценового подбора существующая точка входа — `PlayerCombat.TryEquipMelee(view)`. |
| `Prefabs/Items/HealthPickup.prefab` | Аптечка с подбором при контакте. |

У экземпляров бутылки и ножа назначьте `WeaponPickup.player` на `PlayerWeapon` игрока этой сцены. Оставьте триггер, визуал и неактивный снаряд из префаба. У аптечки назначьте `HealthPickup.player` на `PlayerHealth` игрока. Положения объектов подгоняйте под фактическую высоту пола и доступность для капсулы игрока.

## Выбиваемые двери

Образец — `Lab Door Kick Entrance` в CombatLab. Установленная дверь использует `ApartmentDoor` с назначенным `DoorFlight`. Настройте `DamageableRegistration` на коллайдеры установленной двери и реестр игрока. В `DoorFlight` назначьте `DoorFlightConfig`, кинематический `Rigidbody`, выключенный коллайдер полёта, массив установленных коллайдеров, капсулу игрока и его реестр урона. Дверь переключает свои коллайдеры при пинке. Свободное пространство за проёмом должно допускать вылет и последующее открытие прохода.

## Враги

За основу используйте `Prefabs/Combat/Gopnik.prefab` или `GopnikGroup.prefab`. `EnemyHealth`, `EnemyMovement` и `EnemyStateMachine` используют общий корневой объект с `CharacterController`. Проверьте связи логики движения, перцепции, атаки и визуала в Inspector. У экземпляра назначьте:

- `EnemyTarget` игрока в `EnemyStateMachine` и ссылки `BillboardView` на его камеру.
- `DamageableRegistration.receiver` на `EnemyHealth`, а `registry` на реестр игрока. В массиве коллайдеров укажите тело и дополнительные зоны, по которым должны проходить удары.
- `EnemyBleeding.health` на здоровье врага и обратную ссылку `EnemyHealth.bleeding`. Компонент кровотечения в покое выключен.
- `EnemyBloodVfx` со ссылками на здоровье, `BloodHitConfig` и подготовленный `BloodHit`. Для группового врага добавьте экземпляр в состав нужного `EnemyGroup`.

Прямой и периодический урон проходят через `IDamageable.ReceiveDamage(in DamageInfo)`. Ближний удар бутылкой может передавать время стана в `DamageInfo.StunDuration`. Нож передаёт конфиг кровотечения в `DamageInfo.Bleeding`, а тики идут через `EnemyHealth`. Внешние стан и толчок идут через `ApplyControl`. Пинок и апперкот используют отдельные входы `ApplyKickKnockback` и `ApplyUppercutLaunch`. `EnemyMovement` объединяет горизонтальный импульс и вертикальное движение в одном вызове `CharacterController.Move`. Временные состояния остаются на экземплярах.

## Что перенести в основную сцену

1. Проверьте, что игрок использует актуальный `Player.prefab` и его общие ассеты ввода, HUD, камеры и боёвки. Fisheye и кольцо кулдауна уже приходят через префаб и конфиги.
2. Расставьте нужные экземпляры `BottlePickup` и `KnifePickup` и привяжите их к игроку. Настройте двери по примеру `Lab Door Kick Entrance`, затем назначьте реестры, цель и камеру на врагах.
3. Добавьте в игровую сцену только выбранную для уровня расстановку. `Knife Debug Projectiles`, манекены и контрольные группы `Enemy Impact Tests` и `Uppercut + Kick Tests` предназначены для проверки в CombatLab. Настройки отключённой агрессии у этих групп тоже относятся к тестовой сцене.
4. После интеграции проверьте перезапуск целевой сцены и её доступность через действующий Build Profile, если планируется самостоятельная сборка.
