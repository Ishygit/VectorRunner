using UnityEngine;

/// <summary>
/// Collection of game event types for type-safe event communication.
/// 
/// WHY: Events use Unity Vector2 for View layer compatibility (rendering, UI).
/// Core logic uses Vector2D, but events bridge to Unity types for View consumption.
/// This keeps events practical while maintaining engine-agnostic core logic.
/// </summary>
namespace GameEvents
{
    /// <summary>
    /// Event raised when player applies an impulse force (momentum conservation system).
    /// </summary>
    public struct PlayerImpulseEvent : IGameEvent
    {
        public Vector2 Direction;
        public float Force;
        public Vector2 Position;
    }

    /// <summary>
    /// Event raised when gravity is reversed globally (gravity manipulation system).
    /// </summary>
    public struct GravityReversedEvent : IGameEvent
    {
        public Vector2 NewGravity;
    }

    /// <summary>
    /// Event raised when player reaches the goal.
    /// </summary>
    public struct GoalReachedEvent : IGameEvent
    {
        public Vector2 Position;
    }

    /// <summary>
    /// Event raised when player dies.
    /// </summary>
    public struct PlayerDeathEvent : IGameEvent
    {
        public Vector2 DeathPosition;
        public Vector2 LastVelocity;
    }

    /// <summary>
    /// Event raised when player enters a gravity zone (gravity manipulation system).
    /// </summary>
    public struct EnterGravityZoneEvent : IGameEvent
    {
        public Vector2 GravityDirection;
        public float GravityStrength;
    }

    /// <summary>
    /// Event raised when player exits a gravity zone.
    /// </summary>
    public struct ExitGravityZoneEvent : IGameEvent { }
}

