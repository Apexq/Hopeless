using Hopeless.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// The despair wave in words, at the top of the screen: it is coming (with a bar that runs out),
    /// you are inside it, or the light protects you.
    /// </summary>
    public class WaveWarningUI : MonoBehaviour
    {
        [SerializeField] DespairWave wave;
        [SerializeField] CanvasGroup group;
        [SerializeField] Text title;
        [SerializeField] Text what;
        [SerializeField] Image bar;
        [SerializeField] Color danger = new Color(1f, 0.25f, 0.28f);
        [SerializeField] Color safe = new Color(1f, 0.84f, 0.45f);

        void OnEnable() => group.alpha = 0f;

        void Update()
        {
            bool visible = wave.Phase != WavePhase.Calm;
            if (!visible && group.alpha <= 0f) return;
            group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, 5f * Time.unscaledDeltaTime);
            if (!visible) return;

            bool sheltered = wave.IsSheltered, coming = wave.Phase == WavePhase.Warning;
            if (sheltered)
            {
                title.text = coming ? "DALGA GELİYOR - IŞIKTASIN" : "IŞIK SENİ KORUYOR";
                what.text = "Lambanın yanından ayrılma, geçmesini bekle.";
            }
            else
            {
                title.text = coming ? "UMUTSUZLUK DALGASI GELİYOR!" : "DALGANIN İÇİNDESİN!";
                what.text = "Yanan bir lambanın ışığına sığın!";
            }

            Color color = sheltered ? safe : danger;
            title.color = bar.color = color;
            bar.fillAmount = 1f - wave.PhaseProgress;
            title.transform.localScale = Vector3.one * (sheltered ? 1f : 1f + 0.04f * Mathf.Sin(Time.time * 10f));
        }
    }
}
