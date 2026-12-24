namespace Hopeless.AI.Lie
{
    /// <summary>Kılık: a phone on the floor with a message on it. Does nothing at all until Alihan is close and in sight.</summary>
    public class LieDisguiseState : IState
    {
        readonly LieBrain brain;

        public string Name => "Kılık";

        public LieDisguiseState(LieBrain brain) => this.brain = brain;

        public void Enter() => brain.Mover.Stop();

        public void Tick(float dt)
        {
            if (brain.Machine.TimeInState >= brain.Config.armTime && brain.CanLunge) brain.OnPlayerSpotted();
        }

        public void Exit() { }
    }
}
