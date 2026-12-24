namespace Hopeless.AI.Lie
{
    /// <summary>Yorul: the jump took everything. For a moment it can only lie there: the time to hit back.</summary>
    public class LieTiredState : IState
    {
        readonly LieBrain brain;

        public string Name => "Yorul";

        public LieTiredState(LieBrain brain) => this.brain = brain;

        public void Enter() => brain.Mover.Stop();

        public void Tick(float dt)
        {
            if (brain.Machine.TimeInState >= brain.Config.tiredTime) brain.Machine.ChangeState(brain.Hide);
        }

        public void Exit() { }
    }
}
