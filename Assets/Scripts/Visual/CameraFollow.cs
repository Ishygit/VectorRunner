using UnityEngine;

/// <summary>
/// Smooth camera follow script for player tracking.
/// Optimized for performance with interpolation.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private float _smoothSpeed = 0.125f;
    [SerializeField] private Vector3 _offset = new Vector3(0, 0, -10);
    [SerializeField] private bool _useFixedUpdate = false;

    private void LateUpdate()
    {
        if (!_useFixedUpdate && _target != null)
        {
            FollowTarget();
        }
    }

    private void FixedUpdate()
    {
        if (_useFixedUpdate && _target != null)
        {
            FollowTarget();
        }
    }

    private void FollowTarget()
    {
        Vector3 desiredPosition = _target.position + _offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, _smoothSpeed);
        transform.position = smoothedPosition;
    }

    /// <summary>
    /// Set the target to follow.
    /// </summary>
    public void SetTarget(Transform target)
    {
        _target = target;
    }
}

