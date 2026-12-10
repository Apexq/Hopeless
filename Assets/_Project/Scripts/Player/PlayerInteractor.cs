using System;
using Hopeless.Core;
using UnityEngine;

namespace Hopeless.Player
{
    /// <summary>
    /// Finds the closest usable IInteractable around the player and uses it on Interact.
    /// Raises OnFocusChanged so the prompt UI can show "[E] Lambayı yak".
    /// </summary>
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] PlayerInputReader input;
        [SerializeField] float radius = 1.1f;
        [SerializeField] LayerMask interactableMask;
        [SerializeField] float scanInterval = 0.1f;

        readonly Collider2D[] hits = new Collider2D[8];
        float nextScan;
        string lastPrompt;

        public IInteractable Focus { get; private set; }

        /// <summary>(interactable or null) - fires when the focus or its prompt changes.</summary>
        public event Action<IInteractable> OnFocusChanged;

        void OnEnable() { if (input != null) input.InteractPressed += Use; }
        void OnDisable() { if (input != null) input.InteractPressed -= Use; }

        void Update()
        {
            if (Time.time < nextScan) return;
            nextScan = Time.time + scanInterval;

            IInteractable best = FindClosest();
            string prompt = best != null ? best.Prompt : null;
            if (best == Focus && prompt == lastPrompt) return;

            Focus = best;
            lastPrompt = prompt;
            OnFocusChanged?.Invoke(Focus);
        }

        IInteractable FindClosest()
        {
            ContactFilter2D filter = new ContactFilter2D { useLayerMask = true, layerMask = interactableMask, useTriggers = true };
            int count = Physics2D.OverlapCircle(transform.position, radius, filter, hits);

            IInteractable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = hits[i].GetComponentInParent<IInteractable>();
                if (candidate == null || !candidate.CanInteract) continue;

                float d = ((Vector2)candidate.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (d < bestDistance) { bestDistance = d; best = candidate; }
            }
            return best;
        }

        void Use()
        {
            if (Focus == null || !Focus.CanInteract) return;
            Focus.Interact(gameObject);
            nextScan = 0f; // refresh the prompt right away
        }
    }
}
