using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// Project-wide settings the game relies on: physics layers, which layers collide,
    /// and top-down sprite sorting (lower on screen = drawn in front).
    /// </summary>
    public static class ProjectConfigurator
    {
        public static readonly string[] Layers =
        {
            "Walls",        // 6  tilemap walls, bushes - block movement and sight
            "Player",       // 7
            "Enemy",        // 8
            "Interactable", // 9  lamps, doors (the "press E" triggers)
            "Projectile",   // 10
            "Obstacles",    // 11 furniture, glass - block movement but not sight
            "Triggers",     // 12 pickups, pits, hint areas, regen zones
            "Doors"         // 13 door bodies - block movement and sight, but can open
        };

        public static void Configure()
        {
            CreateLayers();
            ConfigureCollisionMatrix();
            ConfigureSorting();
            AssetDatabase.SaveAssets();
        }

        static void CreateLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty layers = tagManager.FindProperty("layers");
            for (int i = 0; i < Layers.Length; i++)
                layers.GetArrayElementAtIndex(6 + i).stringValue = Layers[i];
            tagManager.ApplyModifiedPropertiesWithoutUndo();
        }

        static void ConfigureCollisionMatrix()
        {
            Ignore("Player", "Enemy");          // whispers overlap the player when they latch on
            Ignore("Enemy", "Enemy", false);
            Ignore("Projectile", "Enemy");
            Ignore("Projectile", "Projectile");
            Ignore("Projectile", "Obstacles");  // thoughts fly over furniture
            Ignore("Projectile", "Interactable");
            Ignore("Projectile", "Triggers");
            Ignore("Projectile", "Default");
            Ignore("Triggers", "Enemy");
            Ignore("Triggers", "Triggers");
            Ignore("Interactable", "Enemy");
            Ignore("Interactable", "Interactable");
            Ignore("Interactable", "Triggers");

            // Persist into ProjectSettings/Physics2DSettings.asset.
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/Physics2DSettings.asset")[0]);
            SerializedProperty matrix = settings.FindProperty("m_LayerCollisionMatrix");
            for (int i = 0; i < 32 && i < matrix.arraySize; i++)
            {
                uint mask = 0;
                for (int j = 0; j < 32; j++)
                    if (!Physics2D.GetIgnoreLayerCollision(i, j)) mask |= 1u << j;
                matrix.GetArrayElementAtIndex(i).longValue = mask;
            }
            SerializedProperty gravity = settings.FindProperty("m_Gravity");
            if (gravity != null) gravity.vector2Value = Vector2.zero;
            settings.ApplyModifiedPropertiesWithoutUndo();
        }

        static void Ignore(string a, string b, bool ignore = true)
        {
            Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer(a), LayerMask.NameToLayer(b), ignore);
        }

        static void ConfigureSorting()
        {
            GraphicsSettings.transparencySortMode = TransparencySortMode.CustomAxis;
            GraphicsSettings.transparencySortAxis = new Vector3(0f, 1f, 0f);

            // The URP 2D renderer has its own copy of the setting.
            string[] guids = AssetDatabase.FindAssets("t:Renderer2DData");
            foreach (string guid in guids)
            {
                Object renderer = AssetDatabase.LoadAssetAtPath<Object>(AssetDatabase.GUIDToAssetPath(guid));
                var so = new SerializedObject(renderer);
                SerializedProperty mode = so.FindProperty("m_TransparencySortMode");
                SerializedProperty axis = so.FindProperty("m_TransparencySortAxis");
                if (mode != null) mode.intValue = (int)TransparencySortMode.CustomAxis;
                if (axis != null) axis.vector3Value = new Vector3(0f, 1f, 0f);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(renderer);
            }
        }
    }
}
