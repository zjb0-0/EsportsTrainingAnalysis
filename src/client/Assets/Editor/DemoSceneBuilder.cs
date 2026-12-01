using System.IO;
using EsportsTraining.Client.Training.FixedTarget;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace EsportsTraining.Client.EditorTools
{
    /// <summary>
    /// 演示场景生成工具：在编辑器菜单「Tools / 生成固定靶演示场景」中一键创建最小可运行场景，
    /// 挂载 <see cref="FixedTargetDemoController"/>，保存到 Assets/Scenes 并打开。
    /// </summary>
    public static class DemoSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/FixedTargetDemo.unity";

        [MenuItem("Tools/生成固定靶演示场景")]
        public static void BuildDemoScene()
        {
            Directory.CreateDirectory("Assets/Scenes");

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var controllerGo = new GameObject("DemoController");
            controllerGo.AddComponent<FixedTargetDemoController>();

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.Refresh();
            EditorSceneManager.OpenScene(ScenePath);

            Debug.Log($"[DemoSceneBuilder] 演示场景已生成并打开：{ScenePath}");
        }
    }
}
