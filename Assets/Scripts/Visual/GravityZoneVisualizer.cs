using UnityEngine;

/// <summary>
/// Visualizes gravity zones with procedural effects.
/// Color-codes gravity direction and strength.
/// </summary>
[RequireComponent(typeof(GravityZone))]
public class GravityZoneVisualizer : MonoBehaviour
{
    [SerializeField] private LineRenderer _gravityFieldLines;
    [SerializeField] private ParticleSystem _gravityParticles;
    [SerializeField] private int _fieldLineCount = 8;

    private GravityZone _gravityZone;

    private void Awake()
    {
        _gravityZone = GetComponent<GravityZone>();
        InitializeVisuals();
    }

    private void InitializeVisuals()
    {
        // Initialize field lines
        if (_gravityFieldLines == null)
        {
            GameObject linesObj = new GameObject("GravityFieldLines");
            linesObj.transform.SetParent(transform);
            _gravityFieldLines = linesObj.AddComponent<LineRenderer>();
        }

        _gravityFieldLines.startWidth = 0.05f;
        _gravityFieldLines.endWidth = 0.02f;
        _gravityFieldLines.material = new Material(Shader.Find("Sprites/Default"));
        _gravityFieldLines.startColor = Color.yellow;
        _gravityFieldLines.endColor = new Color(1f, 1f, 0f, 0f);

        // Initialize particles
        if (_gravityParticles == null)
        {
            GameObject particlesObj = new GameObject("GravityParticles");
            particlesObj.transform.SetParent(transform);
            _gravityParticles = particlesObj.AddComponent<ParticleSystem>();
        }

        var main = _gravityParticles.main;
        main.startLifetime = 2f;
        main.startColor = Color.yellow;
        main.maxParticles = 50;
    }

    private void Update()
    {
        UpdateFieldLines();
    }

    private void UpdateFieldLines()
    {
        // Visualize gravity field with radial lines
        // This is a simplified visualization
    }
}

