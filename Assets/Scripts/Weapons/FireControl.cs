using UnityEngine;
using Utilities;

namespace Weapons
{

    public abstract class FireControl : ImprovedMonoBehaviour
    {
        /// <summary>
        /// All weapons should aim at this point when firing.
        /// </summary>
        public abstract Vector3 TargetPoint { get; }
        [SerializeField] protected LayerMask targetMask;
        [SerializeField] protected float maxDistance = 100f;
        [SerializeField] protected float checkRadius = .3f;
        protected EntityBase target;
        public virtual EntityBase Target => target;

        protected virtual void OnEnable()
        {
            GlobalUpdater.RegisterFixedUpdate(PerformUpdate);
        }

        protected virtual void OnDisable()
        {
            GlobalUpdater.DeregisterFixedUpdate(PerformUpdate);
        }

        protected abstract void PerformUpdate(float _);

        protected abstract void FindTarget();
    }
}