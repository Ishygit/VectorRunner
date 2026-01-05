using UnityEngine;

/// <summary>
/// Visualizes invisible forces (vectors, momentum, gravity fields) in the game.
/// Provides visual feedback for mathematical systems.
/// </summary>
public class ForceVisualizer : MonoBehaviour
{
    [SerializeField] private LineRenderer _forceLine;
    [SerializeField] private float _vectorScale = 1f;
    [SerializeField] private Color _forceColor = Color.cyan;

    private void Awake()
    {
        if (_forceLine == null)
        {
            GameObject lineObj = new GameObject("ForceLine");
            lineObj.transform.SetParent(transform);
            _forceLine = lineObj.AddComponent<LineRenderer>();
        }

        InitializeLineRenderer();
    }

    private void InitializeLineRenderer()
    {
        _forceLine.startWidth = 0.1f;
        _forceLine.endWidth = 0.05f;
        _forceLine.material = new Material(Shader.Find("Sprites/Default"));
        _forceLine.startColor = _forceColor;
        _forceLine.endColor = new Color(_forceColor.r, _forceColor.g, _forceColor.b, 0f);
        _forceLine.positionCount = 2;
    }

    /// <summary>
    /// Visualize a force vector at a position.
    /// </summary>
    public void VisualizeForce(Vector2 position, Vector2 force)
    {
        if (_forceLine == null) return;

        Vector2 startPos = position;
        Vector2 endPos = startPos + (force.normalized * force.magnitude * _vectorScale);

        _forceLine.SetPosition(0, startPos);
        _forceLine.SetPosition(1, endPos);
        _forceLine.enabled = force.magnitude > 0.1f;
    }

    /// <summary>
    /// Hide the force visualization.
    /// </summary>
    public void Hide()
    {
        if (_forceLine != null)
        {
            _forceLine.enabled = false;
        }
    }
}

