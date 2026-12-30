# orbital-simulator

An interactive Unity orbital mechanics simulator for experimenting with celestial body trajectories across large spatial scales. (Built for 16:9 aspect ratio)

## Play
- **Executable:** Download the packaged build from the [Releases](https://github.com/adv2709/orbital-simulator/releases) page.

## Overview
Add celestial bodies with custom starting parameters, zoom out across large distances—often hundreds of thousands of meters—to observe full orbital paths, and watch the simulation run in real time.

## Features & Controls
- **Custom Celestial Bodies:** Configure each body's **location**, **initial angle (North = 90 degrees)**, **initial speed**, and **mass**.
- **Adjustable Viewport Scale:** Scale the camera/view smoothly so large orbits spanning hundreds of thousands of meters remain visible. (simply input scale and multiplier in the settings at the top right)
- **Live Simulation:** Once bodies are added, the simulation runs continuously so you can observe how initial conditions shape orbits.
- **Accurate Orbital Paths:** The program utilizes the Runge-Kutta method (RK4) as opposed to Euler integration to diminish drift over longer orbital periods.

## Example Orbit
If you aren't sure where to start with testing, here are 2 example celestial bodies you can add and watch orbit:
- **Body 1 (Central Star)**
  - X = 0 m
  - Y = 0 m
  - Initial Speed = 0 m/s
  - Initial Angle = 0 degrees
  - Mass = 1.989e30 kg
- **Body 2 (Orbiting Planet)**
  - X = 10; multiplier 1,000,000 m (or 10,000,000 m)
  - Y = 0 m
  - Initial Speed = 3,644,000 m/s
  - Initial Angle = 90 degrees (directly north)
  - Mass = 1.0e20 kg

Ensure your viewport scale fits the orbit: 50; multiplier 1,000,000 m (or 50,000,000 m)

## How to Run from Source
1. Clone this repository:
   ```bash
   git clone https://github.com/adv2709/orbital-simulator.git
   ```
2. Open the folder in Unity Hub using Unity 6 or newer
3. Load the main scene in `Assets/Scenes/` and press Play
