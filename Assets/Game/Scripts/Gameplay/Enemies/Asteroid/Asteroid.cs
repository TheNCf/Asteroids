using Game.Scripts.Gameplay.Movement;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Asteroid
{
    public class Asteroid
    {
        private AsteroidView _view;
        
        public Asteroid(AsteroidView view)
        {
            _view = view;
            Mover = new Mover(_view.transform);
        }
        
        public Mover Mover { get; }
    }
}