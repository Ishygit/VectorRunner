using UnityEngine;
using UnityEngine.UI;
using TMPro;
using GameEvents;

/// <summary>
/// Displays system states and physics information in a minimalist UI.
/// Shows velocity, momentum, and active forces.
/// </summary>
public class PhysicsInfoUI : MonoBehaviour, IEventListener<PlayerImpulseEvent>, IEventListener<GravityReversedEvent>
{
    [SerializeField] private TextMeshProUGUI _velocityText;
    [SerializeField] private TextMeshProUGUI _momentumText;
    [SerializeField] private TextMeshProUGUI _gravityText;
    [SerializeField] private Image _gravityIndicator;

    private Vector2 _currentVelocity;
    private Vector2 _currentGravity = new Vector2(0, -9.81f);

    private void Awake()
    {
        if (_velocityText == null)
        {
            _velocityText = GameObject.Find("VelocityText")?.GetComponent<TextMeshProUGUI>();
        }

        if (_momentumText == null)
        {
            _momentumText = GameObject.Find("MomentumText")?.GetComponent<TextMeshProUGUI>();
        }

        if (_gravityText == null)
        {
            _gravityText = GameObject.Find("GravityText")?.GetComponent<TextMeshProUGUI>();
        }

        EventBus.Subscribe<PlayerImpulseEvent>(this);
        EventBus.Subscribe<GravityReversedEvent>(this);
    }

    private void Update()
    {
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (_velocityText != null)
        {
            _velocityText.text = $"Velocity: {_currentVelocity.magnitude:F2} m/s";
        }

        if (_momentumText != null)
        {
            float momentum = _currentVelocity.magnitude * 1.0f; // Assuming mass = 1
            _momentumText.text = $"Momentum: {momentum:F2} kg·m/s";
        }

        if (_gravityText != null)
        {
            _gravityText.text = $"Gravity: {_currentGravity.y:F2} m/s²";
        }

        if (_gravityIndicator != null)
        {
            _gravityIndicator.color = _currentGravity.y > 0 ? Color.red : Color.blue;
        }
    }

    public void SetVelocity(Vector2 velocity)
    {
        _currentVelocity = velocity;
    }

    public void OnEventRaised(PlayerImpulseEvent eventData)
    {
        // Update UI when impulse is applied
    }

    public void OnEventRaised(GravityReversedEvent eventData)
    {
        _currentGravity = eventData.NewGravity;
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe<PlayerImpulseEvent>(this);
        EventBus.Unsubscribe<GravityReversedEvent>(this);
    }
}

