using UnityEngine;

namespace Hopeless.UI
{
    /// <summary>Where a point of the world is on a canvas. Shared by everything on the HUD that floats over the world.</summary>
    public static class CanvasSpace
    {
        /// <summary>The anchored position inside 'parent' (for children anchored to its middle).</summary>
        public static Vector2 FromWorld(Camera worldCamera, RectTransform parent, Vector3 world)
        {
            Vector2 screen = worldCamera.WorldToScreenPoint(world);
            Canvas canvas = parent.GetComponentInParent<Canvas>().rootCanvas;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screen, uiCamera, out Vector2 local);
            return local;
        }
    }
}
