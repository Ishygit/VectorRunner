using UnityEngine;

/// <summary>
/// Unity-specific implementation of IPhysicsService.
/// Bridges engine-agnostic core logic to Unity's Rigidbody2D.
/// WHY: Separates View/Controller layer (Unity-dependent) from Model/State layer (engine-agnostic).
/// </summary>
public class UnityPhysicsService : IPhysicsService
{
    private readonly Rigidbody2D _rigidbody;

    public UnityPhysicsService(Rigidbody2D rigidbody)
    {
        _rigidbody = rigidbody;
    }

    public Vector2D GetVelocity() => _rigidbody.velocity.ToVector2D();
    
    public void SetVelocity(Vector2D velocity) => _rigidbody.velocity = velocity.ToUnityVector2();
    
    public Vector2D GetPosition() => _rigidbody.position.ToVector2D();
    
    public void AddForce(Vector2D force) => _rigidbody.AddForce(force.ToUnityVector2(), ForceMode2D.Force);
    
    public void ApplyFriction(float frictionCoefficient, float minVelocityThreshold)
    {
        Vector2D velocity = GetVelocity();
        velocity = new Vector2D(velocity.X * (1f - frictionCoefficient), velocity.Y);
        
        if (velocity.Magnitude < minVelocityThreshold)
        {
            velocity = Vector2D.Zero;
        }
        
        SetVelocity(velocity);
    }

    public void SetPosition(Vector2D position) => _rigidbody.position = position.ToUnityVector2();
    
    public void Freeze()
    {
        _rigidbody.velocity = UnityEngine.Vector2.zero;
        _rigidbody.isKinematic = true;
        _rigidbody.constraints = RigidbodyConstraints2D.FreezeAll;
    }
    
    public void Unfreeze()
    {
        _rigidbody.isKinematic = false;
        _rigidbody.constraints = RigidbodyConstraints2D.None;
    }
}

