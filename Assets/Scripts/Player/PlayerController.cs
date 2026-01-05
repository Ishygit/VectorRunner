using UnityEngine;
using GameEvents;

/// <summary>
/// Controller coordinates between Model (data), View (visuals), and core systems (physics, gravity).
/// 
/// WHY MVC: Separates concerns - Model holds state, Controller coordinates behavior, View displays.
/// Controller is the ONLY MonoBehaviour that directly manipulates Unity components (Rigidbody2D).
/// All core logic uses engine-agnostic types (Vector2D) via service interfaces.
/// 
/// Responsibilities:
/// - Input handling (delegates to IInputService)
/// - State machine coordination
/// - Gravity system management (one of the 3 core systems)
/// - Model synchronization with physics
/// - Event subscription/raising
/// </summary>
public class PlayerController : MonoBehaviour, IEventListener<GravityReversedEvent>, IEventListener<GoalReachedEvent>
{
    [SerializeField] private GameConfig _config;
    [SerializeField] private float _mass = 1.0f;
    
    // MVC Components
    private PlayerModel _model;
    private PlayerView _view;
    private StateMachine _stateMachine;
    
    // Services (bridge between engine-agnostic core and Unity)
    private IPhysicsService _physics;
    private IInputService _input;
    
    // Unity-specific (only for initialization and Unity-specific operations)
    private Rigidbody2D _rigidbody;
    
    // Gravity system state (one of the 3 core systems)
    private float _currentGravity = -9.81f;

    private void Awake()
    {
        // Initialize Unity components
        _rigidbody = GetComponent<Rigidbody2D>();
        if (_rigidbody == null)
        {
            _rigidbody = gameObject.AddComponent<Rigidbody2D>();
        }

        // Initialize Model (engine-agnostic)
        _model = new PlayerModel(_mass);
        
        // Initialize View (Unity-dependent)
        _view = GetComponent<PlayerView>();
        if (_view == null)
        {
            _view = gameObject.AddComponent<PlayerView>();
        }

        // Initialize services (bridge layer)
        _physics = new UnityPhysicsService(_rigidbody);
        _input = new UnityInputService();

        // Initialize state machine
        _stateMachine = new StateMachine();
        InitializeStateMachine();

        // Subscribe to events
        EventBus.Subscribe<GravityReversedEvent>(this);
        EventBus.Subscribe<GoalReachedEvent>(this);
    }

    private void Start()
    {
        if (_config != null)
        {
            _model.Mass = _config.PlayerMass;
            _currentGravity = -_config.BaseGravity;
        }

        // Configure Unity physics
        _rigidbody.gravityScale = 0f; // Manual gravity control (core system)
        _rigidbody.interpolation = _config != null && _config.UseInterpolation 
            ? RigidbodyInterpolation2D.Interpolate 
            : RigidbodyInterpolation2D.None;
    }

    private void InitializeStateMachine()
    {
        // States use engine-agnostic Model and service interfaces
        var groundedState = new PlayerGroundedState(_model, _physics, _config);
        var airborneState = new PlayerAirborneState(_model, _physics, _config, _input);
        var deadState = new PlayerDeadState(_model, _physics);
        var goalReachedState = new PlayerGoalReachedState(_model, _physics);

        _stateMachine.RegisterState(groundedState);
        _stateMachine.RegisterState(airborneState);
        _stateMachine.RegisterState(deadState);
        _stateMachine.RegisterState(goalReachedState);

        // Start in airborne state
        _stateMachine.TransitionTo<PlayerAirborneState>();
    }

    private void Update()
    {
        HandleInput();
        UpdateModel();
        _stateMachine.Update();
        UpdateView();
    }

    private void FixedUpdate()
    {
        ApplyGravity();
        UpdateModelFromPhysics();
    }

    private void HandleInput()
    {
        // Spacebar: Apply impulse (momentum conservation system)
        if (_input.GetKeyDown(KeyCode.Space))
        {
            TryApplyImpulse();
        }

        // R Key: Reverse gravity (gravity manipulation system)
        if (_input.GetKeyDown(KeyCode.R))
        {
            TryReverseGravity();
        }
    }

