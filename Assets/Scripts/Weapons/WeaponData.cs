using UnityEngine;
namespace Weapons
{
    /// <summary>
    /// Parameters of a Weapons.
    /// </summary>
    [CreateAssetMenu(menuName = "Weapons/WeaponData", fileName = "WeaponData")]
    [System.Serializable]
    public class WeaponData : ScriptableObject
    {
        #region Fields
        [Tooltip("Maximum cooldown between shots. The shot cooldown starts at this value.")]
        [field: SerializeField] public float ShotCooldown { get; protected set; } = 5;
        [Tooltip("The bullet this weapon will fire.")]
        [field: SerializeField] public BulletData BulletData { get; protected set; }
        [Tooltip("If true, the weapon will be ready to fire the moment the owner spawns.")]
        [field: SerializeField] public bool StartLoaded { get; protected set; } = true;
        [field: SerializeField] public float HeatPerShot { get; protected set; } = .1f;
        [Tooltip("The angle in degrees at which the weapon can fire. 360 means it can fire in any direction.")]
        [Range(1, 361)]
        [field: SerializeField] public float FiringAngle { get; protected set; } = 361;
        [Tooltip("The maximum range of the weapon. -1 means infinite.")]
        [field: SerializeField] public float MaxRange { get; protected set; } = -1;
        #endregion

        #region Methods
        protected virtual void OnValidate()
        {
            Debug.Assert(BulletData != null, $"{this} has no bullet data!");
        }

        public Bullet GetInstance(Transform point) => BulletData.GetInstance(point);
        #endregion
    }
}