using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Hopeless.EditorTools
{
    /// <summary>Small helpers shared by the builders.</summary>
    public static class EditorUtil
    {
        public const string Root = "Assets/_Project";
        public const string Generated = Root + "/Generated";

        /// <summary>
        /// Sets a (usually private [SerializeField]) field by name, searching base classes too.
        /// Builders use this to wire references exactly like dragging them in the Inspector.
        /// </summary>
        public static void Set(Object target, string fieldName, object value)
        {
            Type type = target.GetType();
            FieldInfo field = null;
            while (type != null && field == null)
            {
                field = type.GetField(fieldName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                type = type.BaseType;
            }
            if (field == null)
                throw new ArgumentException($"Field '{fieldName}' not found on {target.GetType().Name}");

            field.SetValue(target, value);
            EditorUtility.SetDirty(target);
            if (PrefabUtility.IsPartOfPrefabInstance(target))
                PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }

        public static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            if (!string.IsNullOrEmpty(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
        }

        /// <summary>Creates (or replaces) a ScriptableObject/asset at path.</summary>
        public static T SaveAsset<T>(T asset, string path) where T : Object
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.DeleteAsset(path);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static GameObject SavePrefab(GameObject go, string path)
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
            Object.DestroyImmediate(go);
            return prefab;
        }

        public static GameObject Spawn(GameObject prefab, Vector3 position, Transform parent = null)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            return go;
        }

        public static GameObject Child(GameObject parent, string name, Vector3 localPosition = default)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent.transform, false);
            go.transform.localPosition = localPosition;
            go.layer = parent.layer;
            return go;
        }

        public static int Layer(string name)
        {
            int layer = LayerMask.NameToLayer(name);
            if (layer < 0) throw new InvalidOperationException($"Layer '{name}' is missing. Run project setup first.");
            return layer;
        }

        public static LayerMask Mask(params string[] layers) => LayerMask.GetMask(layers);

        public static AnimationCurve Curve(params float[] xy)
        {
            var keys = new Keyframe[xy.Length / 2];
            for (int i = 0; i < keys.Length; i++) keys[i] = new Keyframe(xy[i * 2], xy[i * 2 + 1]);
            var curve = new AnimationCurve(keys);
            for (int i = 0; i < keys.Length; i++) curve.SmoothTangents(i, 0f);
            return curve;
        }

        public static Gradient Gradient(params (float time, Color color)[] stops)
        {
            var g = new Gradient();
            var colors = new GradientColorKey[stops.Length];
            var alphas = new GradientAlphaKey[stops.Length];
            for (int i = 0; i < stops.Length; i++)
            {
                colors[i] = new GradientColorKey(stops[i].color, stops[i].time);
                alphas[i] = new GradientAlphaKey(stops[i].color.a, stops[i].time);
            }
            g.SetKeys(colors, alphas);
            return g;
        }
    }
}
