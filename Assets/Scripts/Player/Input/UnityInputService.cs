using UnityEngine;

/// <summary>
/// Unity-specific implementation of IInputService.
/// Bridges engine-agnostic input needs to Unity's Input system.
/// WHY: Separates input reading from core logic, enabling testability and input system swapping.
/// </summary>
public class UnityInputService : IInputService
{
    public float GetHorizontalAxis() => Input.GetAxisRaw("Horizontal");
    
    public bool GetKeyDown(KeyCode key)
    {
        return key switch
        {
            KeyCode.Space => UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space),
            KeyCode.R => UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.R),
            _ => false
        };
    }
}

