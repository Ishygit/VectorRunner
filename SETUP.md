# Vector Runner - Setup Guide

## Unity Project Setup

### Prerequisites
- Unity 2021.3 LTS or later
- TextMeshPro package (included in Unity)

### Initial Setup Steps

1. **Create Unity Project**
   - Open Unity Hub
   - Create new 2D project
   - Name it "VECTOR_RUNNER"
   - Import this project structure

2. **Import TextMeshPro** (if not already imported)
   - Window > TextMeshPro > Import TMP Essential Resources

3. **Create Game Config**
   - Right-click in Project window: Create > Vector Runner > Game Config
   - Configure parameters as needed
   - Save as `Assets/Data/GameConfig.asset`

4. **Setup Scene**
   - Create new scene: `Assets/Scenes/GameScene.unity`
   - Add a GameObject with `PlayerController` component
   - Tag the player GameObject as "Player"
   - Add a `CircleCollider2D` and `Rigidbody2D` to the player
   - Assign the GameConfig ScriptableObject to the PlayerController

5. **Create Environment Objects**
   - **Goal**: Add GameObject with `Goal` component and `CircleCollider2D` (set as Trigger)
   - **GravityZone**: Add GameObject with `GravityZone` component and `CircleCollider2D` (set as Trigger)
   - **MagneticSurface**: Add GameObject with `MagneticSurface` component and `CircleCollider2D` (set as Trigger)
   - **MomentumMultiplier**: Add GameObject with `MomentumMultiplier` component and `BoxCollider2D`
   - **Portal**: Add two GameObjects with `Portal` component, link them via Inspector

6. **Setup Camera**
   - Main Camera should follow player (or use Cinemachine for smooth following)

7. **Setup UI**
   - Create Canvas
   - Add `PhysicsInfoUI` component to a GameObject in the Canvas
   - Create TextMeshPro text objects for velocity, momentum, and gravity display

### Testing

1. **Run Unit Tests**
   - Window > General > Test Runner
   - Select EditMode tab
   - Run All

2. **Play Mode Testing**
   - Press Play
   - Test controls:
     - Spacebar: Apply impulse
     - R: Reverse gravity

## Architecture Overview

### Core Systems
- **EventBus**: Central event system (Observer pattern)
- **StateMachine**: Hierarchical state management
- **MomentumCalculator**: Physics calculations

### Player System
- **PlayerModel**: Data container (MVC Model)
- **PlayerController**: Behavior coordinator (MVC Controller)
- **PlayerView**: Visual representation (MVC View)
- **Player States**: Grounded, Airborne, Dead, GoalReached

### Environment Systems
- **GravityZone**: Local gravity fields
- **MagneticSurface**: Charge-based attraction/repulsion
- **MomentumMultiplier**: Velocity scaling surfaces
- **Portal**: Momentum-conserving teleportation
- **Goal**: Win condition trigger

### Visual Systems
- **ForceVisualizer**: Vector visualization
- **GravityZoneVisualizer**: Gravity field visualization
- **PhysicsInfoUI**: System state display

## Performance Optimization

1. **Physics Settings**
   - Set Fixed Timestep to 0.02 (50 FPS)
   - Enable Physics Interpolation in GameConfig

2. **Build Settings**
   - Target WebGL platform
   - Set Quality Settings for 90+ FPS
   - Enable IL2CPP for better performance

3. **Profiling**
   - Use Unity Profiler to monitor:
     - GC allocations (should be zero during gameplay)
     - Physics update time
     - Rendering performance

## Next Steps (Post-MVP)

1. **Art Pipeline**
   - Replace geometric primitives with custom sprites
   - Create particle systems for momentum trails
   - Design custom shaders for force visualization

2. **Sound Design**
   - Add audio for impulse events
   - Gravity reversal sound effects
   - Portal teleportation audio

3. **Level Design**
   - Create puzzle levels utilizing all systems
   - Design tutorial levels
   - Implement level progression

