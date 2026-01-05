using UnityEngine;
using GameEvents;

/// <summary>
/// Goal object that triggers win condition when player reaches it.
/// </summary>
public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            EventBus.Raise(new GoalReachedEvent
            {
                Position = transform.position
            });
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}

