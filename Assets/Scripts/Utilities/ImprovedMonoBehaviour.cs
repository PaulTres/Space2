using UnityEngine;

namespace Utilities
{
    /// <summary>
    /// Caches transform. Provides position, rotation and scale interfaces via the cached transform.
    /// </summary>
    public abstract class ImprovedMonoBehaviour : MonoBehaviour
    {
        [Tooltip("If true, will log messages to the console.")]
        [SerializeField] protected bool logMessages = false;
        [Tooltip("If true, will log warnings to the console.")]
        [SerializeField] protected bool logWarnings = false;
        Transform tr;
        public Transform Transform
        {
            get
            {
                if (tr == null) tr = transform;
                return tr;
            }
        }
        public Vector3 position
        {
            get => Transform.position;
            set => Transform.position = value;
        }
        public Quaternion rotation
        {
            get => Transform.rotation;
            set => Transform.rotation = value;
        }
        public Vector3 localScale
        {
            get => Transform.localScale;
            set => Transform.localScale = value;
        }
        public virtual Vector3 forward => Transform.forward;
        public virtual Vector3 right => Transform.right;
        public virtual Vector3 up => Transform.up;
        public virtual Vector3 LinearVelocity => Vector3.zero;

        /// <summary>
        /// Logs a message to the console if logMessages is true. This is passed as the context object.
        /// </summary>
        /// <param name="message"></param>
        protected void Log(string message)
        {
            if (logMessages) Debug.Log(message, this);
        }

        /// <summary>
        /// Logs a warning to the console if logWarnings is true. This is passed as the context object.
        /// </summary>
        /// <param name="message"></param>
        protected void LogWarning(string message)
        {
            if (logWarnings) Debug.LogWarning(message, this);
        }
    }
}