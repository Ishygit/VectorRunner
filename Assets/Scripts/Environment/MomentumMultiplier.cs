using UnityEngine;

/// <summary>
/// Momentum multiplier surface - one of the 3 core systems.
/// 
/// WHY: Scales velocity vectors on contact, maintaining direction but changing magnitude.
/// This creates gameplay through momentum manipulation without adding new force types.
/// 
/// The multiplier value is data-driven (set in Inspector) to enable level design tuning.
/// </summary>
public class MomentumMultiplier : MonoBehaviour
{
    [SerializeField] private float _multiplier = 2.0f;
    [SerializeField] private bool _affectPlayerOnly = true;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_affectPlayerOnly && !collision.gameObject.CompareTag("Player"))
        {
            return;
        }

        Rigidbody2D rb = collision.rigidbody;
        if (rb != null)
        {
            // Use engine-agnostic momentum calculator
            Vector2D currentVelocity = rb.velocity.ToVector2D();
            Vector2D scaledVelocity = MomentumCalculator.ScaleVelocity(currentVelocity, _multiplier);
            rb.velocity = scaledVelocity.ToUnityVector2();
        }
    }

    private void OnDrawGizmos()
    {
        // Visualize multiplier surface
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, transform.localScale);
    }
}
