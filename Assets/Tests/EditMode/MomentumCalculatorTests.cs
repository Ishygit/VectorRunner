using NUnit.Framework;

/// <summary>
/// Unit tests for MomentumCalculator physics system.
/// 
/// WHY: Tests core physics logic without Unity runtime dependencies.
/// Uses engine-agnostic Vector2D to verify momentum conservation calculations.
/// </summary>
public class MomentumCalculatorTests
{
    [Test]
    public void CalculateConservedVelocity_EqualMasses_ReturnsAverage()
    {
        // Arrange
        float mass1 = 1.0f;
        Vector2D velocity1 = new Vector2D(10f, 0f);
        float mass2 = 1.0f;
        Vector2D velocity2 = new Vector2D(-10f, 0f);

        // Act
        Vector2D result = MomentumCalculator.CalculateConservedVelocity(mass1, velocity1, mass2, velocity2);

        // Assert
        Assert.AreEqual(Vector2D.Zero, result);
    }

    [Test]
    public void CalculateConservedVelocity_UnequalMasses_ConservesMomentum()
    {
        // Arrange
        float mass1 = 2.0f;
        Vector2D velocity1 = new Vector2D(10f, 0f);
        float mass2 = 1.0f;
        Vector2D velocity2 = Vector2D.Zero;

        // Act
        Vector2D result = MomentumCalculator.CalculateConservedVelocity(mass1, velocity1, mass2, velocity2);

        // Assert
        // Total momentum: (2 * 10 + 1 * 0) = 20
        // Total mass: 3
        // Conserved velocity: 20 / 3 = 6.67
        Vector2D expected = new Vector2D(20f / 3f, 0f);
        Assert.AreEqual(expected.X, result.X, 0.01f);
        Assert.AreEqual(expected.Y, result.Y, 0.01f);
    }

    [Test]
    public void ApplyImpulse_AddsVelocityChange()
    {
        // Arrange
        Vector2D currentVelocity = new Vector2D(5f, 0f);
        Vector2D impulse = new Vector2D(10f, 0f);
        float mass = 1.0f;

        // Act
        Vector2D result = MomentumCalculator.ApplyImpulse(currentVelocity, impulse, mass);

        // Assert
        // Δv = impulse / mass = 10 / 1 = 10
        // New velocity = 5 + 10 = 15
        Vector2D expected = new Vector2D(15f, 0f);
        Assert.AreEqual(expected.X, result.X, 0.01f);
        Assert.AreEqual(expected.Y, result.Y, 0.01f);
    }

    [Test]
    public void ScaleVelocity_MaintainsDirection()
    {
        // Arrange
        Vector2D velocity = new Vector2D(3f, 4f); // Magnitude = 5
        float multiplier = 2f;

        // Act
        Vector2D result = MomentumCalculator.ScaleVelocity(velocity, multiplier);

        // Assert
        // Scaled magnitude should be 10 (5 * 2)
        Assert.AreEqual(10f, result.Magnitude, 0.01f);
        // Direction should be preserved
        Assert.AreEqual(velocity.Normalized.X, result.Normalized.X, 0.01f);
        Assert.AreEqual(velocity.Normalized.Y, result.Normalized.Y, 0.01f);
    }

    [Test]
    public void CalculateConservedVelocity_ZeroMass_ReturnsZero()
    {
        // Arrange
        float mass1 = 0f;
        Vector2D velocity1 = new Vector2D(10f, 0f);
        float mass2 = 1.0f;
        Vector2D velocity2 = Vector2D.Zero;

        // Act
        Vector2D result = MomentumCalculator.CalculateConservedVelocity(mass1, velocity1, mass2, velocity2);

        // Assert
        // Zero mass should return zero (safety check)
        Assert.AreEqual(Vector2D.Zero, result);
    }
}
