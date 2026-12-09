using UnityEngine;

namespace Zone762
{
    public sealed class Zone762HUD : MonoBehaviour
    {
        private WeaponController _weapon;
        private FPSPlayerController _player;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _crosshairStyle;

        public void Initialize(WeaponController weapon, FPSPlayerController player)
        {
            _weapon = weapon;
            _player = player;
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Clamp(Screen.height / 900f, 0.72f, 1.25f);
            float pad = 18f * scale;
            GUI.Label(new Rect(pad, pad, 360f * scale, 34f * scale), "ZONE 762  /  TRAINING", _titleStyle);
            GUI.Label(new Rect(pad, pad + 34f * scale, 360f * scale, 28f * scale), "GREYBOX BUILD  0.1.0", _bodyStyle);
            string ammo = _weapon == null ? "-- / --" : _weapon.IsReloading ? "RELOADING" : _weapon.Ammo + " / " + _weapon.MagazineSize;
            GUI.Label(new Rect(Screen.width - 210f * scale, Screen.height - 70f * scale, 190f * scale, 45f * scale), ammo, _titleStyle);
            GUI.Label(new Rect(Screen.width * 0.5f - 18f * scale, Screen.height * 0.5f - 22f * scale, 36f * scale, 44f * scale), "+", _crosshairStyle);
            if (_player != null && !_player.IsMobileInput)
            {
                GUI.Label(new Rect(pad, Screen.height - 64f * scale, 560f * scale, 28f * scale),
                    "WASD move   SHIFT sprint   SPACE jump   R reload   ESC cursor", _bodyStyle);
            }
            else DrawMobileHints(scale);
        }

        private void DrawMobileHints(float scale)
        {
            float w = 110f * scale;
            float h = 44f * scale;
            GUI.Box(new Rect(18f * scale, Screen.height - 82f * scale, w, h), "MOVE");
            GUI.Box(new Rect(Screen.width - w - 18f * scale, Screen.height - 82f * scale, w, h), "FIRE");
            GUI.Box(new Rect(Screen.width - w - 18f * scale, Screen.height - 136f * scale, w, h), "JUMP");
            GUI.Box(new Rect(Screen.width - w - 18f * scale, Screen.height - 190f * scale, w, h), "RELOAD");
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null) return;
            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 21,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 13,
                normal = { textColor = new Color(0.78f, 0.83f, 0.84f) }
            };
            _crosshairStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 30,
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(0.95f, 0.95f, 0.90f) }
            };
        }
    }
}
