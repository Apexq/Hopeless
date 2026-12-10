using UnityEngine;

namespace Hopeless.AI.States
{
    /// <summary>
    /// Go to where something was heard (or where the player was last seen) and look around.
    /// New noises update the target. Seeing the player hands control back to the brain.
    /// </summary>
    public class InvestigateState : IState
    {
        readonly EnemyBrain brain;
        Vector2 target;
        bool targetDirty;
        bool lookingAround;
        float lookTimer;
        Vector2 lookBase;

        public string Name => "Şüphelen";

        public InvestigateState(EnemyBrain brain) => this.brain = brain;

        public void SetTarget(Vector2 position)
        {
            target = position;
            targetDirty = true;
        }

        public void Enter()
        {
            EnemyConfig cfg = brain.BaseConfig;
            brain.Mover.Speed = Mathf.Lerp(cfg.patrolSpeed, cfg.chaseSpeed, 0.4f);
            lookingAround = false;
            targetDirty = true;
        }

        public void Tick(float dt)
        {
            if (brain.HandleSenses() && brain.Machine.Current != this) return;

            if (targetDirty)
            {
                targetDirty = false;
                lookingAround = false;
                brain.Mover.SetDestination(target);
            }

            if (!lookingAround)
            {
                if (brain.Mover.HasArrived || brain.Mover.PathFailed)
                {
                    lookingAround = true;
                    lookTimer = brain.BaseConfig.investigateLookTime;
                    lookBase = brain.Mover.Facing;
                    brain.Mover.Stop();
                }
                return;
            }

            // Sweep the view cone around: "where did it go?"
            lookTimer -= dt;
            float angle = Mathf.Sin(lookTimer * 2.6f) * 110f;
            brain.Mover.FaceTowards(Quaternion.Euler(0f, 0f, angle) * lookBase);

            if (lookTimer <= 0f) brain.OnInvestigationFinished();
        }

        public void Exit() { }
    }
}
