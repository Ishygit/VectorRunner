/// <summary>
/// Player state when goal is reached. Freezes physics and plays win sequence.
/// 
/// WHY: Separates win condition handling from active gameplay.
/// Freezing physics ensures deterministic win state while View handles celebration visuals.
/// </summary>
public class PlayerGoalReachedState : IState
{
    private readonly PlayerModel _model;
    private readonly IPhysicsService _physics;

    public PlayerGoalReachedState(PlayerModel model, IPhysicsService physics)
    {
        _model = model;
        _physics = physics;
    }

    public void Enter()
    {
        // Freeze physics to lock player in place at goal
        // This ensures deterministic win state
        _physics.Freeze();
    }

    public void Update()
    {
        // Goal reached sequence handled by View layer (particles, UI, etc.)
        // State exists to maintain frozen physics state
    }

    public void Exit()
    {
        // Unfreeze physics if needed (e.g., for level restart)
        _physics.Unfreeze();
    }
}
