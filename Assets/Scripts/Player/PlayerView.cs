using UnityEngine;

/// <summary>
/// View component for player visual representation.
/// 
/// WHY: Separates visual concerns from game logic. View ONLY handles:
/// - Rendering (sprites, particles, lines)
/// - Visual effects (trails, indicators)
/// - UI updates
/// 
/// View receives engine-agnostic Model data and converts to Unity types for rendering.
/// This keeps View as the ONLY layer that needs Unity rendering APIs.
/// </summary>
public class PlayerView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private LineRenderer _velocityIndicator;
    [SerializeField] private ParticleSystem _momentumTrail;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_spriteRenderer == null)
            {
                _spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }
        }

        InitializeVelocityIndicator();
        InitializeMomentumTrail();
    }

    private void InitializeVelocityIndicator()
    {
        if (_velocityIndicator == null)
        {
            GameObject indicatorObj = new GameObject("VelocityIndicator");
            indicatorObj.transform.SetParent(transform);
            _velocityIndicator = indicatorObj.AddComponent<LineRenderer>();
        }

        _velocityIndicator.startWidth = 0.1f;
        _velocityIndicator.endWidth = 0.05f;
        _velocityIndicator.material = new Material(Shader.Find("Sprites/Default"));
        _velocityIndicator.startColor = Color.cyan;
        _velocityIndicator.endColor = Color.blue;
        _velocityIndicator.positionCount = 2;
    }

    private void InitializeMomentumTrail()
    {
        if (_momentumTrail == null)
        {
            GameObject trailObj = new GameObject("MomentumTrail");
            trailObj.transform.SetParent(transform);
            _momentumTrail = trailObj.AddComponent<ParticleSystem>();
        }

        var main = _momentumTrail.main;
        main.startLifetime = 0.5f;
        main.startColor = Color.white;
        main.maxParticles = 100;
    }

    /// <summary>
    /// Update visual representation based on model state.
    /// Converts engine-agnostic Vector2D to Unity Vector2 for rendering.
    /// </summary>
    public void UpdateVisuals(PlayerModel model)
    {
        // Convert engine-agnostic types to Unity types for rendering
        Vector2 position = model.Position.ToUnityVector2();
        Vector2 velocity = model.Velocity.ToUnityVector2();

        // Update velocity indicator (visualizes momentum vector)
        if (_velocityIndicator != null)
        {
            Vector2 startPos = position;
            Vector2 endPos = startPos + (velocity * 0.2f); // Scale for visibility
            _velocityIndicator.SetPosition(0, startPos);
            _velocityIndicator.SetPosition(1, endPos);
            _velocityIndicator.enabled = velocity.magnitude > 0.1f;
        }

        // Update facing direction
        if (model.FacingDirection.X < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }

        // Update particle trail based on velocity magnitude
        if (_momentumTrail != null)
        {
            var emission = _momentumTrail.emission;
            emission.rateOverTime = velocity.magnitude * 5f;
        }
    }
}
