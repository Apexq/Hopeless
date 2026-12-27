using System.Collections.Generic;
using UnityEngine;

namespace Hopeless.World
{
    /// <summary>
    /// The ring of shadows at the end of the nightmare. They keep their place around Alihan and only close the
    /// distance, so there is no escape. Pictures only: they have no AI and can not touch him.
    /// </summary>
    public class NightmareShadows : MonoBehaviour
    {
        [SerializeField] int count = 10;
        [SerializeField] Sprite[] frames;
        [SerializeField] Sprite eyesSprite;
        [SerializeField] Material litMaterial;
        [SerializeField] Material unlitMaterial;

        class Shadow
        {
            public SpriteRenderer Body;
            public Vector2 Offset;   // its place in the ring
            public float Wobble;     // so they do not all move the same way
        }

        readonly List<Shadow> shadows = new List<Shadow>();

        public void Spawn()
        {
            int topLayer = SortingLayer.layers[SortingLayer.layers.Length - 1].id;
            for (int i = 0; i < count; i++)
            {
                SpriteRenderer body = NewSprite("Nightmare Shadow " + i, transform, frames[i % frames.Length], litMaterial);
                body.transform.localScale = Vector3.one * Random.Range(1f, 1.5f);

                // The eyes are drawn above the darkness: you see them long before the bodies.
                SpriteRenderer eyes = NewSprite("Eyes", body.transform, eyesSprite, unlitMaterial);
                eyes.sortingLayerID = topLayer;
                eyes.sortingOrder = 1001;

                float angle = (i / (float)count + Random.Range(-0.03f, 0.03f)) * Mathf.PI * 2f;
                shadows.Add(new Shadow
                {
                    Body = body,
                    Offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(6.5f, 8.5f),
                    Wobble = Random.Range(0f, 10f),
                });
            }
        }

        /// <summary>One frame: k = 0 is the full ring, k = 1 is right on top of him.</summary>
        public void CloseIn(Vector2 center, float time, float k)
        {
            float closing = Mathf.Pow(1f - k, 1.3f);
            foreach (Shadow s in shadows)
            {
                Vector2 wobble = new Vector2(Mathf.Sin(time * 2.3f + s.Wobble), Mathf.Cos(time * 1.9f + s.Wobble)) * 0.25f;
                s.Body.transform.position = center + s.Offset * closing + wobble;
                s.Body.sprite = frames[(int)(time * 8f + s.Wobble) % frames.Length];
            }
        }

        public void Clear()
        {
            foreach (Shadow s in shadows) Destroy(s.Body.gameObject);
            shadows.Clear();
        }

        static SpriteRenderer NewSprite(string name, Transform parent, Sprite sprite, Material material)
        {
            var renderer = new GameObject(name).AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            renderer.sprite = sprite;
            renderer.sharedMaterial = material;
            return renderer;
        }
    }
}
