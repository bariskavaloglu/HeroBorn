# 🗡️ Hero Born

A 3D action-adventure game built with **Unity**, featuring combat, exploration, item collection, and enemy encounters in a dynamic environment.

---

## 🎮 Gameplay

Navigate through the world, fight enemies, collect coins and items, and survive against waves of foes. The game supports multiple input methods including keyboard & mouse, gamepad, touch, and joystick.

---

## 🕹️ Controls

### Keyboard & Mouse

| Action    | Key / Input         |
|-----------|---------------------|
| Move      | `W A S D` or Arrow Keys |
| Look      | Mouse Movement      |
| Attack    | Left Mouse Button / `Enter` |
| Jump      | `Space`             |
| Sprint    | `Left Shift`        |
| Crouch    | `C`                 |
| Interact  | `E` (Hold)          |
| Previous Item | `1`           |
| Next Item | `2`                 |

### Gamepad

| Action    | Button                  |
|-----------|-------------------------|
| Move      | Left Stick              |
| Look      | Right Stick             |
| Attack    | West Button (Square/X)  |
| Jump      | South Button (Cross/A)  |
| Sprint    | Left Stick Press        |
| Interact  | North Button (Triangle/Y) |
| Crouch    | East Button (Circle/B)  |
| Previous Item | D-Pad Left        |
| Next Item | D-Pad Right             |

---

## 📁 Project Structure

```
Assets/
├── Animations/
│   └── EnemyAnimator.controller   # Enemy animation state machine
├── Audio/
│   ├── BONKING IN THE FOREST.mp3  # Background music
│   ├── Footsteps.mp3              # Player footstep SFX
│   ├── TakeDamage.mp3             # Damage sound
│   ├── freesound_community-coin_c_02.mp3       # Coin pickup SFX
│   ├── freesound_community-pick-up-sfx.mp3     # Item pickup SFX
│   ├── freesound_community-single-pistol-gunshot.mp3  # Gunshot SFX
│   ├── timmysnake-8-bit-machine-gun.mp3        # Machine gun SFX
│   └── u_b32baquv5u-8-bit-explosion-3.mp3     # Explosion SFX
├── Images/
│   └── Hero Born.jpg              # Game artwork / splash image
├── Materials/
│   ├── BlueMat.mat
│   ├── BoxMat.mat
│   ├── CoinMat.mat
│   ├── GreenMat.mat
│   ├── GroundMat.mat
│   └── Lit Variant 1-4.mat        # Lighting material variants
└── InputSystem_Actions.inputactions  # Unity Input System configuration
```

---

## 🔊 Audio

The game includes a full set of sound effects and background music:

- **Background Music** — Atmospheric forest-themed soundtrack
- **Footsteps** — Player movement audio
- **Combat SFX** — Gunshot, machine gun, and explosion sounds
- **Feedback SFX** — Coin collection, item pickup, and damage sounds

---

## 🛠️ Built With

- **Unity** (Universal Render Pipeline)
- **Unity Input System** — Multi-platform input handling (Keyboard & Mouse, Gamepad, Touch, Joystick, XR)
- **Unity Animator** — Enemy animation state machine

---

## 🚀 Getting Started

1. Clone this repository
2. Open the project in **Unity 2021.3+** (or compatible version)
3. Open the main scene from the `Scenes/` folder
4. Press **Play** in the Unity Editor to start the game

---

## 📜 License

This project was created for learning purposes. Audio assets sourced from [Freesound.org](https://freesound.org) under their respective licenses.

---

## 🙏 Credits

- Audio assets from the Freesound community
- Built following the *Hero Born* Unity learning path
