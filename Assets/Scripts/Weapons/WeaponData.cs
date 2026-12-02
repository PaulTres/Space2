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
        [field: SerializeField] public float MaxShotCooldown { get; protected set; } = 5;
        [Tooltip("How quickly the rate of fire of this Weapons increases when continuously firing.")]
        [field: SerializeField] public float RateOfFireRampUp { get; protected set; } = 0.1f;
        [Tooltip("How quickly the rate of fire of this Weapons decreases when not continuously firing.")]
        [field: SerializeField] public float RateOfFireRampDown { get; protected set; } = 1f;
        [Tooltip("Minimum shot cooldown.")]
        [field: SerializeField] public float MinShotCooldown { get; protected set; } = 1;
        [SerializeField]
        protected AnimationCurve readinessCurve = new(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
        [Tooltip("Editor only. Will reset the value of the curve to a downward slope.")]
        [SerializeField] protected bool resetCurve;
        [Tooltip("The bullet this weapon will fire.")]
        [field: SerializeField] public BulletData BulletData { get; protected set; }
        [Tooltip("If true, the weapon will be ready to fire the moment the owner spawns.")]
        [field: SerializeField] public bool StartLoaded { get; protected set; } = true;
        [field: SerializeField] public float HeatPerShot { get; protected set; } = .1f;
        [Tooltip("The angle in degrees at which the weapon can fire. 360 means it can fire in any direction.")]
        [Range(1, 361)]
        [field: SerializeField] public float FiringAngle { get; protected set; } = 361;
        #endregion

        #region Methods
        protected virtual void OnValidate()
        {
            Debug.Assert(BulletData != null, $"{this} has no bullet data!");
            readinessCurve ??= new AnimationCurve(
                new Keyframe(0f, 1f),
                new Keyframe(1f, 0f)
            );
            if (resetCurve)
            {
                resetCurve = false;
                readinessCurve = new AnimationCurve(
                    new Keyframe(0f, 1f),
                    new Keyframe(1f, 0f)
                );
            }
            MinShotCooldown = Mathf.Min(MinShotCooldown, MaxShotCooldown);
        }

        public float GetCurveValue(float value) => Mathf.Clamp01(readinessCurve.Evaluate(value));

        public Bullet GetInstance(Transform point) => BulletData.GetInstance(point);
        #endregion
    }
}