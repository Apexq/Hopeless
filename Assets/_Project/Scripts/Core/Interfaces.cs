using UnityEngine;

namespace Hopeless.Core
{
    /// <summary>
    /// Anything the player can use with the Interact button (lamps, doors...).
    /// The PlayerInteractor only talks to this interface, so it never needs to know concrete types.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Text shown in the interaction prompt, e.g. "Lambayı yak".</summary>
        string Prompt { get; }

        /// <summary>False when the object can't be used right now (door still locked, lamp already on).</summary>
        bool CanInteract { get; }

        /// <summary>A key moment of the story (Ece's door): its prompt is shown big.</summary>
        bool IsKeyMoment => false;

        Transform transform { get; }

        void Interact(GameObject interactor);
    }

    /// <summary>
    /// Implemented by things that react to the player's light burst (enemies).
    /// </summary>
    public interface IRepellable
    {
        void Repel(Vector2 sourcePosition, float strength);
    }
}
