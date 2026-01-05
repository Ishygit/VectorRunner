# VECTOR_RUNNER

A minimalist physics-based puzzle platformer demonstrating systems thinking, technical architecture, and visual design sensibility.

## Architecture

### Core Systems
- **Event-Driven Core**: Observer pattern with type-safe events
- **Modular Design**: Maximum 3 dependencies per class
- **Data-Driven Configuration**: All parameters via ScriptableObjects
- **State Management**: Hierarchical state machines for behaviors
- **MVC Separation**: Clear Model-View-Controller architecture

### Performance Targets
- 90+ FPS on WebGL build
- Sub-100ms scene transitions
- Zero garbage collection spikes during gameplay
- Physics interpolation for smooth movement

## Controls

- **Spacebar**: Apply force in facing direction (Impulse, cooldown: 0.2s)
- **R Key**: Reverse gravity (Global flip, cooldown: 0.5s)

## Physics Systems

1. **Momentum Conservation**: v = (m1v1 + m2v2)/(m1+m2)
2. **Gravity Zones**: Local gravity fields (spherical, directional)
3. **Magnetic Surfaces**: Attract/repel based on charge
4. **Momentum Multipliers**: Surfaces that scale velocity vector
5. **Portals**: Conserve momentum across teleportation

## Project Structure

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── Events/
│   │   ├── State/
│   │   └── Physics/
│   ├── Player/
│   ├── Environment/
│   ├── Visual/
│   └── Data/
├── Data/
│   └── ScriptableObjects/
├── Tests/
│   └── EditMode/
└── Scenes/
```

## Quick Start

1. Open project in Unity 2021.3 LTS or later
2. Create a GameConfig ScriptableObject (Create > Vector Runner > Game Config)
3. Setup scene following instructions in `SETUP.md`
4. Press Play and test controls

See `SETUP.md` for detailed setup instructions.

## Documentation

- **[SETUP.md](SETUP.md)**: Detailed setup and configuration guide
- **[ARCHITECTURE.md](ARCHITECTURE.md)**: System architecture and design decisions

## Code Quality

- ✅ Event-driven architecture with Observer pattern
- ✅ MVC separation (Model, View, Controller)
- ✅ Hierarchical state machines
- ✅ Data-driven configuration (ScriptableObjects)
- ✅ Comprehensive unit tests
- ✅ XML documentation on all public APIs
- ✅ Zero GC allocation in hot paths
- ✅ Performance-optimized physics

## Development Status

✅ **Core Systems Complete**
- Event system (EventBus)
- State machine
- Physics calculations
- Player controller with states
- Environment systems (Gravity, Magnetic, Portal, etc.)
- Visual systems
- Unit tests

🚧 **Next Steps**
- Scene setup and level design
- Art pipeline integration
- Sound design
- Performance profiling and optimization

