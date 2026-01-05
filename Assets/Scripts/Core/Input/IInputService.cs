/// <summary>
/// Interface for input operations - abstracts Unity Input system.
/// WHY: Allows state classes to read input without Unity dependencies.
/// Enables testing states without Unity runtime and potential input system swapping.
/// </summary>
public interface IInputService
{
    float GetHorizontalAxis();
    bool GetKeyDown(KeyCode key);
}

/// <summary>
/// Simple key code enum for engine-agnostic input.
/// </summary>
public enum KeyCode
{
    Space,
    R
}

