# Hero Born

A third-person 3D action game built in **Unity 6 (URP)**. Explore the level, collect every coin and shoot the patrolling enemies before they wear down your health.

Built as a course project, with a focus on object-oriented design and clean game architecture.

![Hero Born](Assets/Images/Hero%20Born.jpg)

## Gameplay

- **Win:** collect all coins in the level (the HUD shows `Coins: x / total`).
- **Lose:** health drops to zero after enemy contact.
- Pick up a weapon to switch from single shots to automatic fire.
- The end screen shows collected coins and the number of enemies killed.

## Controls

| Action | Input |
|---|---|
| Move | `W A S D` / arrow keys |
| Look / aim | Mouse |
| Shoot | Left mouse button (hold for automatic fire after the weapon pickup) |

## Architecture

### Class hierarchy

```
MonoBehaviour
└── CharacterBase  (abstract)  : IDamageable, IMovable
    ├── PlayerCharacter
    └── EnemyBase  (abstract)  : IPatrol
        ├── BorderPatrolEnemy   walks back and forth between fixed points
        └── RandomPatrolEnemy   wanders to random points inside an area
```

- **Interfaces** (`IDamageable`, `IMovable`, `IPatrol`, `ICollectible`) define behaviour contracts, so damage, movement and pickups work the same way for every object that implements them.
- **Abstract base classes** hold shared state such as health, speed and death handling. Subclasses override only what differs (`Move()`, `Patrol()`).
- **Polymorphism:** bullets call `TakeDamage()` on anything that is `IDamageable`, without knowing whether it is the player or an enemy.

### Managers (Singleton pattern)

- `GameManager` tracks coins, health UI, win and game-over states, and keeps a `List<string>` of killed enemies. `GetKilledEnemies()` returns a copy, so other classes can't change the list.
- `AudioManager` plays background music and sound effects from one place.

### Other systems

- Footstep sounds tied to movement (`FootstepHandler`)
- Enemy animation driven by movement speed (`EnemyAnimatorController`)
- Collectibles: coins and a weapon pickup, both implementing `ICollectible`

## Project structure

```
Assets/
  Scripts/
    Base/          CharacterBase, EnemyBase
    Interfaces/    IDamageable, IMovable, IPatrol, ICollectible
    Player/        PlayerCharacter, PlayerMovement, PlayerShooter, BulletScript, CameraFollow
    Enemy/         BorderPatrolEnemy, RandomPatrolEnemy, EnemyAnimatorController
    Collectibles/  CoinCollectible, WeaponPickup
    Managers/      GameManager
    Audio/         AudioManager
    Handlers/      FootstepHandler
    UI/            StartGame
  Scenes/          MainMenu, GameScene
  Prefabs/         Bullet, Coin, enemies
  Audio/           music and sound effects
```

## Running the project

1. Install **Unity 6000.3.9f1** (or a newer Unity 6 version) with Unity Hub.
2. Clone the repository and open the folder in Unity Hub (**Add project from disk**).
3. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

## Credits

- Character models and controller base: Unity **Starter Assets – Third Person**
- Text rendering: **TextMesh Pro**
- Sound effects: Pixabay / Freesound community contributors
