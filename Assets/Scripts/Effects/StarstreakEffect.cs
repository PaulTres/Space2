using EventBus;
using Player;
using UnityEngine;
using Utilities;
namespace Effects
{
    [RequireComponent(typeof(ParticleSystem))]
    public class StarstreakEffect : ImprovedMonoBehaviour
    {
        protected ParticleSystem particles;
        [SerializeField] protected float maxParticles = 10;
        ParticleSystem.MainModule main;
        public PlayerShip Player => GameManager.Player;

        protected void Awake()
        {
            EventBus<ObjectDestroyed>.AddActions(Transform.root.GetInstanceID(), null, Stop);
            particles = GetComponent<ParticleSystem>();
            main = particles.main;
            GlobalUpdater.RegisterUpdate(PerformUpdate);
            Transform.localScale = Vector3.one * (Player != null ? Player.EffectScaleFactor : 1f);
        }

        protected void PerformUpdate(float deltaTime)
        {
            if (Player == null) return;
            var ratio = Player.LinearVelocity.magnitude / Player.MaxVelocityMagnitude;
            main.maxParticles = (int)Mathf.Lerp(0, maxParticles, ratio);
            var e = particles.emission;
            e.rateOverTime = (int)Mathf.Lerp(0, maxParticles, ratio);
            main.simulationSpeed = ratio;
            transform.LookAt(transform.position + Player.LinearVelocity);
        }

        protected void Stop()
        {
            particles.Stop();
            EventBus<ObjectDestroyed>.RemoveActions(Transform.root.GetInstanceID(), null, Stop);
            GlobalUpdater.DeregisterUpdate(PerformUpdate);
        }
    }
}