using Game.Scripts.Core;
using Game.Scripts.Gameplay.Configs;
using Game.Scripts.Gameplay.Enemies.Asteroid;
using Game.Scripts.Gameplay.Movement;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies.Spawners
{
    public class AsteroidSpawner
    {
        private readonly ObjectPool<AsteroidView> _pool;
        
        private readonly AsteroidConfig _asteroidConfig;
        private readonly MovableRegistry _movableRegistry;
        
        public AsteroidSpawner(ObjectPool<AsteroidView> pool, AsteroidConfig asteroidConfig, MovableRegistry movableRegistry)
        {
            _pool = pool;
            
            _asteroidConfig = asteroidConfig;
            _movableRegistry = movableRegistry;
        }

        public AsteroidView Spawn(Vector2 position, int generation)
        {
            AsteroidView asteroidView = _pool.Get();
            
            asteroidView.Asteroid.Generation = generation;
            
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 randomDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 velocity = randomDirection * 
                               (_asteroidConfig.Speed * Mathf.Pow(_asteroidConfig.ChildSpeedFactor, generation));
            float angularSpeed = Random.Range(-_asteroidConfig.MaxAngularSpeed, _asteroidConfig.MaxAngularSpeed);
            Vector2 size = Vector2.one * Mathf.Pow(_asteroidConfig.ChildSizeFactor, generation);

            asteroidView.Asteroid.Mover.ChangePosition(position);
            asteroidView.Asteroid.Mover.ChangeVelocity(velocity);
            asteroidView.Asteroid.Mover.ChangeAngularVelocity(angularSpeed);
            asteroidView.transform.localScale = size;
            _movableRegistry.Register(asteroidView.Asteroid.Mover);
            
            return asteroidView;
        }

        public void Return(AsteroidView asteroidView)
        {
            _pool.Release(asteroidView);
        }
    }
}