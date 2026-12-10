using System;

namespace Hopeless.AI
{
    /// <summary>One behaviour of an enemy (patrol, chase...). Each state decides when to leave itself.</summary>
    public interface IState
    {
        string Name { get; }
        void Enter();
        void Tick(float deltaTime);
        void Exit();
    }

    /// <summary>
    /// Minimal finite state machine: exactly one current state, Exit() on the old one and
    /// Enter() on the new one when it changes.
    /// </summary>
    public class StateMachine
    {
        public IState Current { get; private set; }
        public float TimeInState { get; private set; }

        /// <summary>(previous, next)</summary>
        public event Action<IState, IState> OnStateChanged;

        public void ChangeState(IState next)
        {
            if (next == null) return;
            IState previous = Current;
            previous?.Exit();
            Current = next;
            TimeInState = 0f;
            Current.Enter();
            OnStateChanged?.Invoke(previous, next);
        }

        public void Tick(float deltaTime)
        {
            TimeInState += deltaTime;
            Current?.Tick(deltaTime);
        }
    }
}
