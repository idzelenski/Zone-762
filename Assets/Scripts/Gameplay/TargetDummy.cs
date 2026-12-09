using System.Collections;
using UnityEngine;

namespace Zone762
{
    public sealed class TargetDummy : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float respawnDelay = 2.2f;
        private float _health;
        private Renderer[] _renderers;
        private Collider _collider;
        private bool _down;

        private void Awake()
        {
            _health = maxHealth;
            _renderers = GetComponentsInChildren<Renderer>();
            _collider = GetComponent<Collider>();
        }

        public void ApplyDamage(float amount)
        {
            if (_down || amount <= 0f) return;
            _health -= amount;
            if (_health <= 0f)
            {
                _down = true;
                StartCoroutine(Respawn());
            }
        }

        private IEnumerator Respawn()
        {
            SetVisible(false);
            yield return new WaitForSeconds(respawnDelay);
            _health = maxHealth;
            SetVisible(true);
            _down = false;
        }

        private void SetVisible(bool visible)
        {
            if (_collider != null) _collider.enabled = visible;
            foreach (Renderer renderer in _renderers)
                if (renderer != null) renderer.enabled = visible;
        }
    }
}
