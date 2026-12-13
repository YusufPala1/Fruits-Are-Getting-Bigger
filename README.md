# Fruits Are Getting Bigger

A 2D physics-based **Merge Puzzle** game (inspired by *Suika Game*) built in
**Unity (C#)**, engineered around a modular **Manager–Controller–Element**
architecture and a **ScriptableObject-driven** fruit progression system.

## Gameplay & Core Mechanics
* **Physics-Based Fruit Merging:** Drop fruits into a bounded container
  (`BoxHolder`); when two identical fruits collide (`FruitMerge`), they
  merge into the next larger tier in the evolutionary chain and award
  tier-based points.
* **9-Tier Fruit Progression:** Escalating fruit hierarchy configured via
  data assets:  `Strawberry` → `Lemon` → `Pear` → `Apple` →
  `Banana` → `DragonFruit` → `PineApple` → `Watermelon` → `Blueberry` .
* **Two-Slot Next-Fruit Queue:** Top-right HUD preview displays the next
  two randomized fruits (`FruitPicker`) so players can plan drops
  strategically.
* **Overflow Boundary & Session Tracking:** Crossing the top red boundary
  triggers game-over detection (`GameOverControl`), paired with live score
  (`ScoreManager`) and elapsed timer (`TimeManager`) tracking.

## Software Architecture
To keep gameplay logic decoupled from fruit configurations and input
handling, the codebase separates **system managers**, **input controllers**,
**self-contained fruit elements**, and **ScriptableObject data assets**:

* **Managers (`Scripts/GameManager/`):** Centralized system scripts
  coordinating game state, queue generation, scoring, and session timing.
  * `FruitPicker`: Manages randomized spawning pools and updates the
    two-slot upcoming fruit preview queue.
  * `ScoreManager`: Tracks cumulative merge points and updates HUD text.
  * `TimeManager`: Tracks active gameplay duration in real time.
  * `GameOverControl` & `RestartGame`: Monitors container overflow
    conditions and handles clean session resets.
* **Controller (`Scripts/Controller/`):**
  * `ClickController`: Translates player click/tap coordinates into
    bounded horizontal drop positions inside the container.
* **Elements (`Scripts/Fruit/`):**
  * `FruitMerge`: Attached to modular fruit prefabs; validates matching
    `fruitTypeNumber` collisions, prevents double-merge race conditions
    (`isMerged`), spawns the upgraded fruit prefab, and triggers score
    callbacks.
* **Data-Driven Configuration (`Scriptable/`):**
  * `FruitData` (`ScriptableObject`): Stores each fruit's `FruitType`
    enum, tier index (`Type Number`), and `Gain Score` value as standalone
    `.asset` files (`Apple`, `Banana`, `Watermelon`, etc.), allowing easy
    balancing without modifying C# scripts.

## Project Structure
```text
Assets/_Fruit/
├── Prefabs/
│   └── Fruits/         # 9 modular fruit prefabs with physics & colliders
├── Scriptable/
│   ├── FruitData.cs    # ScriptableObject schema (Type, Index, Score)
│   └── Objects/        # Fruit configuration assets (Apple..Watermelon)
└── Scripts/
    ├── Controller/     # ClickController
    ├── Fruit/          # FruitMerge
    └── GameManager/    # FruitPicker, GameOverControl, RestartGame,
                        # ScoreManager, TimeManager
```