    private void TryApplyImpulse()
    {
        if (_config == null) return;

        // Check cooldown
        float timeSinceLastImpulse = Time.time - _model.LastImpulseTime;
        if (timeSinceLastImpulse < _config.ImpulseCooldown)
        {
            return;
        }

        // Calculate impulse using engine-agnostic types
        Vector2D impulseDirection = _model.FacingDirection;
        Vector2D impulse = impulseDirection * _config.ImpulseForce;

        // Apply impulse using momentum conservation
        Vector2D currentVelocity = _physics.GetVelocity();
        Vector2D newVelocity = MomentumCalculator.ApplyImpulse(currentVelocity, impulse, _model.Mass);
        _physics.SetVelocity(newVelocity);
        
        _model.LastImpulseTime = Time.time;

        // Raise event (convert to Unity Vector2 for event system)
        EventBus.Raise(new PlayerImpulseEvent
        {
            Direction = impulseDirection.ToUnityVector2(),
            Force = _config.ImpulseForce,
            Position = _model.Position.ToUnityVector2()
        });
    }

    private void TryReverseGravity()
    {
        if (_config == null) return;

        // Check cooldown
        float timeSinceLastFlip = Time.time - _model.LastGravityFlipTime;
        if (timeSinceLastFlip < _config.GravityReversalCooldown)
        {
            return;
        }

        // Reverse global gravity (core system)
        _currentGravity = -_currentGravity;
        _model.LastGravityFlipTime = Time.time;

        // Raise event
        EventBus.Raise(new GravityReversedEvent
        {
            NewGravity = new Vector2(0, _currentGravity)
        });
    }

    private void ApplyGravity()
    {
        // Apply gravity force (core system - gravity manipulation)
        Vector2D gravityForce = new Vector2D(0, _currentGravity) * _model.Mass;
        _physics.AddForce(gravityForce);
    }

    private void UpdateModel()
    {
        // Sync model with physics state
        _model.Position = _physics.GetPosition();
        _model.Velocity = _physics.GetVelocity();
        _model.UpdateFacingDirection();
        _model.RecordVelocity();

        // Check grounded status (Unity-specific collision detection)
        CheckGrounded();

        // Update state based on grounded status
        if (_model.IsGrounded && _stateMachine.IsInState<PlayerAirborneState>())
        {
            _stateMachine.TransitionTo<PlayerGroundedState>();
        }
        else if (!_model.IsGrounded && _stateMachine.IsInState<PlayerGroundedState>())
        {
            _stateMachine.TransitionTo<PlayerAirborneState>();
        }
    }

    private void UpdateModelFromPhysics()
    {
        // Sync model from physics (FixedUpdate)
        _model.Position = _physics.GetPosition();
        Vector2D velocity = _physics.GetVelocity();

        // Clamp velocity to max (safety limit)
        if (_config != null && velocity.Magnitude > _config.MaxVelocity)
        {
            velocity = velocity.Normalized * _config.MaxVelocity;
            _physics.SetVelocity(velocity);
        }
        
        _model.Velocity = velocity;
    }

    private void CheckGrounded()
    {
        // Unity-specific collision detection
        // This is the only place we use Unity Physics2D directly
        float raycastDistance = 0.1f;
        RaycastHit2D hit = Physics2D.Raycast(_rigidbody.position, Vector2.down, raycastDistance);
        _model.IsGrounded = hit.collider != null;
    }

    private void UpdateView()
    {
        // Delegate visual updates to View
        if (_view != null)
        {
            _view.UpdateVisuals(_model);
        }
    }

    public void OnEventRaised(GravityReversedEvent eventData)
    {
        // Update gravity state from event
        _currentGravity = eventData.NewGravity.y;
    }

    public void OnEventRaised(GoalReachedEvent eventData)
    {
        // Transition to goal reached state
        if (!_stateMachine.IsInState<PlayerGoalReachedState>())
        {
            _stateMachine.TransitionTo<PlayerGoalReachedState>();
        }
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<GravityReversedEvent>(this);
        EventBus.Unsubscribe<GoalReachedEvent>(this);
    }
}
