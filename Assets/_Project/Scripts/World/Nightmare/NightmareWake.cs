using System.Collections;
using Hopeless.CameraSystem;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// Scene 4. A hard cut: the headlight becomes a white screen and the dream is gone. Silence, a gasp. He is in
    /// his bed, the screen shakes, he jumps up. NightmarePrologue then lets the normal level start.
    /// </summary>
    public class NightmareWake : NightmareScene
    {
        [SerializeField] NightmareShadows shadows;
        [SerializeField] SpriteRenderer skidMarks;
        [SerializeField] SpriteRenderer bed;
        [SerializeField] Sprite bedSleeping;
        [SerializeField] Sprite bedEmpty;
        [SerializeField] AudioClip levelMusic;
        [SerializeField] AudioClip wakeGasp;
        [Tooltip("Shows the short lines at the top of the screen.")]
        [SerializeField] CollectionTracker story;
        [SerializeField] string wakeLine;

        public override IEnumerator Play()
        {
            stage.SetFlash(Color.white, 1f);
            shadows.Clear();
            bike.Hide();
            car.Hide();
            skidMarks.enabled = false;
            stage.LeaveDream();
            stage.DuckMusic(1f);
            stage.ChangeMusic(levelMusic);

            stage.PlayerSprite.enabled = false;  // he is still lying under the blanket
            bed.sprite = bedSleeping;
            stage.Sound(wakeGasp, 1f);
            CameraShake.Add(0.9f);

            // The white clears and we see him still lying under the blanket...
            yield return new WaitForSeconds(0.15f);
            stage.FadeFlash(Color.white, 1f, 0f, 0.9f);
            yield return new WaitForSeconds(1.15f);

            // ...then he jumps out of bed.
            bed.sprite = bedEmpty;
            stage.PlayerSprite.enabled = true;
            CameraShake.Add(0.5f);
            stage.Hop();
            yield return new WaitForSeconds(0.6f);

            story.ShowStory(wakeLine);
        }
    }
}
