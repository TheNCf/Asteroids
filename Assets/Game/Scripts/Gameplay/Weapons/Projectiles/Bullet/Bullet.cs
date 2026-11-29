using System;
using Game.Scripts.Gameplay.Movement;
using Zenject;

namespace Game.Scripts.Gameplay.Weapons.Projectiles.Bullet
{
    public class Bullet
    {
        private readonly BulletView _view;
        
        public Bullet(BulletView view)
        {
            _view = view;
            
            Mover = new Mover(_view.transform);
            Returner = new Returner(_view);
        }
        
        public Returner Returner { get; }
        public Mover Mover { get; }
    }
}