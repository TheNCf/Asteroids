using System;
using Game.Scripts.Gameplay.Configs;
using Game.Scripts.Gameplay.Movement;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public class PlayerCharacterMovement : IDisposable
    {
        private readonly MovableRegistry _registry;
        private readonly PlayerCharacterConfig _config;
        private readonly PlayerCharacterView _view;
        
        public Mover Mover { get; }

        public PlayerCharacterMovement(MovableRegistry registry, PlayerCharacterConfig config, PlayerCharacterView view)
        {
            _registry = registry;
            _config = config;
            _view = view;
            
            Mover = new Mover(_view.transform);

            _registry.Register(Mover);
        }

        public void ChangeVelocity(Vector2 newVelocity)
        {
            if (Mathf.Pow(_config.MaxSpeed, 2) < newVelocity.sqrMagnitude)
                newVelocity = newVelocity.normalized * _config.MaxSpeed;
            
            Mover.ChangeVelocity(newVelocity);
        }

        public void Rotate(float deltaAngle)
        {
            _view.transform.Rotate(0, 0, deltaAngle);
        }

        public void Dispose()
        {
            _registry.Unregister(Mover);
        }
    }
}