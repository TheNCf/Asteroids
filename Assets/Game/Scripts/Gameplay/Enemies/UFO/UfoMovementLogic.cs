using System;
using Game.Scripts.Gameplay.Movement;
using Game.Scripts.Gameplay.Player;
using UniRx;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.UFO
{
    public class UfoMovementLogic : IDisposable
    {
        private readonly Mover _mover;
        private readonly IPlayerCharacterPositionProvider _targetPositionProvider;
        private readonly SerialDisposable _updateSubscription = new();
        private readonly float _maxSpeed;

        public UfoMovementLogic(Mover mover, IPlayerCharacterPositionProvider targetPositionProvider, float maxSpeed)
        {
            _mover = mover;
            _targetPositionProvider = targetPositionProvider;
            _maxSpeed = maxSpeed;
        }

        public void StartTracking()
        {
            _updateSubscription.Disposable = Observable
                .EveryUpdate()
                .Subscribe(_ => UpdateDirection());
        }

        public void StopTracking()
        {
            _updateSubscription.Disposable = null;
        }

        private void UpdateDirection()
        {
            Vector2 targetPosition = _targetPositionProvider.Position;
            
            Vector2 direction = (targetPosition - _mover.Position).normalized;
            Vector2 velocity = direction * _maxSpeed;
            
            _mover.ChangeVelocity(velocity);
        }

        public void Dispose()
        {
            StopTracking();
            _updateSubscription.Dispose();
        }
    }
}