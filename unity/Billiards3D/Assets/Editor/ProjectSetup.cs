using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class ProjectSetup
{
    [MenuItem("Billiards/Setup Project")]
    public static void SetupProject()
    {
        CreateConfigs();
        CreateChallenges();
        CreateScene();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    private static void CreateConfigs()
    {
        EnsureFolder("Assets/Configs");

        CreateAssetIfMissing<TableConfig>("Assets/Configs/TableConfig.asset");
        CreateAssetIfMissing<PhysicsTuningConfig>("Assets/Configs/PhysicsTuningConfig.asset");
        CreateAssetIfMissing<RulesConfig>("Assets/Configs/RulesConfig.asset");
    }

    private static void CreateChallenges()
    {
        EnsureFolder("Assets/Challenges");
        EnsureFolder("Assets/Challenges/Tier1");
        EnsureFolder("Assets/Challenges/Tier2");
        EnsureFolder("Assets/Challenges/Tier3");

        var count = 20;
        for (var i = 1; i <= count; i++)
        {
            var tier = i <= 7 ? "Tier1" : (i <= 14 ? "Tier2" : "Tier3");
            var path = $"Assets/Challenges/{tier}/Challenge_{i:00}.asset";
            if (File.Exists(path))
            {
                continue;
            }

            var def = ScriptableObject.CreateInstance<ChallengeDefinition>();
            def.ChallengeId = $"challenge_{i:00}";
            def.ParStrokes = Mathf.Clamp(3 + (i / 5), 3, 6);
            def.ObjectiveType = ChallengeObjectiveType.SinkTarget;
            def.TargetBallNumber = 1;
            def.CueBallPosition = new Vector3(0f, 0.0285f, -0.5f);
            def.BallPositions = new[]
            {
                new Vector3(0f, 0.0285f, 0.5f)
            };

            AssetDatabase.CreateAsset(def, path);
        }
    }

    private static void CreateScene()
    {
        EnsureFolder("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var gameRoot = new GameObject("GameRoot");

        var table = GameObject.CreatePrimitive(PrimitiveType.Plane);
        table.name = "Table";
        table.transform.localScale = new Vector3(2.5f, 1f, 1.25f);
        table.transform.SetParent(gameRoot.transform, false);

        var cueBall = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cueBall.name = "CueBall";
        cueBall.transform.position = new Vector3(0f, 0.0285f, -0.5f);
        cueBall.transform.localScale = Vector3.one * 0.057f;
        cueBall.AddComponent<Rigidbody>();
        cueBall.AddComponent<Ball>();
        cueBall.transform.SetParent(gameRoot.transform, false);

        var targetBall = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        targetBall.name = "Ball_1";
        targetBall.transform.position = new Vector3(0f, 0.0285f, 0.5f);
        targetBall.transform.localScale = Vector3.one * 0.057f;
        targetBall.AddComponent<Rigidbody>();
        targetBall.AddComponent<Ball>();
        targetBall.transform.SetParent(gameRoot.transform, false);

        var gameplay = new GameObject("Gameplay");
        gameplay.transform.SetParent(gameRoot.transform, false);

        var shot = gameplay.AddComponent<ShotController>();
        shot.CueBall = cueBall.GetComponent<Rigidbody>();

        var rulesConfig = AssetDatabase.LoadAssetAtPath<RulesConfig>("Assets/Configs/RulesConfig.asset");
        var turnManager = gameplay.AddComponent<TurnManager>();
        turnManager.RulesConfig = rulesConfig;

        var tuningConfig = AssetDatabase.LoadAssetAtPath<PhysicsTuningConfig>("Assets/Configs/PhysicsTuningConfig.asset");
        var tuning = gameplay.AddComponent<PhysicsTuning>();
        tuning.Config = tuningConfig;

        var hud = new GameObject("Hud");
        hud.transform.SetParent(gameRoot.transform, false);
        hud.AddComponent<HudController>();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/BilliardsMain.unity");
    }

    private static void CreateAssetIfMissing<T>(string path) where T : ScriptableObject
    {
        if (File.Exists(path))
        {
            return;
        }

        var asset = ScriptableObject.CreateInstance<T>();
        AssetDatabase.CreateAsset(asset, path);
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        var parent = Path.GetDirectoryName(path);
        var name = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
        {
            EnsureFolder(parent);
        }

        AssetDatabase.CreateFolder(parent ?? "Assets", name);
    }
}
