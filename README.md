# Real-Time Strategy Game

A small 3D real-time strategy game built with Unity. Buy soldiers, select them with a drag box, and command them across an arena with NavMesh pathfinding while waves of enemies spawn and attack.

## Gameplay Video

https://github.com/user-attachments/assets/75b50f16-c42b-4d1e-9a28-8b2765ae156a

## Game Overview

You command an army in a walled arena filled with obstacles. Gold slowly accumulates over time, and you spend it on new allied soldiers. Select one or many units, click on the ground to send them anywhere, and let them fight the enemies that keep spawning from the other side. Every unit finds its own path around walls and obstacles.

## Features

- **RTS camera** – Move with WASD, rotate with the right mouse button, and scroll to the screen edges like in a classic strategy game
- **Unit selection** – Click a unit or drag a selection box to select several at once, with a green highlight for selected units
- **Click-to-move commands** – Selected units walk to the clicked point using NavMesh pathfinding
- **Obstacle avoidance** – Walls and cylinders are baked into the NavMesh so units walk around them
- **Buying units** – Spend gold to summon new allies with the `B` key
- **Gold economy** – Gold increases automatically over time
- **Enemy waves** – Enemies spawn at random intervals, detect nearby soldiers and charge at them
- **Animated combat** – Idle, run and attack animations driven by an Animator
- **Sound** – Background battle music and sword attack sound effects
- **Live HUD** – Gold, allies left and enemies left displayed on screen
- **Inheritance-based units** – Ally and enemy units share a common base class

## Controls

| Input                  | Action                              |
|------------------------|-------------------------------------|
| W A S D                | Move the camera                     |
| Q / E                  | Camera rotation and height          |
| Right mouse button     | Rotate the camera                   |
| Left click             | Select a unit                       |
| Left click + drag      | Select multiple units with a box    |
| Left click on ground   | Move selected units                 |
| B                      | Buy a new ally                      |
