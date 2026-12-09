using UnityEngine;
using UnityEngine.Rendering;

namespace Zone762
{
    /// <summary>Builds the first playable greybox arena at runtime.</summary>
    public sealed class Zone762Bootstrap : MonoBehaviour
    {
        private static bool _built;
        private Material _ground;
        private Material _wall;
        private Material _cover;
        private Material _accent;
        private Material _target;
        private Material _weapon;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetBuildState() { _built = false; }

        private void Start()
        {
            if (_built) return;
            _built = true;
            Application.targetFrameRate = Application.isMobilePlatform ? 60 : 144;
            QualitySettings.vSyncCount = 0;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            CreateMaterials();
            BuildArena();
            BuildPlayer();
            BuildTargets();
        }

        private void CreateMaterials()
        {
            _ground = MakeMaterial(new Color(0.16f, 0.19f, 0.19f));
            _wall = MakeMaterial(new Color(0.23f, 0.27f, 0.27f));
            _cover = MakeMaterial(new Color(0.32f, 0.36f, 0.34f));
            _accent = MakeMaterial(new Color(0.88f, 0.48f, 0.12f));
            _target = MakeMaterial(new Color(0.72f, 0.18f, 0.13f));
            _weapon = MakeMaterial(new Color(0.10f, 0.12f, 0.13f));
        }

        private static Material MakeMaterial(Color color)
        {
            Shader shader = GraphicsSettings.currentRenderPipeline != null
                ? Shader.Find("Universal Render Pipeline/Lit")
                : Shader.Find("Standard");
            if (shader == null) shader = Shader.Find("Standard");
            return new Material(shader) { color = color };
        }

        private void BuildArena()
        {
            CreateBlock("Arena floor", new Vector3(0f, -0.25f, 0f), new Vector3(90f, 0.5f, 90f), _ground);
            CreateBlock("North backstop", new Vector3(0f, 2.5f, 44f), new Vector3(90f, 5f, 2f), _wall);
            CreateBlock("South wall", new Vector3(0f, 2.5f, -44f), new Vector3(90f, 5f, 2f), _wall);
            CreateBlock("East wall", new Vector3(44f, 2.5f, 0f), new Vector3(2f, 5f, 90f), _wall);
            CreateBlock("West wall", new Vector3(-44f, 2.5f, 0f), new Vector3(2f, 5f, 90f), _wall);

            CreateContainer("Container A", new Vector3(-13f, 1.5f, 2f), new Vector3(7f, 3f, 18f), _cover);
            CreateContainer("Container B", new Vector3(13f, 1.5f, 10f), new Vector3(7f, 3f, 18f), _cover);
            CreateContainer("Container C", new Vector3(0f, 1.5f, 28f), new Vector3(15f, 3f, 5f), _cover);
            CreateBlock("Mid cover left", new Vector3(-4f, 0.75f, -5f), new Vector3(5f, 1.5f, 2f), _accent);
            CreateBlock("Mid cover right", new Vector3(5f, 0.75f, 11f), new Vector3(5f, 1.5f, 2f), _accent);
            CreateBlock("Low cover 01", new Vector3(-23f, 0.65f, 19f), new Vector3(4f, 1.3f, 3f), _cover);
            CreateBlock("Low cover 02", new Vector3(23f, 0.65f, 19f), new Vector3(4f, 1.3f, 3f), _cover);
            CreateBlock("Low cover 03", new Vector3(-23f, 0.65f, -11f), new Vector3(4f, 1.3f, 3f), _cover);
            CreateBlock("Low cover 04", new Vector3(23f, 0.65f, -11f), new Vector3(4f, 1.3f, 3f), _cover);

            for (int i = -3; i <= 3; i++)
                CreateBlock("Lane marker", new Vector3(i * 5f, 0.012f, 0f), new Vector3(0.08f, 0.02f, 70f), _accent, false);

            GameObject sun = new GameObject("Arena sun");
            Light directional = sun.AddComponent<Light>();
            directional.type = LightType.Directional;
            directional.intensity = 1.15f;
            directional.color = new Color(1f, 0.93f, 0.82f);
            directional.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            RenderSettings.ambientLight = new Color(0.43f, 0.47f, 0.49f);

            GameObject fill = new GameObject("Arena fill light");
            Light fillLight = fill.AddComponent<Light>();
            fillLight.type = LightType.Point;
            fillLight.range = 55f;
            fillLight.intensity = 2.2f;
            fillLight.color = new Color(0.62f, 0.72f, 0.82f);
            fill.transform.position = new Vector3(0f, 18f, 0f);
        }

