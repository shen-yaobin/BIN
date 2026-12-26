using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BeanGuard.Editor
{
    public static class CreateBattle
    {
        [MenuItem("Tools/Bean Guard/Create Battle Scene")]
        public static void Create()
        {
            const string path = "Assets/BeanGuard/BeanGuard.fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new FileNotFoundException(path);
            if (importer.animationType != ModelImporterAnimationType.Generic ||
                !importer.importAnimation || importer.optimizeGameObjects)
            {
                importer.animationType = ModelImporterAnimationType.Generic;
                importer.importAnimation = true;
                importer.optimizeGameObjects = false;
                importer.SaveAndReimport();
            }

            var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                .Where(c => !c.name.StartsWith("__preview__"))
                .ToDictionary(c => c.name.Split('|').Last());
            var ordered = Enum.GetNames(typeof(Motion)).Select(name => clips[name]).ToArray();
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var demo = new GameObject("Bean Guard").AddComponent<BattleDemo>();
            demo.Model = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            demo.Clips = ordered;

            var camera = new GameObject("Main Camera").AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 6, -9);
            camera.transform.LookAt(new Vector3(0, 0.65f, 0));
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.7f, 0.83f, 0.88f);
            demo.View = camera;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.transform.rotation = Quaternion.Euler(52, -34, 0);
            sun.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.65f, 0.65f, 0.65f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Training Ground";
            ground.transform.position = new Vector3(0, -0.15f, 0);
            ground.transform.localScale = new Vector3(10, 0.3f, 7);
            demo.Ground = ground.GetComponent<Renderer>();
            EditorSceneManager.MarkSceneDirty(scene);
            SceneView.lastActiveSceneView?.FrameSelected();
        }
    }
}
