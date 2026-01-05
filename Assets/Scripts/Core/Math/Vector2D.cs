using System;

/// <summary>
/// Engine-agnostic 2D vector for core game logic.
/// This allows physics and state calculations to be independent of Unity's Vector2,
/// enabling the core systems to be testable and portable.
/// </summary>
public struct Vector2D : IEquatable<Vector2D>
{
    public float X { get; set; }
    public float Y { get; set; }

    public Vector2D(float x, float y)
    {
        X = x;
        Y = y;
    }

    public float Magnitude => (float)Math.Sqrt(X * X + Y * Y);
    public float SqrMagnitude => X * X + Y * Y;

    public Vector2D Normalized
    {
        get
        {
            float mag = Magnitude;
            if (mag > 0.0001f)
            {
                return new Vector2D(X / mag, Y / mag);
            }
            return new Vector2D(0, 0);
        }
    }

    public static Vector2D Zero => new Vector2D(0, 0);
    public static Vector2D Right => new Vector2D(1, 0);
    public static Vector2D Up => new Vector2D(0, 1);
    public static Vector2D Down => new Vector2D(0, -1);

    public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
    public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
    public static Vector2D operator *(Vector2D a, float scalar) => new Vector2D(a.X * scalar, a.Y * scalar);
    public static Vector2D operator *(float scalar, Vector2D a) => new Vector2D(a.X * scalar, a.Y * scalar);
    public static Vector2D operator /(Vector2D a, float scalar) => new Vector2D(a.X / scalar, a.Y / scalar);
    public static Vector2D operator -(Vector2D a) => new Vector2D(-a.X, -a.Y);

    public bool Equals(Vector2D other) => X.Equals(other.X) && Y.Equals(other.Y);
    public override bool Equals(object obj) => obj is Vector2D other && Equals(other);
    public override int GetHashCode() => HashCode.Combine(X, Y);

    public override string ToString() => $"({X:F2}, {Y:F2})";
}

/// <summary>
/// Extension methods to convert between Unity Vector2 and engine-agnostic Vector2D.
/// This bridge layer allows core logic to remain engine-agnostic while Views can use Unity types.
/// </summary>
public static class Vector2DExtensions
{
    public static Vector2D ToVector2D(this UnityEngine.Vector2 v) => new Vector2D(v.x, v.y);
    public static UnityEngine.Vector2 ToUnityVector2(this Vector2D v) => new UnityEngine.Vector2(v.X, v.Y);
}

