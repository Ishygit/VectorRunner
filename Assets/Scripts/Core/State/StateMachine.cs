using System.Collections.Generic;

/// <summary>
/// Hierarchical state machine for managing object behaviors.
/// Supports state transitions and nested states.
/// </summary>
public class StateMachine
{
    private IState _currentState;
    private readonly Dictionary<System.Type, IState> _states = new Dictionary<System.Type, IState>();

    /// <summary>
    /// Register a state with the state machine.
    /// </summary>
    /// <param name="state">State to register</param>
    public void RegisterState(IState state)
    {
        _states[state.GetType()] = state;
    }

    /// <summary>
    /// Transition to a new state.
    /// </summary>
    /// <typeparam name="T">Type of state to transition to</typeparam>
    public void TransitionTo<T>() where T : IState
    {
        if (_states.TryGetValue(typeof(T), out IState newState))
        {
            if (_currentState != null)
            {
                _currentState.Exit();
            }

            _currentState = newState;
            _currentState.Enter();
        }
    }

    /// <summary>
    /// Update the current state.
    /// </summary>
    public void Update()
    {
        _currentState?.Update();
    }

    /// <summary>
    /// Get the current state type.
    /// </summary>
    public System.Type GetCurrentStateType()
    {
        return _currentState?.GetType();
    }

    /// <summary>
    /// Check if currently in a specific state.
    /// </summary>
    public bool IsInState<T>() where T : IState
    {
        return _currentState is T;
    }
}

