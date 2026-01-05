using UnityEngine;

/// <summary>
/// ScriptableObject containing all tunable game parameters.
/// Enables data-driven configuration without code changes.
/// </summary>
[CreateAssetMenu(fileName = "GameConfig", menuName = "Vector Runner/Game Config")]
public class GameConfig : ScriptableObject
{
    [Header("Player Settings")]
    [Tooltip("Player mass for physics calculations")]
    public float PlayerMass = 1.0f;
    
    [Tooltip("Impulse force applied when spacebar is pressed")]
    public float ImpulseForce = 10.0f;
    
    [Tooltip("Cooldown between impulse applications (seconds)")]
    public float ImpulseCooldown = 0.2f;
    
    [Tooltip("Air control factor (0-1)")]
    [Range(0f, 1f)]
    public float AirControl = 0.3f;
    
    [Tooltip("Ground friction coefficient")]
    [Range(0f, 1f)]
    public float GroundFriction = 0.8f;

    [Header("Gravity Settings")]
    [Tooltip("Base gravity strength")]
    public float BaseGravity = 9.81f;
    
    [Tooltip("Cooldown for gravity reversal (seconds)")]
    public float GravityReversalCooldown = 0.5f;

    [Header("Physics Settings")]
    [Tooltip("Minimum velocity magnitude before applying friction")]
    public float MinVelocityThreshold = 0.1f;
    
    [Tooltip("Maximum velocity magnitude")]
    public float MaxVelocity = 50.0f;

    [Header("Performance Settings")]
    [Tooltip("Enable physics interpolation for smooth movement")]
    public bool UseInterpolation = true;
    
    [Tooltip("Target frame rate")]
    public int TargetFrameRate = 90;
}

