using NUnit.Framework;
using GameEvents;

/// <summary>
/// Unit tests for EventBus event system.
/// </summary>
public class EventBusTests
{
    private class TestListener : IEventListener<PlayerImpulseEvent>
    {
        public bool EventReceived { get; private set; }
        public PlayerImpulseEvent ReceivedEvent { get; private set; }

        public void OnEventRaised(PlayerImpulseEvent eventData)
        {
            EventReceived = true;
            ReceivedEvent = eventData;
        }
    }

    [SetUp]
    public void SetUp()
    {
        EventBus.Clear();
    }

    [TearDown]
    public void TearDown()
    {
        EventBus.Clear();
    }

    [Test]
    public void Subscribe_ListenerReceivesEvent()
    {
        // Arrange
        TestListener listener = new TestListener();
        EventBus.Subscribe<PlayerImpulseEvent>(listener);

        PlayerImpulseEvent testEvent = new PlayerImpulseEvent
        {
            Direction = new UnityEngine.Vector2(1f, 0f),
            Force = 10f,
            Position = UnityEngine.Vector2.zero
        };

        // Act
        EventBus.Raise(testEvent);

        // Assert
        Assert.IsTrue(listener.EventReceived);
        Assert.AreEqual(testEvent.Force, listener.ReceivedEvent.Force);
    }

    [Test]
    public void Unsubscribe_ListenerDoesNotReceiveEvent()
    {
        // Arrange
        TestListener listener = new TestListener();
        EventBus.Subscribe<PlayerImpulseEvent>(listener);
        EventBus.Unsubscribe<PlayerImpulseEvent>(listener);

        PlayerImpulseEvent testEvent = new PlayerImpulseEvent();

        // Act
        EventBus.Raise(testEvent);

        // Assert
        Assert.IsFalse(listener.EventReceived);
    }

    [Test]
    public void MultipleListeners_AllReceiveEvent()
    {
        // Arrange
        TestListener listener1 = new TestListener();
        TestListener listener2 = new TestListener();
        EventBus.Subscribe<PlayerImpulseEvent>(listener1);
        EventBus.Subscribe<PlayerImpulseEvent>(listener2);

        PlayerImpulseEvent testEvent = new PlayerImpulseEvent();

        // Act
        EventBus.Raise(testEvent);

        // Assert
        Assert.IsTrue(listener1.EventReceived);
        Assert.IsTrue(listener2.EventReceived);
    }
}

