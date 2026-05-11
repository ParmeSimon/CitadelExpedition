using UnityEngine;
using CitadelExpedition.Core;
using CitadelExpedition.Gameplay;
using CitadelExpedition.Gameplay.Upgrades;
using CitadelExpedition.UI;

namespace CitadelExpedition
{
    /// Single entry point: drop this on an empty GameObject in any scene and press Play.
    [DefaultExecutionOrder(-1000)]
    public class Bootstrap : MonoBehaviour
    {
        static readonly Color BG          = new Color(0.02f, 0.03f, 0.08f);
        static readonly Color GROUND      = new Color(0.05f, 0.07f, 0.15f);
        static readonly Color CITY_CYAN   = new Color(0.2f, 1f, 1f);
        static readonly Color MIRADOR_PINK= new Color(1f, 0.25f, 0.85f);
        static readonly Color ENEMY_ORANGE= new Color(1f, 0.5f, 0.1f);
        static readonly Color SHOT_WHITE  = new Color(0.9f, 1f, 1f);

        void Awake()
        {
            GameEvents.ResetAll();
            BuildingRegistry.Reset();

            BuildEventSystem();
            BuildCamera();
            BuildLighting();
            BuildGround();
            BuildCity();
            BuildMirador(out var projectilePrefab);
            BuildEnemyPrefabAndSpawner(projectilePrefab);
            BuildManagerAndHUD();
        }

        void BuildEventSystem()
        {
            if (FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() != null) return;

            var go = new GameObject("EventSystem");
            go.AddComponent<UnityEngine.EventSystems.EventSystem>();
            go.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        void BuildCamera()
        {
            var existing = Camera.main;
            if (existing != null) Destroy(existing.gameObject);
            var go = new GameObject("MainCamera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BG;
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.1f;
            cam.farClipPlane = 200f;
            go.AddComponent<AudioListener>();
            go.AddComponent<TopDownCamera>();
        }

        void BuildLighting()
        {
            var go = new GameObject("Sun");
            var l = go.AddComponent<Light>();
            l.type = LightType.Directional;
            l.color = new Color(0.7f, 0.85f, 1f);
            l.intensity = 0.6f;
            go.transform.rotation = Quaternion.Euler(55f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.1f, 0.12f, 0.2f);
        }

        void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground";
            ground.transform.localScale = Vector3.one * 6f;
            ApplyNeonMaterial(ground, GROUND, emissionStrength: 0.05f);
            Destroy(ground.GetComponent<MeshCollider>());
        }

        void BuildCity()
        {
            var city = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            city.name = "CenterCity";
            city.transform.position = new Vector3(0f, 0.8f, 0f);
            city.transform.localScale = new Vector3(1.6f, 0.8f, 1.6f);
            ApplyNeonMaterial(city, CITY_CYAN, emissionStrength: 1.8f);
            Destroy(city.GetComponent<CapsuleCollider>());
            city.AddComponent<CenterCity>();
        }

        void BuildMirador(out GameObject projectilePrefab)
        {
            var miradorRoot = new GameObject("Mirador");
            miradorRoot.transform.position = new Vector3(0f, 0f, 2.5f);

            var base_ = GameObject.CreatePrimitive(PrimitiveType.Cube);
            base_.name = "Base";
            base_.transform.SetParent(miradorRoot.transform, false);
            base_.transform.localPosition = new Vector3(0f, 0.4f, 0f);
            base_.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            ApplyNeonMaterial(base_, MIRADOR_PINK, emissionStrength: 1.4f);
            Destroy(base_.GetComponent<BoxCollider>());

            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrel.name = "Barrel";
            barrel.transform.SetParent(miradorRoot.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 0.9f, 0.5f);
            barrel.transform.localScale = new Vector3(0.2f, 0.2f, 1.0f);
            ApplyNeonMaterial(barrel, MIRADOR_PINK, emissionStrength: 2.0f);
            Destroy(barrel.GetComponent<BoxCollider>());

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(miradorRoot.transform, false);
            muzzle.localPosition = new Vector3(0f, 0.9f, 1.1f);

            projectilePrefab = BuildProjectilePrefab();

            var mirador = miradorRoot.AddComponent<Mirador>();
            mirador.SetProjectilePrefab(projectilePrefab);
            mirador.SetMuzzle(muzzle);
        }

        GameObject BuildProjectilePrefab()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "Projectile_Prefab";
            go.transform.localScale = Vector3.one * 0.25f;
            ApplyNeonMaterial(go, SHOT_WHITE, emissionStrength: 3f);
            Destroy(go.GetComponent<SphereCollider>());
            go.AddComponent<Projectile>();
            go.SetActive(false);
            return go;
        }

