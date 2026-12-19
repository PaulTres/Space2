using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utilities;
namespace Player.UI
{
    public class WeaponUI : ImprovedMonoBehaviour
    {
        [SerializeField] protected PlayerWeaponControls playerWeaponControls;
        [SerializeField] protected Image currentWeaponIcon;
        [SerializeField] protected TextMeshProUGUI currentWeaponName;

        protected void OnValidate()
        {
            if (playerWeaponControls == null) playerWeaponControls = Transform.root.GetComponentInChildren<PlayerWeaponControls>();
        }

        protected void OnEnable()
        {
            if (playerWeaponControls != null)
            {
                playerWeaponControls.OnWeaponsCycled += UpdateCurrentIcon;
                UpdateCurrentIcon((0, 0));
            }
            else LogWarning("PlayerWeaponControls is null. WeaponUI cannot update the current weapon icon.");
        }


        protected void OnDisable()
        {
            if (playerWeaponControls != null)
            {
                playerWeaponControls.OnWeaponsCycled -= UpdateCurrentIcon;
            }
        }

        protected void UpdateCurrentIcon((int oldValue, int newValue) _)
        {
            if (currentWeaponIcon == null)
            {
                LogWarning("No weapon icon image set!");
                return;
            }
            var sprite = playerWeaponControls.CurrentIcon;
            if (sprite == null)
            {
                currentWeaponIcon.enabled = false;
                LogWarning($"No weapon icon sprite set for weapon {_.newValue}!");
            }
            else
            {
                currentWeaponIcon.enabled = true;
                currentWeaponIcon.sprite = sprite;
            }
            var text = playerWeaponControls.CurrentWeaponName;
            if (text == null || text.Length == 0)
            {
                currentWeaponName.enabled = false;
                LogWarning($"No name set for weapon {_.newValue}!");
            }
            else
            {
                currentWeaponName.text = text;
                currentWeaponName.enabled = true;
            }
        }
    }
}
