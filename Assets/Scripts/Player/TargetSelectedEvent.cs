using EventBus;
namespace Player
{
    public class TargetSelectedEvent : IEvent
    {
        public readonly bool Inverted = false;
        public TargetSelectedEvent(bool invert) => Inverted = invert;
    }
}