using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Hopeless.EditorTools
{
    /// <summary>
    /// One menu item that builds the whole game: project settings, art, audio, configs, prefabs and scenes.
    /// Safe to run again: generated files are replaced, but configs in Assets/_Project/Data keep your tuning.
    /// </summary>
    public static class HopelessMenu
    {
        [MenuItem("Hopeless/Oyunu Kur (Build Everything)", priority = 0)]
        public static void BuildEverything()
        {
            if (!EditorUtility.DisplayDialog("Sabah Olacak - Kurulum",
                    "Katmanlar, görseller, sesler, prefab'lar ve 3 sahne (MainMenu, Level1_Ev, Level2_Sokak) oluşturulacak.\n\n" +
                    "Daha önce üretilmiş dosyalar ve bu sahneler yeniden yazılır. Devam edilsin mi?",
                    "Kur", "İptal"))
                return;

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Build();
            EditorUtility.DisplayDialog("Sabah Olacak", "Kurulum tamamlandı. MainMenu sahnesi açık: Play'e basarak oynayabilirsin.", "Tamam");
        }

        /// <summary>The actual work, without any dialogs (can also run from the command line).</summary>
        public static void Build()
        {
            try
            {
                Step("Proje ayarları", 0.05f);
                ProjectConfigurator.Configure();

                var assets = new GameAssets();
                Step("Görseller çiziliyor", 0.15f);
                assets.Sprites = ArtGenerator.GenerateAll();
                Step("Sesler sentezleniyor", 0.35f);
                assets.Clips = SoundGenerator.GenerateAll();
                Step("Ayar dosyaları, tile'lar, animasyon", 0.5f);
                AssetFactory.CreateAll(assets);
                Step("Prefab'lar", 0.6f);
                PrefabFactory.CreateAll(assets);
                AssetDatabase.SaveAssets();

                var scenes = new List<string>();
                Step("Ana menü sahnesi", 0.7f);
                scenes.Add(SceneFactory.BuildMainMenu(assets));
                Step("Bölüm 1: Ev", 0.8f);
                scenes.Add(SceneFactory.BuildLevel(assets, LevelDefinitions.Home()));
                Step("Bölüm 2: Sokak", 0.9f);
                scenes.Add(SceneFactory.BuildLevel(assets, LevelDefinitions.Street()));

                var buildScenes = new List<EditorBuildSettingsScene>();
                foreach (string s in scenes) buildScenes.Add(new EditorBuildSettingsScene(s, true));
                EditorBuildSettings.scenes = buildScenes.ToArray();

                AssetDatabase.SaveAssets();
                EditorSceneManager.OpenScene(scenes[0]);
                Debug.Log("[Hopeless] Kurulum tamam. MainMenu sahnesinde Play'e bas.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("Hopeless/Haritaları Konsola Yaz", priority = 20)]
        public static void PrintMaps()
        {
            Debug.Log(LevelDefinitions.Home().Map.ToAscii());
            Debug.Log(LevelDefinitions.Street().Map.ToAscii());
        }

        static void Step(string label, float progress) => EditorUtility.DisplayProgressBar("Sabah Olacak - Kurulum", label, progress);
    }
}
