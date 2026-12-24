namespace Hopeless.AI.Npc
{
    /// <summary>
    /// Konuş: stand still, face Alihan, one speech bubble per E press. Walking away pauses the talk
    /// (it continues at the same line next time); the world does not stop, so shadows can interrupt.
    /// </summary>
    public class NpcTalkState : IState
    {
        const float UntilNextPress = 60f;

        readonly NpcBrain brain;
        int index;

        public string Name => "Konuş";

        public NpcTalkState(NpcBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Stop();
            Show();
        }

        public void Tick(float dt)
        {
            brain.Mover.FaceTowards(brain.PlayerPosition - brain.Position);
            if (brain.DistanceToPlayer > brain.Config.talkBreakDistance) brain.ReturnToNormal();
        }

        /// <summary>E again: the next line, or the end.</summary>
        public void Next()
        {
            index++;
            Show();
        }

        void Show()
        {
            string line = brain.LineAt(index);
            if (line != null) { brain.Say(line, UntilNextPress); return; }
            index = 0;
            brain.FinishTalk();
        }

        public void Exit() => brain.StopTalking();
    }
}
