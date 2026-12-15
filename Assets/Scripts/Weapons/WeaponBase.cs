using Timers;
using UnityEngine;
using Utilities;
namespace Weapons
{
    public abstract class WeaponBase : ImprovedMonoBehaviour, IResettable
    {
        #region Helpers
        Unit unit;
        /// <summary>
        /// The unit that owns this Weapons. Lazily initialized by searching for a Unit
        /// component in the root of the transform hierarchy.
        /// </summary>
        public Unit UnitProperty
        {
            get
            {
                if (unit == null)
                {
                    unit = transform.root.GetComponent<Unit>();
                }
                return unit;
            }
        }
        protected CountdownTimer shotTimer;
        [Tooltip("If true, each shoot point of the weapon will look at the target when firing.")]
        [SerializeField] protected bool aimAtTarget = true;
        public bool AimAtTarget => aimAtTarget;
        public BulletData BulletData => @params != null ? @params.BulletData : null;
        /// <summary>
        /// 0 - the weapon is fully reloaded <br/>
        /// 1 - the weapon just fired and has started reloading <br/>
        /// 0.x - the weapon is in the process of reloading, with 0.5 meaning it is halfway through the reload time
        /// </summary>
        public float ReloadStatus
        {
            get
            {
                if (shotTimer.IsRunning) return shotTimer.Progress;
                return 0;
            }
        }
        public float FiringAngle => @params != null ? @params.FiringAngle : 360;
        #endregion

        #region Parameters
        [SerializeField] protected WeaponData @params;
        [Tooltip("A separate bullet will be spawned with the position and rotation of each of these objects.")]
        [SerializeField] protected Transform[] shootPoints;
        [field: SerializeField] public Heatsink Heatsink { get; protected set; }
        #endregion

        #region Setup
        protected virtual void OnValidate()
        {
            if (shootPoints.IsEmpty()) shootPoints = new Transform[] { transform };
        }

        protected virtual void Awake()
        {
            Debug.Assert(@params != null, $"{transform} has no Weapons parameters!");
            Debug.Assert(@params.ShotCooldown >= 0, $"{transform} has negative cooldown!");
            if (shootPoints.IsEmpty()) shootPoints = new Transform[] { transform };
        }

        protected virtual void OnEnable()
        {
            PerformReset();
        }

        /// <summary>
        /// Reset shot cooldown.
        /// </summary>
        public virtual void PerformReset()
        {
            shotTimer ??= new(@params.ShotCooldown);
            shotTimer.Reset(@params.ShotCooldown);
            if (!@params.StartLoaded) shotTimer.Start();
        }

        protected virtual void OnDisable()
        {
            shotTimer?.Stop();
        }

        protected virtual void OnDestroy()
        {
            shotTimer?.Dispose();
        }
        #endregion

        #region Functionality
        /// <summary>
        /// Returns whether a given position can be targeted.
        /// </summary>
        /// <param name="position"></param>
        /// <returns></returns>
        public bool IsInAngle(Vector3 position)
        {
            if (@params.FiringAngle >= 360) return true;
            var dir = (position - this.position).normalized;
            if (dir.sqrMagnitude == 0) return false;
            return Vector3.Angle(dir, Transform.forward) <= @params.FiringAngle / 2;
        }

        public bool IsInRange(Vector3 position)
        {
            return @params.MaxRange < 0 || Vector3.Distance(position, this.position) <= @params.MaxRange;
        }

        /// <summary>
        /// Checks if the weapon can shoot by using the shot cooldown timer (and the heatsink if it exists).
        /// </summary>
        /// <returns></returns>
        public virtual bool CanShoot()
        {
            return (shotTimer == null || !shotTimer.IsRunning) && (Heatsink == null || !Heatsink.Overheated);
        }

        #region Shooting
        public bool Shoot(Vector3 targetPosition, EntityBase target)
        {
            if (!CanShoot()) return false;
            if (!Fire(targetPosition, target)) return false;
            shotTimer.Start();
            return true;
        }

        /// <summary>
        /// Fire once for every shoot point.
        /// </summary>
        public virtual bool Fire(Vector3 targetPosition, EntityBase target)
        {
            if (aimAtTarget && !IsInAngle(targetPosition)) return false;
            if (!IsInRange(targetPosition)) return false;
            for (int i = 0; i < shootPoints.Length; i++)
            {
                if (shootPoints[i] == null || !shootPoints[i].gameObject.activeSelf) continue;
                if (aimAtTarget) shootPoints[i].LookAt(targetPosition);
                ProcessBullet(@params.GetInstance(shootPoints[i]), target);
            }
            return true;
        }

        /// <summary>
        /// Assign the bullet to the weapon's owner. 
        /// Then activate the bullet.
        /// </summary>
        /// <param name="bullet">The bullet to be processed.</param>
        public Bullet ProcessBullet(Bullet bullet, EntityBase target)
        {
            //UnitProperty.IncreaseSignature(@params.SignatureIncrease);
            bullet.Owner = UnitProperty;
            if (Heatsink != null) Heatsink.IncreaseHeat(@params.HeatPerShot);
            PerformBulletInitialization(bullet, target);
            bullet.gameObject.SetActive(true);
            return bullet;
        }

        /// <summary>
        /// Initializes the bullet with extra information, such as its target.
        /// </summary>
        /// <param name="bullet"></param>
        /// <param name="target"></param>
        protected abstract void PerformBulletInitialization(Bullet bullet, EntityBase target);
        #endregion
        #endregion
    }
}