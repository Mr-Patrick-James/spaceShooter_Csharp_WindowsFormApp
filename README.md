# Space Shooter

A classic top-down space shooter built with C# and Windows Forms (.NET Framework 4.7.2).

Dodge enemy fire, blast ships out of the sky, and see how long you can survive as the enemies get faster.

---

## Gameplay

- Three enemy ships descend from the top of the screen and shoot back at you
- Enemies respawn after being destroyed or passing the bottom of the screen
- The game gets progressively harder as your score increases
- You have 100 HP — lose it all and it's game over

## Controls

| Key | Action |
|-----|--------|
| ← / → Arrow Keys | Move left / right |
| Space | Shoot |
| Enter | Restart after game over |

## Difficulty Scaling

| Score | Enemy Speed | Enemy Bullet Speed |
|-------|-------------|-------------------|
| 0     | 6           | 8                 |
| 5     | 10          | 12                |
| 10    | 15          | 18                |
| 20    | 20          | 25                |

## Requirements

- Windows
- Visual Studio (2019 or later recommended)
- .NET Framework 4.7.2

## Running the Game

1. Clone the repo
2. Open `spaceShooter.sln` in Visual Studio
3. Hit **F5** to build and run
