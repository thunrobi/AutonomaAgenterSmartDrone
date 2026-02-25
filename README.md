# Autonomous Drone Landing – Unity ML-Agents

A Unity simulation where an autonomous drone agent is trained using reinforcement learning (ML-Agents) to navigate past an obstacle and land on a platform.

## What Was Achieved

Levels 1–5 were completed successfully. Level 6 was not implemented due to time constraints.

### Level 1
The drone learns to take off from ground level and reach a landing platform placed directly above its starting position.

### Level 2
The drone learns to fly to a platform placed at a fixed position that is offset both horizontally and vertically — it can no longer just rise straight up but must maneuver through the environment.

### Level 3
Same as Level 2, but the platform is placed at a random position at the start of each episode, forcing the drone to generalize rather than memorize a fixed target.

### Level 4
A wall/obstacle is introduced between the drone and the platform. The drone must learn to navigate around it since there is no longer a clear path to the target.

### Level 5
Builds on Level 4. The drone must now approach the platform specifically from above — touching it from the side or below does not count as a successful landing.

### Level 6 (not implemented)
The drone would need to land on the platform and remain still for at least 5 seconds for the episode to count as complete.

## Reward System

| Event | Reward |
|---|---|
| Pass the obstacle (cube) | +1.0 |
| Move closer to platform | +distance change × 0.1 |
| Very close to platform | +0.05 |
| Land on platform | +4.0 (episode ends) |
| Flying away from platform | –0.0005 per step |
| Collide with obstacle | –1.0 |
| Fall below ground level | –1.0 (episode ends) |
| Fly too far or too high | –0.5 |

## Observations

The agent receives 11 observations per step:

- Relative position to platform (x, y, z)
- Relative position to obstacle/cube (x, y, z)
- Vertical difference to cube (y)
- Drone velocity (x, y, z)
- Has passed the cube (binary: 0 or 1)

## Manual Controls

The drone can also be controlled manually:

- `W` / `S` – ascend / descend
- `↑` / `↓` – fly forward / backward
- `←` / `→` – fly left / right

## Challenges

- Observation size mismatches (`More observations made than vector observation size`) required adjustments to both code and Behavior Parameters settings.
- The drone occasionally behaved differently during inference vs. training, resolved by ensuring the model file and settings matched exactly.
- A soft/controlled landing was planned but cut due to time constraints.

## Work Distribution

All work was done together during scheduled coding sessions and independently outside of class.
