using System;
using Game.Scripts.Core;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Asteroid
{
    public class AsteroidView : MonoBehaviour, IPoolableObject, IEnemyView
    {
        public event Action<Collider2D> TriggerEntered;
        
        public Asteroid Asteroid { get; private set; }

        private void Awake()
        {
            Asteroid = new Asteroid(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TriggerEntered?.Invoke(other);
        }

        public void Activate()
        {
            gameObject.SetActive(true);
        }

        public void ResetObject()
        {
            gameObject.SetActive(false);
            gameObject.transform.localScale = Vector3.one;
        }
    }
}