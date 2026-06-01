# **Invasion: Zotarian Escape**

## Defend humanities last colony ship in this rogue-like space shooter filled with intense waves of enemy ships, upgrades, and boss fights. 

> ### **Features**
- Tower-defense gameplay

- Progressive upgrade systems 

- UI/HUD management

- Wave spawning

- Boss fights

- Collision and projectile systems

> ### **Technologies**
- Godot 4.5

- C#

- Git/GitHub

> ### The game entered in SkillsUSA game development competition placing
- 1st at Districts

- 2nd at State

> ### Technical Challenges 
- Built reusable UI systems for upgrades 

- Managed scene organization and signal communication in Godot

- Created multi-phase boss fight using state management. 

> ### OOP Concepts
 `Encapsulation` 
 - Some enemies have multiple forms. For example, Spider-Bots may appear as one of two different colors. 
 

 `Inheritance` 
 - Bullets and BossBullets are examples of inheritance. Bullet is a base cl


`Abstraction` 
- Upgrade, Weapon, and Enemy systems all use abstraction. Every enemy inherits from the base class "Enemy", All weapons inherit from base class "Weapon" etc... The Upgrade class is an interface or a fully abstract class. Upgrades like the class MachineGunTowerUpgrade inherit from type Upgrade. 

`Polymorphism` 
- The _Ready() method that is called every time a class is instantiated, is overridden for almost every class.

- _Process() method, which is called every frame. An example of polymorphism we created is the shoot method. 

- The "Enemy" base class has a Shoot() method that may be overridden to implement new shooting behavior. 
