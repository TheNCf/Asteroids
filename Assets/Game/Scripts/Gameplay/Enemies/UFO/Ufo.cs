using System;
using Game.Scripts.Gameplay.Movement;
using Game.Scripts.Gameplay.Player;

namespace Game.Scripts.Gameplay.Enemies.UFO
{
    public class Ufo : IEnemy, IDisposable
    {
        private readonly UfoView _view;

        private readonly UfoMovementLogic _movementLogic;
        
        public event Action<IEnemyView> Destroyed;
        
        public Ufo(UfoView view, IPlayerCharacterPositionProvider targetPositionProvider, float maxSpeed)
        {
            _view = view;

            Mover = new Mover(_view.transform);
            _movementLogic = new UfoMovementLogic(Mover, targetPositionProvider, maxSpeed);
        }
        
        public Mover Mover { get; }

        public void Enable()
        {
            _movementLogic.StartTracking();
        }

        public void Disable()
        {
            _movementLogic.StopTracking();
        }

        public void Dispose()
        {
            _movementLogic.Dispose();
        }
    }
}