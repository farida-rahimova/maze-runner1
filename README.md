# 2024ws-maze-runner
Maze Runner is an immersive game combining Unity, Leap Motion, Pure Data, and a Sound Dome. The project creates a dynamic maze environment where players navigate using Leap Motion hand gestures, interact with game elements, and experience spatial audio using OSC messages and ADM (Audio Definition Model) for sound positioning.

[You can find all the scripts here](./Assets/Scripts)

<div style="display: flex; justify-content: center; gap: 10px;">
  <img src="./photo assets/architecture.png" alt="Architecture" />
  
</div>

---

## Table of Contents
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Usage](#usage)
- [Details](#details)
  - [Player Control](#player-control)
  - [Sound Management](#sound-management)
  - [Game Environment](#game-environment)
- [Contributors](#contributors)
- [Future Enhancements](#future-enhancements)
- [Gameplay Video](#Gameplay-Video)

---

## Features

1. **Player Control**: Navigate the maze using Leap Motion hand gestures, allowing forward, backward, and rotational movements and grabbing.
2. **Sound Dome Integration**: Experience directional audio for environmental sounds, footsteps, and background music.
3. **OSC Communication**: Unity communicates with Pure Data and the Sound Dome via OSC messages, enabling dynamic sound placement.
4. **Interactive Game Environment**:
   - Procedurally generated maze.
   - Collectible crystal to unlock the portal.
5. **Sound Effects**:
   - Background Music: Plays globally throughout the maze.
   - Steps Sound: Plays based on the player's movement.
   - Wall Hit Sound: Spatially positioned based on collision angle.
   - Crystal Grab Sound: Plays upon grabbing the crystal.

---

## Prerequisites

To run the Maze Runner project, ensure you have the following:

- **Unity** (Unity 2022.3.52f1)
- **extOSC** Unity package for OSC managment (https://github.com/Iam1337/extOSC?tab=readme-ov-file)
- **Ultraleap Gemini Driver** for Leap Motion (https://leap2.ultraleap.com/downloads/leap-motion-controller/)
- **Pure Data** (for sound processing)
- **Sound Dome** setup for spatial audio

<div>
  <img src="./photo assets/leap.webp" alt="leap motion" width="200"  />
  <img src="./photo assets/puredata.png" alt="puredata" width="200"  />
</div>
<div>
  <img src="./photo assets/ultraleap.png" alt="Ultraleap" width="200"  />
  <img src="./photo assets/unity.png" alt="unity" width="200"  />
</div>

---

## Installation

1. Clone this repository to your local machine.
2. Install all required software and drivers:
   - Unity LTS
   - ExtOSC Unity package
   - Ultraleap Gemini Driver
   - Pure Data
3. Open the project in Unity.
4. Set up your hardware (Leap Motion and Sound Dome).
5. Run the game in Unity Play Mode.

we added the full screen mode to the game so you can use the play mode in full screen by pressing F12 on the keyboard.

---

## Usage

- **Navigating the Maze**:
  - Use hand gestures via Leap Motion to move forward, backward, and rotate.
  - Collect the crystal to unlock the portal.
- **Audio Experience**:
  - Directional sounds will respond to game events (e.g., wall hits, footsteps, and crystal collection).

---

## Details

### Player Control

- Leap Motion tracks hand gestures to navigate the maze dynamically.
- Movements include:
  - Forward/backward based on Z-axis hand position.
  - Rotation based on X-axis hand movement.
  - Grab gesture (e.g., grabbing a crystal).

  <div style="display: flex; justify-content: center gap: 10px;">
  <img src="./photo assets/hand tracking plain.jpg" alt="hand tracking" />
  </div>

  - Parameters here worked best with the controller:
  <div style="display: flex; justify-content: center gap: 10px;">
  <img src="./photo assets/control parameters.png" alt="parameters" />
  </div>


### Sound Management

- **OSC Messages**: Unity communicates sound event data to Pure Data using ExtOSC. The OSCManager in unity has to be set to send messages to the IP (149.222.206.227) and receiving port (9000) of the OSC broadcaster.
- **Directional Sound**:
  - Pure Data handles playback of sounds.
  - ADM messages are used for sound possition.
  - Sounds are placed in the environment corresponding to player actions.
- **Sound Types**:
  - Background music: Distance set to 0.
  - Footsteps: Elevation set to 0 degrees.
  - Wall hit: Directional based on collision angle.
  - Crystal grab: Triggered on item collection and distance is set to 0.

### Game Environment

- **Maze**: Procedurally generated with dynamic placement of walls, torches, and collectibles.
- **Crystal**: Unlocks the portal and ends the game.
- **Portal**: Final goal of the game.

<div>
  <img src="./photo assets/crystal.png" alt="crystal" width="200"  />
  <img src="./photo assets/environment.png" alt="environment" width="200"  />
  <img src="./photo assets/portal.png" alt="portal" width="200"  />
</div>

---

## Contributors

- **[Navid Amri Rekabi: navid.amrirekabi@student.fh-kiel.de]**
- **[Farida Rahimova: farida.rahimova@student.fh-kiel.de]**

---

## Future Enhancements

- Add more interactive elements (e.g., enemies, traps).
- Include additional gestures for advanced controls.
- Optimize performance for larger maze sizes.

---
## Gameplay Video

[Click here to watch the gameplay video](./photo assets/video.mp4)