        void BuildEnemyPrefabAndSpawner(GameObject projectilePrefab)
        {
            var enemyPrefab = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            enemyPrefab.name = "Enemy_Prefab";
            enemyPrefab.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
            ApplyNeonMaterial(enemyPrefab, ENEMY_ORANGE, emissionStrength: 1.6f);
            Destroy(enemyPrefab.GetComponent<CapsuleCollider>());
            enemyPrefab.AddComponent<Enemy>();
            enemyPrefab.SetActive(false);

            var spawnerGO = new GameObject("EnemySpawner");
            var spawner = spawnerGO.AddComponent<EnemySpawner>();
            spawner.SetEnemyPrefab(enemyPrefab);

            // Grunt: équilibré, présent partout
            spawner.AddEnemyType(new EnemyType {
                Name = "Grunt",
                Color = new Color(1f, 0.5f, 0.1f),
                Scale = 1f,
                HPMultiplier = 1f, SpeedMultiplier = 1f, DamageMultiplier = 1f, RewardMultiplier = 1f,
                DebrisDrop = 0,
                MinRound = 1, SpawnWeight = 5f,
            });
            // Runner: rapide et fragile, apparaît round 3+
            spawner.AddEnemyType(new EnemyType {
                Name = "Runner",
                Color = new Color(0.5f, 1f, 0.3f),
                Scale = 0.75f,
                HPMultiplier = 0.55f, SpeedMultiplier = 1.9f, DamageMultiplier = 0.7f, RewardMultiplier = 1f,
                DebrisDrop = 0,
                MinRound = 3, SpawnWeight = 2.5f,
            });
            // Tank: gros HP, lent, gros dégâts, apparaît round 5+
            spawner.AddEnemyType(new EnemyType {
                Name = "Tank",
                Color = new Color(0.8f, 0.3f, 1f),
                Scale = 1.4f,
                HPMultiplier = 2.8f, SpeedMultiplier = 0.55f, DamageMultiplier = 1.6f, RewardMultiplier = 2.2f,
                DebrisDrop = 0,
                MinRound = 5, SpawnWeight = 1.2f,
            });
            // Elite: rare, drop des débris, apparaît round 4+
            spawner.AddEnemyType(new EnemyType {
                Name = "Elite",
                Color = new Color(1f, 0.85f, 0.2f),
                Scale = 1.05f,
                HPMultiplier = 1.6f, SpeedMultiplier = 1.1f, DamageMultiplier = 1.1f, RewardMultiplier = 1.4f,
                DebrisDrop = 1,
                MinRound = 4, SpawnWeight = 0.6f,
            });
        }

        void BuildManagerAndHUD()
        {
            new GameObject("GameManager").AddComponent<GameManager>();
            new GameObject("CitizenManager").AddComponent<CitizenManager>();

            var hudGO = new GameObject("GameHUD");
            var hud = hudGO.AddComponent<GameHUD>();
            hud.Build();

            var buildingHudGO = new GameObject("BuildingHUD");
            var buildingHud = buildingHudGO.AddComponent<BuildingHUD>();
            buildingHud.Build();
        }

        static void ApplyNeonMaterial(GameObject go, Color baseColor, float emissionStrength)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer == null) return;
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var mat = new Material(shader);
            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", baseColor);
            if (mat.HasProperty("_Color"))     mat.SetColor("_Color", baseColor);
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", baseColor * emissionStrength);
            renderer.sharedMaterial = mat;
        }
    }
}