        private void CreateContainer(string objectName, Vector3 position, Vector3 scale, Material material)
        {
            GameObject container = CreateBlock(objectName, position, scale, material);
            for (float z = -scale.z * 0.42f; z <= scale.z * 0.42f; z += 1.8f)
            {
                GameObject rib = CreateBlock(objectName + " rib", new Vector3(position.x, position.y, position.z + z),
                    new Vector3(scale.x + 0.04f, scale.y + 0.04f, 0.08f), _wall, false);
                rib.transform.SetParent(container.transform, true);
            }
            CreateBlock(objectName + " stripe", new Vector3(position.x, position.y + scale.y * 0.36f, position.z),
                new Vector3(scale.x + 0.08f, 0.12f, scale.z + 0.08f), _accent, false).transform.SetParent(container.transform, true);
        }

        private void BuildPlayer()
        {
            GameObject player = new GameObject("Player - FPS");
            player.transform.position = new Vector3(0f, 1.1f, -34f);
            CharacterController character = player.AddComponent<CharacterController>();
            character.height = 1.8f;
            character.radius = 0.32f;
            character.center = Vector3.zero;
            character.stepOffset = 0.35f;
            character.slopeLimit = 48f;
            character.skinWidth = 0.04f;

            GameObject cameraObject = new GameObject("Player camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(player.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            Camera playerCamera = cameraObject.AddComponent<Camera>();
            playerCamera.fieldOfView = 78f;
            playerCamera.nearClipPlane = 0.05f;
            playerCamera.farClipPlane = 180f;
            playerCamera.allowHDR = false;
            playerCamera.allowMSAA = true;
            cameraObject.AddComponent<AudioListener>();

            FPSPlayerController movement = player.AddComponent<FPSPlayerController>();
            movement.SetCamera(playerCamera.transform);
            WeaponController weapon = player.AddComponent<WeaponController>();
            weapon.Initialize(playerCamera, _weapon, _accent);
            Zone762HUD hud = player.AddComponent<Zone762HUD>();
            hud.Initialize(weapon, movement);
        }

        private void BuildTargets()
        {
            Vector3[] positions =
            {
                new Vector3(-25f, 0f, 30f), new Vector3(-15f, 0f, 35f),
                new Vector3(-5f, 0f, 37f), new Vector3(5f, 0f, 37f),
                new Vector3(15f, 0f, 35f), new Vector3(25f, 0f, 30f),
                new Vector3(-30f, 0f, 4f), new Vector3(30f, 0f, 4f)
            };
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject target = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                target.name = "Training target " + (i + 1).ToString("00");
                target.transform.position = positions[i] + Vector3.up;
                target.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
                target.GetComponent<Renderer>().sharedMaterial = _target;
                target.AddComponent<TargetDummy>();

                GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                head.name = "Target head";
                head.transform.SetParent(target.transform, false);
                head.transform.localPosition = new Vector3(0f, 0.78f, 0f);
                head.transform.localScale = new Vector3(0.58f, 0.58f, 0.58f);
                head.GetComponent<Renderer>().sharedMaterial = _accent;
                Collider headCollider = head.GetComponent<Collider>();
                if (headCollider != null) headCollider.enabled = false;
            }
        }

        private static GameObject CreateBlock(string objectName, Vector3 position, Vector3 scale, Material material, bool withCollider = true)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().sharedMaterial = material;
            if (!withCollider)
            {
                Collider collider = block.GetComponent<Collider>();
                if (collider != null) Destroy(collider);
            }
            return block;
        }
    }
}
