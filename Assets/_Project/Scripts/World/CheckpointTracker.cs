using System;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>Remembers the last lamp the player lit; "continue" brings the player back there.</summary>
    public class CheckpointTracker : MonoBehaviour
    {
        [SerializeField] PlayerMotor player;

        Vector2 checkpoint;

        public event Action OnCheckpointReached;

        void Start() => checkpoint = player.transform.position;

        public void SetCheckpoint(Vector2 position)
        {
            checkpoint = position;
            OnCheckpointReached?.Invoke();
        }

        public void RespawnPlayer() => player.Teleport(checkpoint);
    }
}
