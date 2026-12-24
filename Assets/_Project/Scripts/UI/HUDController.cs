using System.Collections;
using Hopeless.Hope;
using Hopeless.Player;
using Hopeless.World;
using UnityEngine;
using UnityEngine.UI;

namespace Hopeless.UI
{
    /// <summary>
    /// In-game HUD. Everything is updated from events (hope changed, memory collected, minute passed),
    /// never by polling every frame.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Sources")]
        [SerializeField] HopeSystem hope;
        [SerializeField] CollectionTracker collection;
        [SerializeField] LevelClock clock;
        [SerializeField] PlayerFlare flare;
        [SerializeField] PlayerAttack attack;
        [SerializeField] PlayerMotor motor;
        [SerializeField] PlayerStatusEffects status;
        [SerializeField] CheckpointTracker checkpoints;

        [Header("Widgets")]
        [SerializeField] Image hopeFill;
        [SerializeField] Text hopeLabel;
        [SerializeField] Text memoriesText;
        [SerializeField] Text clockText;
        [SerializeField] Image flareCooldownFill;
        [SerializeField] Image dashCooldownFill;
        [SerializeField] Image attackCooldownFill;
        [SerializeField] Color dashReadyColor = new Color(0.55f, 0.8f, 1f);
        [SerializeField] Color dashWaitColor = new Color(0.35f, 0.4f, 0.5f);
        [SerializeField] GameObject heavyIndicator;
        [SerializeField] Text toastText;

        [Header("Colours")]
        [SerializeField] Color hopefulColor = new Color(1f, 0.84f, 0.45f);
        [SerializeField] Color tiredColor = new Color(0.8f, 0.75f, 0.65f);
        [SerializeField] Color heavyColor = new Color(0.45f, 0.45f, 0.55f);

        Coroutine toastRoutine;

        void OnEnable()
        {
            if (hope != null) { hope.OnHopeChanged += UpdateHope; hope.OnTierChanged += UpdateTier; }
            if (collection != null) collection.OnMemoriesChanged += UpdateMemories;
            if (clock != null) clock.OnMinuteChanged += UpdateClock;
            if (flare != null) flare.OnFlare += StartFlareCooldown;
            if (attack != null) attack.OnAttack += StartAttackCooldown;
            if (motor != null) motor.OnDashStarted += StartDashCooldown;
            if (status != null) status.OnHeavyChanged += UpdateHeavy;
            if (checkpoints != null) checkpoints.OnCheckpointReached += ShowCheckpointToast;
            Refresh();
        }

        void OnDisable()
        {
            if (hope != null) { hope.OnHopeChanged -= UpdateHope; hope.OnTierChanged -= UpdateTier; }
            if (collection != null) collection.OnMemoriesChanged -= UpdateMemories;
            if (clock != null) clock.OnMinuteChanged -= UpdateClock;
            if (flare != null) flare.OnFlare -= StartFlareCooldown;
            if (attack != null) attack.OnAttack -= StartAttackCooldown;
            if (motor != null) motor.OnDashStarted -= StartDashCooldown;
            if (status != null) status.OnHeavyChanged -= UpdateHeavy;
            if (checkpoints != null) checkpoints.OnCheckpointReached -= ShowCheckpointToast;
            if (toastText != null) toastText.text = ""; // its coroutine stops with the HUD
        }

        void Start()
        {
            Refresh();
            if (toastText != null) toastText.text = "";
        }

        /// <summary>The HUD is hidden on menu screens and misses events meanwhile, so read everything once when it returns.</summary>
        void Refresh()
        {
            if (hope != null) { UpdateHope(hope.Normalized); UpdateTier(hope.Tier); }
            if (collection != null) UpdateMemories(collection.Memories, collection.TotalMemories);
            UpdateHeavy(status != null && status.IsHeavy);
            if (flare != null) StartFlareCooldown();
            if (motor != null) StartDashCooldown(Vector2.zero);
            if (attack != null) StartAttackCooldown(Vector2.zero, 0);
        }

        void UpdateHope(float normalized)
        {
            if (hopeFill != null) hopeFill.fillAmount = normalized;
        }

        void UpdateTier(HopeTier tier)
        {
            Color c = tier == HopeTier.Hopeful ? hopefulColor : tier == HopeTier.Tired ? tiredColor : heavyColor;
            if (hopeFill != null) hopeFill.color = c;
            if (hopeLabel != null)
                hopeLabel.text = tier == HopeTier.Hopeful ? "ALİHAN - umutlu" : tier == HopeTier.Tired ? "ALİHAN - yorgun" : "ALİHAN - ağır";
        }

        void UpdateMemories(int have, int total)
        {
            if (memoriesText != null) memoriesText.text = total > 0 ? $"Anılar  {have}/{total}" : "";
        }

        void UpdateClock(int minutes)
        {
            if (clockText != null) clockText.text = LevelClock.Format(minutes);
        }

        void UpdateHeavy(bool heavy)
        {
            if (heavyIndicator != null) heavyIndicator.SetActive(heavy);
        }

        void StartDashCooldown(Vector2 _) => StartCoroutine(DashCooldownRoutine());

        /// <summary>The dash circle empties when you dash and fills up again; it lights up when ready.</summary>
        IEnumerator DashCooldownRoutine()
        {
            if (dashCooldownFill == null) yield break;
            yield return null;   // the dash has just started this frame
            while (motor.DashCooldownProgress < 1f)
            {
                dashCooldownFill.fillAmount = motor.DashCooldownProgress;
                dashCooldownFill.color = dashWaitColor;
                yield return null;
            }
            dashCooldownFill.fillAmount = 1f;
            dashCooldownFill.color = dashReadyColor;
        }

        void StartFlareCooldown() => StartCoroutine(FlareCooldownRoutine());

        IEnumerator FlareCooldownRoutine()
        {
            while (flare.CooldownProgress < 1f)
            {
                if (flareCooldownFill != null) flareCooldownFill.fillAmount = flare.CooldownProgress;
                yield return null;
            }
            if (flareCooldownFill != null) flareCooldownFill.fillAmount = 1f;
        }

        void StartAttackCooldown(Vector2 direction, int hits) => StartCoroutine(AttackCooldownRoutine());

        IEnumerator AttackCooldownRoutine()
        {
            if (attackCooldownFill == null) yield break;
            while (attack.CooldownProgress < 1f)
            {
                attackCooldownFill.fillAmount = attack.CooldownProgress;
                yield return null;
            }
            attackCooldownFill.fillAmount = 1f;
        }

        void ShowCheckpointToast() => ShowToast("Lamba yandı - burası güvenli. Burada nefes alabilirsin.");

        void ShowToast(string message)
        {
            if (toastText == null) return;
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(Toast(message));
        }

        IEnumerator Toast(string message)
        {
            toastText.text = message;
            yield return new WaitForSeconds(3f);
            toastText.text = "";
        }
    }
}
