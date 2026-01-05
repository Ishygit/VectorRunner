/// <summary>
/// Interface for physics operations - abstracts Unity Rigidbody2D.
/// WHY: Allows state classes to operate on physics without Unity dependencies.
/// States can work with engine-agnostic Vector2D while the service handles Unity conversion.
/// </summary>
public interface IPhysicsService
{
    Vector2D GetVelocity();
    void SetVelocity(Vector2D velocity);
    Vector2D GetPosition();
    void SetPosition(Vector2D position);
    void AddForce(Vector2D force);
    void ApplyFriction(float frictionCoefficient, float minVelocityThreshold);
    void Freeze();
    void Unfreeze();
}

