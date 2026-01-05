# Vector Runner - Architecture Documentation

## Design Principles

### 1. Event-Driven Architecture
The game uses an Observer pattern through the `EventBus` system. This ensures:
- **Loose Coupling**: Systems don't directly reference each other
- **Zero Allocation**: Event system designed to avoid GC spikes
- **Type Safety**: Generic events prevent runtime errors

**Key Components:**
- `EventBus`: Central event dispatcher
- `IEventListener<T>`: Interface for event subscribers
- `GameEvents`: Namespace containing all event types

### 2. Model-View-Controller (MVC)
Clear separation of concerns:

**Model (`PlayerModel`):**
- Contains data only (position, velocity, state)
- No Unity dependencies
- Pure C# class

**View (`PlayerView`):**
- Handles all visual representation
- Particle systems, line renderers, sprites
- Updates based on model state

**Controller (`PlayerController`):**
- Coordinates between Model and View
- Handles input
- Manages state transitions

### 3. State Machine Pattern
Hierarchical state management for player behaviors:

**States:**
- `PlayerGroundedState`: Friction, jumping
- `PlayerAirborneState`: Air control, momentum
- `PlayerDeadState`: Respawn logic
- `PlayerGoalReachedState`: Win sequence

**Benefits:**
- Clear state transitions
- Easy to add new behaviors
- Prevents invalid state combinations

### 4. Data-Driven Configuration
All tunable parameters via `ScriptableObject`:

**GameConfig:**
- Player physics parameters
- Gravity settings
- Performance options
- No code changes needed for balancing

### 5. Modular Design
Each system has maximum 3 dependencies:

**Example - PlayerController:**
1. `PlayerModel` (data)
2. `PlayerView` (visuals)
3. `StateMachine` (behavior)

**Example - GravityZone:**
1. `EventBus` (communication)
2. `Rigidbody2D` (physics)
3. `Collider2D` (detection)

## System Dependencies

```
EventBus (Core)
    ├── PlayerController
    ├── GravityZone
    ├── Portal
    └── PhysicsInfoUI

StateMachine (Core)
    └── PlayerController

MomentumCalculator (Core)
    ├── PlayerController
    ├── MomentumMultiplier
    └── Portal

GameConfig (Data)
    └── PlayerController
```

## Performance Considerations

### 1. Zero GC Allocation
- Event system uses object pooling concepts
- No string allocations in hot paths
- Struct-based events where possible

### 2. Physics Optimization
- Manual gravity application (no Unity gravity)
- Velocity clamping to prevent extreme values
- Interpolation for smooth movement

### 3. Update Strategy
- `Update()`: Input handling, state logic
- `FixedUpdate()`: Physics application
- `LateUpdate()`: Camera following

## Extension Points

### Adding New Physics Systems
1. Create new class inheriting from `MonoBehaviour`
2. Use `EventBus` for communication
3. Reference `MomentumCalculator` for physics
4. Add to environment folder

### Adding New Player States
1. Implement `IState` interface
2. Register in `PlayerController.InitializeStateMachine()`
3. Add transition logic in controller

### Adding New Events
1. Create struct in `GameEvents` namespace
2. Implement `IGameEvent`
3. Raise via `EventBus.Raise<T>()`
4. Subscribe with `IEventListener<T>`

## Testing Strategy

### Unit Tests
- **MomentumCalculatorTests**: Physics calculations
- **EventBusTests**: Event system functionality
- **StateMachineTests**: State transitions

### Integration Tests (Future)
- Player state transitions
- Physics system interactions
- Event propagation

## Code Quality Standards

### Naming Conventions
- **Classes**: PascalCase (`PlayerController`)
- **Methods**: PascalCase (`UpdateModel()`)
- **Fields**: camelCase with underscore prefix (`_model`)
- **Properties**: PascalCase (`Position`)

### Documentation
- XML comments on all public APIs
- Inline comments for complex logic
- Architecture decisions documented

### Dependencies
- Maximum 3 dependencies per class
- No circular dependencies
- Clear dependency hierarchy

