using UnityEngine;

namespace Zone762
{
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private float damage = 34f;
        [SerializeField] private float range = 120f;
        [SerializeField] private float shotsPerSecond = 8.5f;
        [SerializeField] private float reloadDuration = 1.55f;
        private Camera _camera;
        private FPSPlayerController _player;
        private int _ammo;
        private float _nextShotTime;
        private float _reloadEndsAt;
        private bool _reloading;
        private Transform _weaponRoot;

        public int Ammo => _ammo;
        public int MagazineSize => magazineSize;
        public bool IsReloading => _reloading;
        public int Hits { get; private set; }

        private void Awake()
        {
            _ammo = magazineSize;
            _player = GetComponent<FPSPlayerController>();
        }

        public void Initialize(Camera playerCamera, Material weaponMaterial, Material accentMaterial)
        {
            _camera = playerCamera;
            BuildViewModel(weaponMaterial, accentMaterial);
        }

        private void Update()
        {
            if (_camera == null) return;
            if (_reloading && Time.time >= _reloadEndsAt)
            {
                _ammo = magazineSize;
                _reloading = false;
            }
            bool reload = Input.GetKeyDown(KeyCode.R);
            if (_player != null && _player.ReloadRequested)
            {
                reload = true;
                _player.ConsumeReloadRequest();
            }
            if (reload) Reload();
            bool fire = _player != null && _player.IsMobileInput ? _player.IsFiring :
                Cursor.lockState == CursorLockMode.Locked && Input.GetMouseButton(0);
            if (fire && Time.time >= _nextShotTime) Fire();
        }

        private void Fire()
        {
            if (_reloading || _ammo <= 0) return;
            _ammo--;
            _nextShotTime = Time.time + 1f / Mathf.Max(1f, shotsPerSecond);
            Ray ray = new Ray(_camera.transform.position, _camera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, range, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                TargetDummy target = hit.collider.GetComponentInParent<TargetDummy>();
                if (target != null)
                {
                    target.ApplyDamage(damage);
                    Hits++;
                }
            }
        }

        private void Reload()
        {
            if (_reloading || _ammo >= magazineSize) return;
            _reloading = true;
            _reloadEndsAt = Time.time + reloadDuration;
        }

        private void BuildViewModel(Material weaponMaterial, Material accentMaterial)
        {
            _weaponRoot = new GameObject("Rifle view model").transform;
            _weaponRoot.SetParent(_camera.transform, false);
            _weaponRoot.localPosition = new Vector3(0.28f, -0.25f, 0.52f);
            _weaponRoot.localRotation = Quaternion.Euler(0f, -3f, 0f);
            AddPart("Receiver", new Vector3(0f, 0f, 0f), new Vector3(0.16f, 0.19f, 0.42f), weaponMaterial);
            AddPart("Handguard", new Vector3(0f, 0.015f, 0.29f), new Vector3(0.13f, 0.14f, 0.31f), weaponMaterial);
            AddPart("Barrel", new Vector3(0f, 0.015f, 0.53f), new Vector3(0.055f, 0.055f, 0.34f), weaponMaterial);
            AddPart("Magazine", new Vector3(0f, -0.18f, 0.04f), new Vector3(0.11f, 0.22f, 0.16f), weaponMaterial);
            AddPart("Top rail", new Vector3(0f, 0.12f, 0.07f), new Vector3(0.07f, 0.035f, 0.25f), accentMaterial);
            AddPart("Stock", new Vector3(0f, -0.015f, -0.31f), new Vector3(0.15f, 0.15f, 0.25f), weaponMaterial);
        }

        private void AddPart(string partName, Vector3 localPosition, Vector3 localScale, Material material)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = partName;
            part.transform.SetParent(_weaponRoot, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            part.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }
    }
}
