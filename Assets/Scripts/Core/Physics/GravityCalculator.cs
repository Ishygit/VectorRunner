/// <summary>
/// Engine-agnostic gravity force calculations.
/// 
/// WHY: Separates gravity calculations from Unity dependencies, enabling:
/// - Unit testing without Unity runtime
/// - Mathematical clarity (gravity as a force calculation)
/// - Consistency with MomentumCalculator pattern
/// - Composability (gravity can be combined with other forces)
/// 
/// Gravity is one of the 3 core systems (Gravity Manipulation).
/// </summary>
public static class GravityCalculator
{
    /// <summary>
    /// Calculate linear gravity force in a given direction.
    /// Used for both global gravity and directional gravity zones.
    /// 
    /// Formula: F = direction * strength * mass
    /// </summary>
    /// <param name="direction">Direction of gravity (will be normalized)</param>
    /// <param name="strength">Gravity strength (magnitude, typically 9.81 m/s²)</param>
    /// <param name="mass">Mass of the object experiencing gravity</param>
    /// <returns>Gravity force vector</returns>
    public static Vector2D Linear(Vector2D direction, float strength, float mass)
    {
        return direction.Normalized * strength * mass;
    }
}

