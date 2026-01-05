using UnityEngine;
using GameEvents;

/// <summary>
/// Local gravity field - one of the 3 core systems (Gravity Manipulation).
/// 
/// WHY: Implements localized gravity zones that override global gravity.
/// Supports both directional (uniform field) and spherical (radial field) gravity.
/// 
/// This is a View/Controller hybrid: it detects collisions (Unity) and applies
/// physics forces (core system). The gravity calculation is simple enough that
/// extracting it to a service would add unnecessary complexity.
/// </summary>
public class GravityZone : MonoBehaviour
{
    public enum GravityType
    {
        Spherical,      // Gravity points toward center (radial field)
        Directional     // Gravity in a specific direction (uniform field)
    }

    [SerializeField] private GravityType _gravityType = GravityType.Directional;
    [SerializeField] private Vector2 _gravityDirection = Vector2.down;
    [SerializeField] private float _gravityStrength = 9.81f;
    [SerializeField] private float _radius = 5f;
    [SerializeField] private bool _affectPlayerOnly = true;

    // Core/Physics/GravityCalculator.cs
    // This makes it unity triggered and not physics triggered
    // Applies results via rigidbody2D
   public static class GravityCalculator
   {
      public static Vector2D CalculateDirectional(Vector2D direction, float strength)
      {
         return direction.Normalized * strength;
      }

      public static Vector2D CalculateRadial(Vector2D source, Vector2D target, float strength)
      {
         Vector2D dir = source - target;
         return dir.Normalized * strength;
      }
   }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_affectPlayerOnly && !other.CompareTag("Player"))
        {
            return;
        }

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Raise event for View layer (visualization, UI updates)
            EventBus.Raise(new EnterGravityZoneEvent
            {
                GravityDirection = GetGravityDirectionAt(other.transform.position),
                GravityStrength = _gravityStrength
            });
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (_affectPlayerOnly && !other.CompareTag("Player"))
        {
            return;
        }

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // Apply gravity force (core system)
            Vector2 gravityDir = GetGravityDirectionAt(other.transform.position);
            Vector2 gravityForce = gravityDir * _gravityStrength * rb.mass;
            rb.AddForce(gravityForce, ForceMode2D.Force);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (_affectPlayerOnly && !other.CompareTag("Player"))
        {
            return;
        }

        // Raise event for View layer
        EventBus.Raise(new ExitGravityZoneEvent());
    }

    private Vector2 GetGravityDirectionAt(Vector2 position)
    {
        if (_gravityType == GravityType.Spherical)
        {
            // Radial gravity: points toward zone center
            Vector2 direction = (Vector2)transform.position - position;
            return direction.normalized;
        }
        else
        {
            // Directional gravity: uniform field direction
            return _gravityDirection.normalized;
        }
    }

    private void OnDrawGizmos()
    {
        // Visualize gravity zone in editor
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, _radius);

        if (_gravityType == GravityType.Directional)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, _gravityDirection.normalized * _radius);
        }
    }
}
