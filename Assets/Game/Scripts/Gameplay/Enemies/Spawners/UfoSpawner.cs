using Game.Scripts.Core;
using Game.Scripts.Gameplay.Enemies.Asteroid;
using Game.Scripts.Gameplay.Enemies.UFO;
using Game.Scripts.Gameplay.Movement;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Spawners
{
    public class UfoSpawner
    {
        private readonly ObjectPool<UfoView> _pool;
        
        private readonly MovableRegistry _movableRegistry;

        public UfoSpawner(ObjectPool<UfoView> pool, MovableRegistry movableRegistry)
        {
            _pool = pool;
            _movableRegistry = movableRegistry;

            Spawn(new Vector2(10, 10));
        }

        public UfoView Spawn(Vector2 position)
        {
            UfoView ufoView = _pool.Get();
            
            ufoView.Ufo.Mover.ChangePosition(position);
            _movableRegistry.Register(ufoView.Ufo.Mover);
            
            return  ufoView;
        }
    }
}