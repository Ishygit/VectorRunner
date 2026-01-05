using NUnit.Framework;

/// <summary>
/// Unit tests for StateMachine state management.
/// </summary>
public class StateMachineTests
{
    private class TestState : IState
    {
        public bool EnterCalled { get; private set; }
        public bool UpdateCalled { get; private set; }
        public bool ExitCalled { get; private set; }

        public void Enter()
        {
            EnterCalled = true;
        }

        public void Update()
        {
            UpdateCalled = true;
        }

        public void Exit()
        {
            ExitCalled = true;
        }
    }

    private class AnotherTestState : IState
    {
        public bool EnterCalled { get; private set; }

        public void Enter()
        {
            EnterCalled = true;
        }

        public void Update() { }
        public void Exit() { }
    }

    [Test]
    public void TransitionTo_CallsExitAndEnter()
    {
        // Arrange
        StateMachine stateMachine = new StateMachine();
        TestState state1 = new TestState();
        AnotherTestState state2 = new AnotherTestState();

        stateMachine.RegisterState(state1);
        stateMachine.RegisterState(state2);

        stateMachine.TransitionTo<TestState>();

        // Act
        stateMachine.TransitionTo<AnotherTestState>();

        // Assert
        Assert.IsTrue(state1.ExitCalled);
        Assert.IsTrue(state2.EnterCalled);
    }

    [Test]
    public void Update_CallsCurrentStateUpdate()
    {
        // Arrange
        StateMachine stateMachine = new StateMachine();
        TestState state = new TestState();
        stateMachine.RegisterState(state);
        stateMachine.TransitionTo<TestState>();

        // Act
        stateMachine.Update();

        // Assert
        Assert.IsTrue(state.UpdateCalled);
    }

    [Test]
    public void IsInState_ReturnsTrueWhenInState()
    {
        // Arrange
        StateMachine stateMachine = new StateMachine();
        TestState state = new TestState();
        stateMachine.RegisterState(state);
        stateMachine.TransitionTo<TestState>();

        // Act & Assert
        Assert.IsTrue(stateMachine.IsInState<TestState>());
        Assert.IsFalse(stateMachine.IsInState<AnotherTestState>());
    }
}

