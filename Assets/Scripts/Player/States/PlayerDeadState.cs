using GameEvents;

/// <summary>
/// Player state when dead. Resets position while maintaining velocity history.
/// 
/// WHY: Separates death/respawn logic from active gameplay states.
/// Maintains velocity history for debugging and visualization even after death.
/// </summary>
public class PlayerDeadState : IState
{
    private readonly PlayerModel _model;
    private readonly IPhysicsService _physics;
    private Vector2D _respawnPosition = Vector2D.Zero;

    public PlayerDeadState(PlayerModel model, IPhysicsService physics)
    {
        _model = model;
        _physics = physics;
    }

    public void Enter()
    {
        // Store last velocity for history before resetting
        Vector2D lastVelocity = _model.Velocity;

        // Reset position and velocity
        _physics.SetPosition(_respawnPosition);
        _physics.SetVelocity(Vector2D.Zero);
        _model.Velocity = Vector2D.Zero;
        _model.Position = _respawnPosition;

        // Raise death event for View layer to respond (particles, sound, etc.)
        EventBus.Raise(new PlayerDeathEvent
        {
            DeathPosition = _model.Position.ToUnityVector2(),
            LastVelocity = lastVelocity.ToUnityVector2()
        });
    }

    public void Update()
    {
        // Dead state: wait for respawn input
        // Respawn transition handled by Controller, not state itself
    }

    public void Exit()
    {
        // Cleanup if needed when leaving dead state
    }

    public void SetRespawnPosition(Vector2D position)
    {
        _respawnPosition = position;
    }
}
