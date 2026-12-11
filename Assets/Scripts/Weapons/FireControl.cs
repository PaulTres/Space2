using UnityEngine;
using Utilities;

namespace Weapons
{

    public abstract class FireControl : ImprovedMonoBehaviour
    {
        /// <summary>
        /// Direct-fire weapons should aim at this point when firing.
        /// </summary>
        public abstract Vector3 TargetPoint { get; }
        protected EntityBase target;
        public virtual EntityBase Target
        {
            get => target;
            set => target = value;
        }
        /// <summary>
        /// Returns true if the fire control is attempting to fire on a target.<br/> 
        /// Set is not implemented on the AIFireControl, and will throw.<br/>
        /// Set will set the value of the firing flag of the PlayerFireControl.
        /// If an AIFireControl's substitute has this as true, it will fire as dictated by the substitute.
        /// </summary>
        public abstract bool Firing { get; set; }

        protected virtual void OnEnable()
        {
            GlobalUpdater.RegisterFixedUpdate(PerformUpdate);
        }

        protected virtual void OnDisable()
        {
            GlobalUpdater.DeregisterFixedUpdate(PerformUpdate);
        }

        protected abstract void PerformUpdate(float _);

        protected abstract void UpdateTarget();
    }
}