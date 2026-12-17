using System;
using Game.Scripts.Gameplay.Movement;
using Game.Scripts.Gameplay.Weapons.Projectiles.Bullet;
using Game.Scripts.Gameplay.Weapons.Projectiles.Laser;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Asteroid
{
    public class Asteroid : IEnemy
    {
        private AsteroidView _view;

        public event Action<IEnemyView> Destroyed;
        
        public Asteroid(AsteroidView view)
        {
            _view = view;
            Mover = new Mover(_view.transform);
            
            _view.TriggerEntered += OnTrigger;
        }
        
        public Mover Mover { get; }
        public int Generation { get; set; } = 0;

        private void OnTrigger(Collider2D collider)
        {
            if (collider.TryGetComponent(out BulletView bulletView))
            {
                Destroyed?.Invoke(_view);
            }

            if (collider.TryGetComponent(out LaserView laserView))
            {
                Destroyed?.Invoke(_view);
            }
        }
    }
}