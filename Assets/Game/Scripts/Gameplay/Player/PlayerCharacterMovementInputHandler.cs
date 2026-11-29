using Game.Scripts.Core.Input;
using Game.Scripts.Gameplay.Configs;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay.Player
{
    public class PlayerCharacterMovementInputHandler : ITickable
    {
        private readonly PlayerCharacterMovement _movement;
        private readonly PlayerCharacterView _view;
        private readonly PlayerCharacterConfig _config;
        private readonly IInputService _inputService;

        public PlayerCharacterMovementInputHandler(
            PlayerCharacterMovement movement, 
            IInputService inputService, 
            PlayerCharacterView view, 
            PlayerCharacterConfig config)
        {
            _movement = movement;
            _inputService = inputService;
            _view = view;
            _config = config;
        }
        
        public void Tick()
        {
            HandleRotation();
            HandleMovement();
        }

        private void HandleRotation()
        {
            if (_inputService.MovementInput.x == 0)
                return;
            
            float angle = _inputService.MovementInput.x * _config.RotationSpeed * Time.deltaTime * -1;
            _movement.Rotate(angle);
        }

        private void HandleMovement()
        {
            if (_inputService.MovementInput.y == 0)
                return;
            
            Vector2 addedVelocity = _view.transform.right * 
                                    (_inputService.MovementInput.y * _config.ThrustForce * Time.deltaTime);
            
            _movement.ChangeVelocity(addedVelocity + _movement.Mover.Velocity);
        }
    }
}