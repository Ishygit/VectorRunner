/// <summary>
/// Engine-agnostic momentum conservation calculations.
/// Core physics logic separated from Unity dependencies to enable:
/// - Unit testing without Unity runtime
/// - Mathematical clarity and readability
/// - Potential portability to other engines
/// 
/// Implements conservation of momentum: v = (m1v1 + m2v2)/(m1+m2)
/// </summary>
public static class MomentumCalculator
{
    /// <summary>
    /// Calculate the resulting velocity after collision using momentum conservation.
    /// This is the core mathematical operation that preserves momentum across interactions.
    /// </summary>
    /// <param name="mass1">Mass of first object</param>
    /// <param name="velocity1">Velocity of first object</param>
    /// <param name="mass2">Mass of second object</param>
    /// <param name="velocity2">Velocity of second object</param>
    /// <returns>Resulting velocity vector that conserves total momentum</returns>
    public static Vector2D CalculateConservedVelocity(float mass1, Vector2D velocity1, float mass2, Vector2D velocity2)
    {
        float totalMass = mass1 + mass2;
        if (totalMass <= 0f)
        {
            return Vector2D.Zero;
        }

        // Total momentum before collision
        Vector2D totalMomentum = (mass1 * velocity1) + (mass2 * velocity2);
        
        // Conserved velocity = total momentum / total mass
        return totalMomentum / totalMass;
    }

    /// <summary>
    /// Apply an impulse to a velocity, conserving momentum.
    /// Impulse = force * time, and velocity change = impulse / mass.
    /// This maintains momentum conservation: p = mv, so Δv = Δp/m
    /// </summary>
    /// <param name="currentVelocity">Current velocity</param>
    /// <param name="impulse">Impulse force to apply (force * time)</param>
    /// <param name="mass">Mass of the object</param>
    /// <returns>New velocity after impulse application</returns>
    public static Vector2D ApplyImpulse(Vector2D currentVelocity, Vector2D impulse, float mass)
    {
        if (mass <= 0f)
        {
            return currentVelocity;
        }

        // Velocity change from impulse: Δv = impulse / mass
        Vector2D velocityChange = impulse / mass;
        return currentVelocity + velocityChange;
    }

    /// <summary>
    /// Scale velocity by a multiplier while maintaining direction.
    /// Used by momentum multiplier surfaces to change velocity magnitude
    /// without affecting direction, preserving the vector's orientation.
    /// </summary>
    /// <param name="velocity">Velocity to scale</param>
    /// <param name="multiplier">Scaling factor (e.g., 2.0 doubles speed, 0.5 halves it)</param>
    /// <returns>Scaled velocity with same direction, new magnitude</returns>
    public static Vector2D ScaleVelocity(Vector2D velocity, float multiplier)
    {
        return velocity * multiplier;
    }
}
