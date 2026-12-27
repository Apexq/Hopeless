using System.Collections;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// One scene of the nightmare. NightmarePrologue plays them in order and waits for each to end.
    /// </summary>
    public abstract class NightmareScene : MonoBehaviour
    {
        [SerializeField] protected NightmareStage stage;
        [SerializeField] protected DreamBike bike;
        [SerializeField] protected DreamCar car;

        /// <summary>The whole scene, from its first frame to its last.</summary>
        public abstract IEnumerator Play();
    }
}
