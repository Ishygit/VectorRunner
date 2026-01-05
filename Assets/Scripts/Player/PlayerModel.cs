using System.Collections.Generic;

/// <summary>
/// Pure data model for player state - engine-agnostic core logic.
/// 
/// WHY: Separates game rules from Unity dependencies, enabling:
/// - Unit testing without Unity runtime
/// - Clear data ownership (Model owns state, Controller coordinates, View displays)
/// - Mathematical clarity (velocity history tracking for debugging)
/// 
/// This class contains NO Unity types, making it portable and testable.
/// </summary>
public class PlayerModel
{
    // Core physics state
    public Vector2D Position { get; set; }
    public Vector2D Velocity { get; set; }
    public Vector2D FacingDirection { get; set; }
    public float Mass { get; private set; }

    // Game state
    public bool IsGrounded { get; set; }
    
    // Timing state (for cooldowns)
    public float LastImpulseTime { get; set; }
    public float LastGravityFlipTime { get; set; }

    // Velocity history for debugging and visualization
    // Tracks recent velocity values to visualize momentum changes
    private readonly Queue<Vector2D> _velocityHistory;
    private const int MAX_HISTORY = 10;

    public PlayerModel(float mass)
    {
        Mass = mass;
        FacingDirection = Vector2D.Right;
        Velocity = Vector2D.Zero;
        Position = Vector2D.Zero;
        IsGrounded = false;
        LastImpulseTime = float.NegativeInfinity;
        LastGravityFlipTime = float.NegativeInfinity;
        _velocityHistory = new Queue<Vector2D>();
    }

    /// <summary>
    /// Update facing direction based on velocity.
    /// Player faces the direction of movement for intuitive impulse application.
    /// </summary>
    public void UpdateFacingDirection()
    {
        if (Velocity.Magnitude > 0.1f)
        {
            FacingDirection = Velocity.Normalized;
        }
    }

    /// <summary>
    /// Record velocity in history for visualization and debugging.
    /// This allows the View to display momentum trails and velocity changes.
    /// </summary>
    public void RecordVelocity()
    {
        _velocityHistory.Enqueue(Velocity);
        if (_velocityHistory.Count > MAX_HISTORY)
        {
            _velocityHistory.Dequeue();
        }
    }

    /// <summary>
    /// Get velocity history for visualization.
    /// </summary>
    public IReadOnlyCollection<Vector2D> GetVelocityHistory() => _velocityHistory;
}
