using Game.Scripts.Gameplay.Movement;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Asteroid
{
    public class AsteroidMover : IMovable
    {
        private readonly AsteroidView _asteroid;
        private Vector2 _position;

        public AsteroidMover(AsteroidView asteroid)
        {
            _asteroid = asteroid;
        }

        public Vector2 Position
        {
            get => _position;
            private set
            {
                _position = value;
                _asteroid.transform.position = _position;
            }
        }
        public Vector2 Velocity { get; private set; }
        
        public void Move(Vector2 delta)
        {
            throw new System.NotImplementedException();
        }

        public void Move(float deltaX = 0, float deltaY = 0)
        {
            throw new System.NotImplementedException();
        }

        public void ChangeVelocity(Vector2 newVelocity)
        {
            throw new System.NotImplementedException();
        }
    }
}