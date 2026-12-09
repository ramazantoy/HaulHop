using System;
using AF.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace HaulHop.Fx
{
    /// <summary>A one-shot particle effect on a pooled prefab: plays when it is spawned and goes back to the pool once it has faded.</summary>
    public sealed class ParticleBurst : MonoBehaviour, IPoolable
    {
        [SerializeField, Required, Tooltip("The effect; set to play on awake off, and not looping.")]
        private ParticleSystem _system;

        [SerializeField, Min(0.1f), Tooltip("Seconds until the last particle is gone and the burst goes back to the pool.")]
        private float _seconds = 2.5f;

        public void OnSpawned(PoolLife life)
        {
            _system.Clear(true);
            _system.Play(true);
            Return(life).Forget();
        }

        public void OnDespawned() => _system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        private async UniTaskVoid Return(PoolLife life)
        {
            var cancelled = await UniTask.Delay(TimeSpan.FromSeconds(_seconds), cancellationToken: life.Token).SuppressCancellationThrow();
            if (cancelled) return;
            life.Despawn();
        }
    }
}
