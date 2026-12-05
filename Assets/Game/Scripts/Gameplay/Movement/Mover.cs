using UnityEngine;

namespace Game.Scripts.Gameplay.Movement
{
    public class Mover : IMovable
    {
        private readonly Transform _transform;
        
        private Vector2 _position;

        public Mover(Transform transform)
        {
            _transform = transform;
        }
        
        public Vector2 Position
        {
            get => _position;
            private set
            {
                _position = value;
                _transform.position = _position;
            }
        }
        
        public Vector2 Velocity { get; private set; }
        public float AngularVelocity { get; private set; }

        public void Move(Vector2 delta)
        {
            Position += delta;
        }

        public void Move(float deltaX = 0, float deltaY = 0)
        {
            Vector2 delta = new Vector2(deltaX, deltaY);
            Move(delta);
        }

        public void Rotate(float angleDelta)
        {
            _transform.rotation *= Quaternion.Euler(0, 0, angleDelta);
        }

        public void ChangePosition(Vector2 position)
        {
            Position = position;
        }

        public void ChangeVelocity(Vector2 velocity)
        {
            Velocity = velocity;
        }

        public void ChangeAngularVelocity(float angularVelocity)
        {
            AngularVelocity = angularVelocity;
        }
    }
}