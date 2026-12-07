#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.AI;
using NeonStrike.Player;
using NeonStrike.Enemies;
using NeonStrike.World;
using NeonStrike.Systems;

namespace NeonStrike.Editor
{
    public static class NeonStrikeSceneBuilder
    {
        [MenuItem("Tools/NEON STRIKE/Generate Prototype Scenes")]
        public static void Generate()
        {
            EnsureFolder("Assets/Scenes");
            BuildLevel(1, "Level1", 5, 3, new Color(0.04f, 0.45f, 0.65f));
            BuildLevel(2, "Level2", 8, 5, new Color(0.45f, 0.16f, 0.65f));
            BuildLevel(3, "Level3", 10, 7, new Color(0.65f, 0.18f, 0.12f));
            AssetDatabase.SaveAssets();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Level1.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Level2.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Level3.unity", true)
            };
            EditorUtility.DisplayDialog("NEON STRIKE", "Prototype scenes created. Bake a NavMesh for each level before testing enemy pathfinding.", "OK");
        }

        private static void BuildLevel(int number, string sceneName, int cores, int enemies, Color tint)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = tint * 0.55f;
            GameObject light = new GameObject("Key Light");
            Light l = light.AddComponent<Light>(); l.type = LightType.Directional; l.intensity = 1.25f;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Arena Floor - Bake NavMesh";
            floor.transform.position = new Vector3(0, -0.5f, 0);
            floor.transform.localScale = new Vector3(32, 1, 32);
            floor.isStatic = true;
            SetColor(floor, new Color(0.07f, 0.09f, 0.14f));

            CreateWall(new Vector3(0, 1, 16), new Vector3(32, 3, 1));
            CreateWall(new Vector3(0, 1, -16), new Vector3(32, 3, 1));
            CreateWall(new Vector3(16, 1, 0), new Vector3(1, 3, 32));
            CreateWall(new Vector3(-16, 1, 0), new Vector3(1, 3, 32));

            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            player.transform.position = new Vector3(0, 1, -11);
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            player.AddComponent<CharacterController>();
            player.AddComponent<PlayerHealth>();
            player.AddComponent<PlayerController>();
            player.AddComponent<PlayerCombat>();
            SetColor(player, new Color(0.1f, 0.85f, 1f));

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            Camera cam = cameraObject.AddComponent<Camera>();
            cam.fieldOfView = 65;
            cameraObject.AddComponent<AudioListener>();
            ThirdPersonCamera follow = cameraObject.AddComponent<ThirdPersonCamera>();
            follow.SetTarget(player.transform);
            cameraObject.transform.position = new Vector3(0, 4, -17);

            GameObject gm = new GameObject("GameManager");
            gm.AddComponent<GameManager>();

            for (int i = 0; i < cores; i++)
            {
                float angle = i * Mathf.PI * 2f / cores;
                Vector3 pos = new Vector3(Mathf.Cos(angle) * 8f, 0.8f, Mathf.Sin(angle) * 8f);
                GameObject core = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                core.name = "Energy Core";
                core.transform.position = pos;
                core.transform.localScale = Vector3.one * 0.65f;
                Collider col = core.GetComponent<Collider>(); col.isTrigger = true;
                Rigidbody rb = core.AddComponent<Rigidbody>(); rb.isKinematic = true;
                core.AddComponent<Collectible>();
                SetColor(core, new Color(0.1f, 1f, 0.8f));
            }

            for (int i = 0; i < enemies; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-10, 10), 1f, Random.Range(-5, 11));
                GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = "Arena Drone";
                enemy.transform.position = pos;
                enemy.AddComponent<NavMeshAgent>();
                enemy.AddComponent<PlayerHealth>();
                enemy.AddComponent<EnemyAI>();
                SetColor(enemy, new Color(1f, 0.25f, 0.2f));
            }

            if (number == 3)
            {
                GameObject boss = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                boss.name = "OVERLORD - Final Boss";
                boss.transform.position = new Vector3(0, 1.2f, 7);
                boss.transform.localScale = new Vector3(2.2f, 2.4f, 2.2f);
                boss.AddComponent<NavMeshAgent>();
                boss.AddComponent<PlayerHealth>();
                boss.AddComponent<EnemyAI>();
                boss.AddComponent<NeonStrike.Enemies.ArenaBoss>();
                SetColor(boss, new Color(0.95f, 0.08f, 0.35f));
            }

            GameObject exit = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            exit.name = "Level Exit";
            exit.transform.position = new Vector3(0, 0.25f, 13);
            exit.transform.localScale = new Vector3(2, 0.25f, 2);
            exit.GetComponent<Collider>().isTrigger = true;
            Rigidbody exitRb = exit.AddComponent<Rigidbody>(); exitRb.isKinematic = true;
            LevelExit levelExit = exit.AddComponent<LevelExit>();
            var exitSerialized = new SerializedObject(levelExit);
            exitSerialized.FindProperty("requiredCores").intValue = cores;
            exitSerialized.FindProperty("nextScene").stringValue = number < 3 ? $"Level{number + 1}" : "";
            exitSerialized.ApplyModifiedPropertiesWithoutUndo();
            SetColor(exit, new Color(0.9f, 0.65f, 0.1f));

            GameObject checkpoint = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            checkpoint.name = "Checkpoint";
            checkpoint.transform.position = new Vector3(0, 0.2f, -2);
            checkpoint.transform.localScale = new Vector3(1.5f, 0.2f, 1.5f);
            checkpoint.GetComponent<Collider>().isTrigger = true;
            Rigidbody cpRb = checkpoint.AddComponent<Rigidbody>(); cpRb.isKinematic = true;
            checkpoint.AddComponent<Checkpoint>();
            SetColor(checkpoint, new Color(0.2f, 0.5f, 1f));

            CreateBasicHUD();
            EditorSceneManager.SaveScene(scene, $"Assets/Scenes/{sceneName}.unity");
        }

        private static void CreateWall(Vector3 pos, Vector3 scale)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Arena Boundary";
            wall.transform.position = pos; wall.transform.localScale = scale; wall.isStatic = true;
            SetColor(wall, new Color(0.12f, 0.16f, 0.24f));
        }

        private static void CreateBasicHUD()
        {
            GameObject canvasObj = new GameObject("HUD Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            AddLabel(canvasObj.transform, "NEON STRIKE", new Vector2(0, 1), new Vector2(20, -25), 28);
            AddLabel(canvasObj.transform, "WASD Move  |  Mouse Look  |  LMB Attack  |  SHIFT Dash  |  ESC Pause", new Vector2(0, 1), new Vector2(20, -65), 16);
        }

        private static void AddLabel(Transform parent, string text, Vector2 anchor, Vector2 pos, int size)
        {
            GameObject go = new GameObject("HUD Label");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = pos;
            rect.sizeDelta = new Vector2(900, 50);
            var label = go.AddComponent<UnityEngine.UI.Text>();
            label.text = text; label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = size; label.color = Color.white; label.alignment = TextAnchor.MiddleLeft;
        }

        private static void SetColor(GameObject go, Color color)
        {
            Renderer r = go.GetComponent<Renderer>();
            if (r && r.sharedMaterial)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                if (shader == null) return;
                Material m = new Material(shader);
                m.color = color; r.sharedMaterial = m;
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = System.IO.Path.GetDirectoryName(path).Replace("\\", "/");
            string name = System.IO.Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
#endif
