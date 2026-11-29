using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Asteroid
{
    public class AsteroidView : MonoBehaviour
    {
        public event Action<Collider2D> TriggerEntered;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            TriggerEntered?.Invoke(other);
        }
    }
}