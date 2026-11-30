using System.Collections.Generic;
using UnityEngine;
namespace Utilities
{
    /// <summary>
    /// Implemented by all components who want to register. Used to reduce the number of generic register types being generated.
    /// </summary>
    public interface IRegisterableComponent { }
    /// <summary>
    /// Holds a Dictionary<Transform, T> to easily reference components.
    /// </summary>
    /// <typeparam name="T">The type of component to store.</typeparam>
    public static class ComponentRegister<T> where T : class, IRegisterableComponent
    {
        static readonly Dictionary<Transform, T> storage = new();

        /// <summary>
        /// Clears the storage map.
        /// </summary>
        public static void Clear() => storage.Clear();

        /// <summary>
        /// Finds and returns T from the storage dictionary based on the supplied transform key.
        /// </summary>
        /// <param name="transform"></param>
        /// <returns></returns>
        /// <exception cref="System.ArgumentNullException">Thrown if supplied null transform.</exception>
        public static T Get(Transform transform)
        {
            if (transform == null) throw new System.ArgumentNullException();
            return storage.TryGetValue(transform, out T instance) ? instance : null;
        }

        /// <summary>
        /// Adds the component to the storage dictionary.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="component"></param>
        /// <returns>The result of the TryAdd map operation.</returns>
        /// <exception cref="System.ArgumentNullException">Thrown if supplied null transform.</exception>
        public static bool Register(Transform transform, T component)
        {
            if (transform == null || component == null) throw new System.ArgumentNullException();
            return storage.TryAdd(transform, component);
        }

        /// <summary>
        /// Removes a transform and its corresponding component from the storage map.
        /// </summary>
        /// <param name="transform"></param>
        public static void Unregister(Transform transform)
        {
            if (transform == null)
            {
                Debug.LogError("Attempted to unregister null transform!");
            }
            storage.Remove(transform);
        }
    }
}