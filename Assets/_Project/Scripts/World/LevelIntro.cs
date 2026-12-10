using System.Collections;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>Shows the level's opening lines of story, one after another.</summary>
    public class LevelIntro : MonoBehaviour
    {
        [SerializeField] CollectionTracker tracker;
        [SerializeField, TextArea] string[] lines;
        [SerializeField] float delayBetweenLines = 3.2f;

        IEnumerator Start()
        {
            yield return new WaitForSeconds(0.8f);
            foreach (string line in lines)
            {
                tracker.ShowStory(line);
                yield return new WaitForSeconds(delayBetweenLines);
            }
        }
    }
}
