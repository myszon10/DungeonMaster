# Dungeon Master
A fully-featured **console RPG game** developed in **C#** as a semester-long Object-Oriented Design project.  
The game evolves step-by-step from a single-room prototype into a **networked multiplayer dungeon crawler** with combat, items, enemies, effects, and dynamic behaviors.

The final version supports **real-time multiplayer** using **TCP**, **JSON serialization**, and a **server-authoritative architecture**.

---

## Features Overview
- Procedurally generated dungeons
- Multiple players sharing one world (up to 9 players)
- Turn-based combat with multiple weapon types and attack styles
- Inventory system with two hands and two-handed weapons
- Temporary & permanent potion effects
- Enemies with **dynamic AI** behaviors 
- Real-time multiplayer using TCP + JSON DTOs
- Clean separation using MVC architecture

---

## Design Patterns Used

|Pattern|Usage|
|---|---|
|**Decorator**|Item and weapon modifiers (e.g. damage, luck effects)|
|**Builder**|Dungeon generation and dynamic instruction creation|
|**Singleton**|Centralized game presentation / console output|
|**Chain of Responsibility**|Keyboard input handling and command processing|
|**Observer**|Time-based potion effects and turn updates|
|**Visitor**|Combat system (weapon × attack type combinations)|
|**Model–View–Controller (MVC)**|Refactored architecture for multiplayer|
|**Strategy**|Runtime-changeable enemy behaviors (aggressive, calm, fleeing)|

---

## Multiplayer Architecture
- **Server-Client model**
- Server is authoritative over game state
- Communication via **TCP sockets**
- Messages serialized as **JSON DTOs**
- Clients send player actions; server broadcasts state updates
- Supports up to **9 concurrent players**

---

## How to Run
#### 1. **Start the application**
You will see:
```
Start as (S)erver or (C)lient? 
```
#### 2. Server mode
1. Press `S`
2. Enter a port number (Default: `5555`)
3. Server starts listening for connections
	- Each player is assigned an ID **1-9**
4. When all players connect, press `X` to start the game
#### 3. Client mode
1. Press `C`
2. Enter server address and port
3. Wait for the server to start the game
> To play locally, open **multiple console windows** and start one server and multiple (or one) clients

Each player is represented by a "¶" symbol with a unique color

**IMPORTANT:** When launching the game in client mode, use the terminal in **FULLSCREEN MODE**

---

## Screenshots

- Game map:
  ![](screenshots/game.png)
- Combat:
  ![](screenshots/combat.png)
