using UnityEngine;

namespace Hopeless.AI.States
{
    /// <summary>
    /// Dağıl: out of health. The shadow stops, can not be touched any more, dissolves (EnemyVisuals reads Progress)
    /// and then switches itself off. Nothing leaves this state.
    /// </summary>
    public class DefeatedState : IState
    {
        const float DissolveTime = 0.6f;
        readonly EnemyBrain brain;

        public string Name => "Dağıl";
        /// <summary>0 = just defeated, 1 = gone.</summary>
        public float Progress => Mathf.Clamp01(brain.Machine.TimeInState / DissolveTime);

        public DefeatedState(EnemyBrain brain) => this.brain = brain;

        public void Enter()
        {
            brain.Mover.Stop();
            foreach (Collider2D c in brain.GetComponents<Collider2D>()) c.enabled = false;
        }

        public void Tick(float dt)
        {
            if (Progress >= 1f) brain.gameObject.SetActive(false);
        }

        public void Exit() { }
    }
}
