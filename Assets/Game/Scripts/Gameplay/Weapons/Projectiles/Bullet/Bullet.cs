using System;
using Game.Scripts.Gameplay.Enemies;
using Game.Scripts.Gameplay.Movement;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay.Weapons.Projectiles.Bullet
{
    public class Bullet
    {
        private readonly BulletView _view;
        
        public event Action<BulletView> Destroyed;
        
        public Bullet(BulletView view)
        {
            _view = view;
            
            Mover = new Mover(_view.transform);
            Returner = new Returner(_view);

            _view.Collided += OnCollision;
        }

        public Returner Returner { get; }
        public Mover Mover { get; }

        private void OnCollision(Collider2D collider)
        {
            if (collider.TryGetComponent(out IEnemyView _))
                Destroyed?.Invoke(_view);
        }
    }
}