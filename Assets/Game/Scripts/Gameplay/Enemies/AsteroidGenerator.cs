using Cysharp.Threading.Tasks;
using Game.Scripts.Gameplay.Configs;
using Game.Scripts.Gameplay.Enemies.Asteroid;
using Game.Scripts.Gameplay.Enemies.Spawners;
using Game.Scripts.Gameplay.Utils;
using UniRx;
using UnityEngine;

namespace Game.Scripts.Gameplay.Enemies
{
    public class AsteroidGenerator
    {
        private readonly AsteroidSpawner _asteroidSpawner;
        private readonly WorldConfig _worldConfig;

        private readonly Timer _timer;
        
        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public AsteroidGenerator(AsteroidSpawner asteroidSpawner, WorldConfig worldConfig)
        {
            _asteroidSpawner = asteroidSpawner;
            _worldConfig = worldConfig;
            
            _timer = new Timer(_worldConfig.AsteroidSpawnDelay);
            
            InitializeGeneration();
        }

        private void InitializeGeneration()
        {
            _timer.Start();
            
            _timer.IsReady
                .Where(isReady => isReady)
                .Subscribe(_ =>
                {
                    _timer.Start();
                    GenerateAsteroid();
                })
                .AddTo(_disposables);
        }

        private void GenerateAsteroid()
        {
            Vector2 position = GetRandomPosition();
            _asteroidSpawner.Spawn(position);
        }

        private Vector2 GetRandomPosition()
        {
            Vector2 worldExtents = new Vector2(_worldConfig.Width, _worldConfig.Height) / 2; ;
            Vector2 result = new Vector2();

            if (Random.value < 0.5f)
            {
                result.x = Random.value < 0.5 ? -worldExtents.x : worldExtents.x;
                result.y = Random.Range(-worldExtents.y, worldExtents.y);
            }
            else
            {
                result.y = Random.value < 0.5 ? -worldExtents.y : worldExtents.y;
                result.x = Random.Range(-worldExtents.x, worldExtents.x);
            }
            
            return result;
        }
    }
}