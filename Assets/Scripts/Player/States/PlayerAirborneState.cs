/// <summary>
/// Player state when airborne. Applies limited air control for player agency.
/// 
/// WHY: Separates airborne behavior from grounded behavior. Air control provides
/// player agency while maintaining momentum conservation as the primary movement system.
/// </summary>
public class PlayerAirborneState : IState
{
    private readonly PlayerModel _model;
    private readonly IPhysicsService _physics;
    private readonly GameConfig _config;
    private readonly IInputService _input;

    public PlayerAirborneState(PlayerModel model, IPhysicsService physics, GameConfig config, IInputService input)
    {
        _model = model;
        _physics = physics;
        _config = config;
        _input = input;
    }

    public void Enter()
    {
        // Airborne state entered - momentum conservation is primary movement
    }

    public void Update()
    {
        // Apply limited air control if configured
        // This provides player agency while maintaining momentum as the core system
        if (_config != null && _config.AirControl > 0f && _input != null)
        {
            float horizontalInput = _input.GetHorizontalAxis();
            if (System.Math.Abs(horizontalInput) > 0.1f)
            {
                Vector2D airControlForce = new Vector2D(horizontalInput * _config.AirControl * 5f, 0f);
                _physics.AddForce(airControlForce);
            }
        }
    }

    public void Exit()
    {
        // Cleanup if needed when leaving airborne state
    }
}
