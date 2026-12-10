using Hopeless.Hope;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Hold to hide your light: you walk slowly and silently and enemies see you from much closer,
    /// but hope can't recover while you hide. The stealth half of the game.
    /// </summary>
    public class PlayerDim : MonoBehaviour
    {
        [SerializeField] PlayerInputReader input;
        [SerializeField] HopeSystem hope;

        public bool IsDimmed { get; private set; }

        void Update()
        {
            bool dimmed = input != null && input.DimHeld;
            if (dimmed == IsDimmed) return;

            IsDimmed = dimmed;
            if (hope != null) hope.RegenBlocked = dimmed;
        }
    }
}
