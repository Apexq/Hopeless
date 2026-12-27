using System.Collections;
using Hopeless.Core;
using Hopeless.Player;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// The opening of the game: the night of the accident, as a short playable nightmare.
    /// Then Alihan wakes up in his bed.
    ///
    /// This class is only the director: it holds back the normal level, plays the four scenes one after
    /// the other and then lets the level start. Each scene is its own component on the same object:
    ///
    ///  1. NightmareDream    - a rainy night street. Alihan sees himself and Ece on Kuzgun; they keep sliding away.
    ///  2. NightmareCrash    - Kuzgun takes off, a car comes out of the crossroads, impact.
    ///  3. NightmareCollapse - Ece gets up as a shadow, the voices of guilt pile up, everything turns white.
    ///  4. NightmareWake     - he jumps out of bed, the chapter pages open.
    ///
    /// The scenes share NightmareStage (Alihan, camera, light, sound) and DreamBike (Kuzgun with its riders).
    /// The road is a walled-off part of the level map, so no separate Unity scene is needed.
    /// "Bölümü yeniden başlat" skips all of this, like it skips the chapter pages.
    /// </summary>
    public class NightmarePrologue : MonoBehaviour
    {
        public enum Phase { Waiting, Dream, Crash, Collapse, Wake, Done }

        [SerializeField] NightmareStage stage;

        [Header("Scenes, in order")]
        [SerializeField] NightmareDream dream;
        [SerializeField] NightmareCrash crash;
        [SerializeField] NightmareCollapse collapse;
        [SerializeField] NightmareWake wake;

        [Header("Waits until he is awake")]
        [SerializeField] PlayerInputReader input;
        [SerializeField] DespairWave wave;
        [Tooltip("The chapter pages: started only after waking up.")]
        [SerializeField] Behaviour chapterPages;
        [Tooltip("The level's first thoughts: started after the chapter pages.")]
        [SerializeField] Behaviour levelIntro;
        [Tooltip("HUD parts that make no sense in a dream (hope bar, clock, flare).")]
        [SerializeField] GameObject[] hiddenHud;

        public Phase Current { get; private set; } = Phase.Waiting;

        void Awake()
        {
            if (SceneLoader.IsReload)
            {
                Current = Phase.Done;
                return;
            }
            // Everything that normally starts with the level waits for the dream to end.
            chapterPages.enabled = false;
            levelIntro.enabled = false;
            wave.enabled = false;
            stage.SetFlash(Color.black, 1f); // hides the bedroom during the first frame
        }

        IEnumerator Start()
        {
            if (Current == Phase.Done) yield break;

            stage.RememberReality();
            yield return null; // let every other Start run first (the checkpoint stays at the bed)

            input.AbilitiesEnabled = false;   // no dash, no lamp swing, no Selektör in the dream
            ShowHud(false);

            Current = Phase.Dream;
            yield return dream.Play();
            Current = Phase.Crash;
            yield return crash.Play();
            Current = Phase.Collapse;
            yield return collapse.Play();

            Current = Phase.Wake;
            input.SetGameplayEnabled(false);
            yield return wake.Play();
            ShowHud(true);
            wave.enabled = true;
            yield return new WaitForSeconds(2.6f);   // time to read his first thought
            input.SetGameplayEnabled(true);
            input.AbilitiesEnabled = true;

            Current = Phase.Done;
            chapterPages.enabled = true; // its Start opens the chapter pages (the game freezes)
            yield return null;
            while (GameStateManager.Instance != null && !GameStateManager.Instance.IsPlaying) yield return null;
            levelIntro.enabled = true;   // "Bacağım yine sızlıyor..."
        }

        void ShowHud(bool visible)
        {
            foreach (GameObject part in hiddenHud) part.SetActive(visible);
        }
    }
}
