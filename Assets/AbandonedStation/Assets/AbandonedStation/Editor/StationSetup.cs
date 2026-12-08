using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AbandonedStation.EditorTools
{
    /// Creates Assets/Scenes/AbandonedStation.unity the first time the scripts import,
    /// and adds a menu item to rebuild it: Tools > Abandoned Station > Create And Open Scene
    public static class StationSetup
    {
        const string ScenePath = "Assets/Scenes/AbandonedStation.unity";

        [MenuItem("Tools/Abandoned Station/Create And Open Scene")]
        public static void CreateScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var go = new GameObject("AbandonedStation");
            go.AddComponent<StationBootstrap>();
            EditorSceneManager.SaveScene(scene, ScenePath);

            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath)) list.Add(new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();

            AssetDatabase.Refresh();
            Debug.Log("Abandoned Station scene created at " + ScenePath + ". Press Play!");
        }

        [InitializeOnLoadMethod]
        static void AutoSetup()
        {
            EditorApplication.delayCall += () =>
            {
                if (EditorApplication.isPlayingOrWillChangePlaymode) return;
                if (File.Exists(ScenePath)) return;
                if (SessionState.GetBool("AbandonedStationAutoSetup", false)) return;
                SessionState.SetBool("AbandonedStationAutoSetup", true);
                CreateScene();
            };
        }
    }
}
