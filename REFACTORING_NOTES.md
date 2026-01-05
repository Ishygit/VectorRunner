# Refactoring Notes - Vector Runner

## Architecture Refactoring Summary

This document explains the architectural decisions made during refactoring to align with strict portfolio requirements.

## Removed Systems

### Out-of-Scope Systems Removed
- **MagneticSurface.cs**: Removed - not part of the 3 core systems
- **Portal.cs**: Removed - not part of the 3 core systems
- **PortalEnteredEvent**: Removed from GameEvents

**Rationale**: Project scope is limited to 3 systems: Momentum Conservation, Gravity Manipulation, Momentum Multipliers. All other systems were removed to maintain focus.

## Engine-Agnostic Core

### Vector2D Implementation
**File**: `Assets/Scripts/Core/Math/Vector2D.cs`

**WHY**: Core game logic (Model, Physics calculations) must be independent of Unity to enable:
- Unit testing without Unity runtime
- Mathematical clarity (no engine-specific quirks)
- Potential portability

**Design**: Custom struct with same operations as Unity Vector2, but no Unity dependencies. Extension methods provide conversion to/from Unity Vector2 at the View/Controller boundary.

### MomentumCalculator Refactoring
**File**: `Assets/Scripts/Core/Physics/MomentumCalculator.cs`

**Changes**:
- Now uses `Vector2D` instead of `UnityEngine.Vector2`
- All physics calculations are engine-agnostic
- Mathematical operations clearly documented

**WHY**: Physics calculations are pure math - they shouldn't depend on Unity. This enables testing and mathematical verification.

### PlayerModel Refactoring
**File**: `Assets/Scripts/Player/PlayerModel.cs`

**Changes**:
- Removed all `UnityEngine` references
- Uses `Vector2D` for all vector data
- Added velocity history tracking for debugging/visualization
- Pure data class with no Unity dependencies

**WHY**: Model represents game state, not Unity state. Separating these concerns enables:
- Testing model logic without Unity
- Clear data ownership (Model owns state, not Unity components)
- Mathematical clarity

## Service Layer Pattern

### IPhysicsService Interface
**File**: `Assets/Scripts/Core/Physics/IPhysicsService.cs`

**WHY**: Abstracts Unity Rigidbody2D operations. States and core logic work with engine-agnostic `Vector2D` via service interface, while `UnityPhysicsService` handles Unity conversion.

**Benefits**:
- States don't depend on Unity
- Can swap physics implementations
- Testable (mock physics service)

### IInputService Interface
**File**: `Assets/Scripts/Core/Input/IInputService.cs`

**WHY**: Abstracts Unity Input system. States can read input without Unity dependencies.

**Benefits**:
- Testable states (mock input)
- Can swap input systems
- Clear input boundaries

## State Machine Refactoring

### All States Now Use Services
**Files**: `PlayerGroundedState.cs`, `PlayerAirborneState.cs`, `PlayerDeadState.cs`, `PlayerGoalReachedState.cs`

**Changes**:
- States receive `IPhysicsService` instead of `Rigidbody2D
- States receive `IInputService` instead of direct Input calls
- States work with `PlayerModel` (engine-agnostic)
- No Unity dependencies in state logic

**WHY**: States represent game rules, not Unity operations. This separation enables:
- Testing states without Unity runtime
- Clear state responsibilities
- Engine-agnostic game logic

## Controller Refactoring

### PlayerController Responsibilities
**File**: `Assets/Scripts/Player/PlayerController.cs`

**Changes**:
- Creates and manages service instances (`UnityPhysicsService`, `UnityInputService`)
- Coordinates between Model, View, and services
- Handles Unity-specific operations (collision detection, component setup)
- Uses engine-agnostic types in core logic, converts to Unity types only for events/Unity operations

**WHY**: Controller is the ONLY MonoBehaviour that directly manipulates Unity components. This centralizes Unity dependencies and makes the boundary clear.

**Responsibilities**:
- Input handling (delegates to IInputService)
- State machine coordination
- Gravity system management (one of 3 core systems)
- Model synchronization with physics
- Event subscription/raising

## View Refactoring

### PlayerView Responsibilities
**File**: `Assets/Scripts/Player/PlayerView.cs`

**Changes**:
- Receives engine-agnostic `PlayerModel`
- Converts `Vector2D` to Unity `Vector2` for rendering
- Only handles visual representation

**WHY**: View is the rendering layer - it should convert engine-agnostic data to Unity rendering types. This keeps View as the only layer needing Unity rendering APIs.

## Environment Systems

### GravityZone
**File**: `Assets/Scripts/Environment/GravityZone.cs`

**Status**: Kept - part of Gravity Manipulation system (one of 3 core systems)

**Notes**: Uses Unity collision detection (necessary for trigger zones) but applies simple physics forces. The gravity calculation is simple enough that extracting to a service would add unnecessary complexity.

### MomentumMultiplier
**File**: `Assets/Scripts/Environment/MomentumMultiplier.cs`

**Status**: Kept - one of 3 core systems

**Changes**: Now uses `MomentumCalculator.ScaleVelocity()` with engine-agnostic `Vector2D`, converting to Unity types only for Rigidbody2D assignment.

## Testing Updates

### MomentumCalculatorTests
**File**: `Assets/Tests/EditMode/MomentumCalculatorTests.cs`

**Changes**: Updated to use `Vector2D` instead of Unity `Vector2`

**WHY**: Tests should verify core logic without Unity runtime. Using engine-agnostic types enables this.

## Key Architectural Principles Applied

1. **Engine-Agnostic Core**: Model, Physics, States use no Unity types
2. **Service Layer**: Interfaces bridge engine-agnostic core to Unity
3. **MVC Separation**: Model (data), View (rendering), Controller (coordination)
4. **Dependency Injection**: Services injected via constructors/interfaces
5. **Single Responsibility**: Each class has one clear job
6. **Event-Driven**: Systems communicate via events, not direct calls

## Boundary Layers

1. **Core Layer** (Engine-Agnostic):
   - `Vector2D`, `MomentumCalculator`, `PlayerModel`, `IState`, `StateMachine`

2. **Service Layer** (Interface + Unity Implementation):
   - `IPhysicsService` / `UnityPhysicsService`
   - `IInputService` / `UnityInputService`

3. **Controller Layer** (Unity-Dependent):
   - `PlayerController` - coordinates systems, manages Unity components

4. **View Layer** (Unity-Dependent):
   - `PlayerView` - rendering, visual effects

5. **Environment Layer** (Unity-Dependent):
   - `GravityZone`, `MomentumMultiplier`, `Goal` - Unity collision/rendering

## Result

The codebase now demonstrates:
- Clear separation of concerns
- Engine-agnostic core logic
- Testable systems
- Mathematical clarity
- Focus on 3 core systems only
- Professional architecture suitable for graduate program portfolio

