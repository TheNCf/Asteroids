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

        public void Spawn(Vector2 position)
        {
            AsteroidView asteroidView = _pool.Get();
            
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 randomDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            float angularSpeed = Random.Range(-_asteroidConfig.MaxAngularSpeed, _asteroidConfig.MaxAngularSpeed);

            asteroidView.Asteroid.Mover.ChangePosition(position);
            asteroidView.Asteroid.Mover.ChangeVelocity(randomDirection * _asteroidConfig.Speed);
            asteroidView.Asteroid.Mover.ChangeAngularVelocity(angularSpeed);
            _movableRegistry.Register(asteroidView.Asteroid.Mover);
        }
    }
}