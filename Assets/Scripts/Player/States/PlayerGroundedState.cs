/// <summary>
/// Player state when grounded. Applies friction to horizontal movement.
/// 
/// WHY: Separates grounded behavior from airborne behavior, making state transitions explicit.
/// Grounded state reduces horizontal velocity (friction) while preserving vertical component.
/// </summary>
public class PlayerGroundedState : IState
{
    private readonly PlayerModel _model;
    private readonly IPhysicsService _physics;
    private readonly GameConfig _config;

    public PlayerGroundedState(PlayerModel model, IPhysicsService physics, GameConfig config)
    {
        _model = model;
        _physics = physics;
        _config = config;
    }

    public void Enter()
    {
        // Apply friction when landing to simulate ground contact
        if (_config != null)
        {
            _physics.ApplyFriction(_config.GroundFriction, _config.MinVelocityThreshold);
        }
    }

    public void Update()
    {
        // Grounded state: friction is applied in Enter() and maintained by physics system
        // No per-frame logic needed - state exists to enable/disable grounded behaviors
    }

    public void Exit()
    {
        // Cleanup if needed when leaving grounded state
    }
}
