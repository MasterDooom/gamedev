# Submission Notes — Unity Foundations Showcase

Repository: https://github.com/MasterDooom/gamedev

Open the project in Unity 2022.3 LTS. On its first open, the **Coursework** scene is generated automatically. Press Play and use **WASD/arrow keys** to move; press **Space** to change the spinner colour.

## Stage 1

### Task 1 — Setup and Installation
Commit: `2594000` — Unity 2022.3 LTS project configuration.

Learned: Unity projects separate assets, packages, and project settings. The project is configured for a 1280×720 game window. A Unity `.gitignore` keeps generated Library files out of source control.

### Task 2 — Editor Exploration
Commit: generated scene in final project commit.

Learned: The scene has a named hierarchy with a cube, sphere, and disc-style sprite object. Each object uses its Transform for position, rotation, and scale. Parent groups keep the mini scene and interactive arena organized.

### Task 3 — Official Tutorial
Commit: `2594000` — project foundation, with the tutorial concepts demonstrated in the final scene.

Learned: I followed the beginner first-project workflow: create a scene, add GameObjects, attach components, and enter Play mode. Unity components add behaviour to GameObjects. The Console is used to inspect runtime messages.

### Task 4 — Hello World Script
Commit: `ec4fe7d`

Learned: `Start()` runs when the game starts. `Debug.Log` sends messages to the Console. `InvokeRepeating` runs a method once per second and prints the increasing counter.

### Task 5 — Make an Object Move
Commit: `ea78312`

Learned: `Update()` runs every frame. `Mathf.PingPong` creates smooth back-and-forth motion. The serialized speed field can be changed directly in the Inspector.

### Task 6 — Spin and Change Color
Commit: `09deb5e`

Learned: `Transform.Rotate` rotates an object continuously. `Input.GetKeyDown` detects a key press. A renderer material can be assigned a new colour at runtime.

### Task 7 — Mini Scene Build
Commit: final project commit.

Learned: I combined multiple components into one visible scene. It contains moving, spinning, and key-reactive objects. The camera background colour and HUD make the scene presentation-ready.

## Stage 2

### Task 1 — Player Movement
Commit: `603bf34`

The Player GameObject has a Rigidbody and a `PlayerController`. WASD/arrow input is normalized for smooth movement, and Inspector-exposed arena limits clamp the player to the camera play area.

### Task 2 — Physics, Collisions, and Triggers
Commit: `603bf34`

The player pushes the rigidbody Physics Block. The gold Trigger Zone has **Is Trigger** enabled and prints a Console message when the player enters it.

### Task 3 — Prefabs and Spawning
Commit: `0f7817b`

The scene builder saves `CollectibleCoin.prefab` under `Assets/Prefabs`. The spawner creates a coin at a random arena position every two seconds; touching one destroys it and increases the HUD score.

## Recording checklist

Use Unity Recorder or the built-in screen recorder after opening the project. For each 30-second capture, show the Unity editor hierarchy and Inspector briefly, enter Play mode, then demonstrate the relevant behaviour:

1. Stage 1 Tasks 1–3: generated scene hierarchy, transforms, and Play mode.
2. Stage 1 Task 4: Console showing the changing counter.
3. Stage 1 Task 5: Moving Cube.
4. Stage 1 Task 6: spinning sphere and Space colour change.
5. Stage 1 Task 7: all mini-scene objects and background.
6. Stage 2 Task 1: player movement and boundary clamp.
7. Stage 2 Task 2: push block and enter trigger while Console is open.
8. Stage 2 Task 3: spawned coins and pickup counter.
