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
        private readonly AsteroidConfig _asteroidConfig;

        private readonly Timer _timer;
        
        private readonly CompositeDisposable _disposables = new CompositeDisposable();

        public AsteroidGenerator(AsteroidSpawner asteroidSpawner, WorldConfig worldConfig, AsteroidConfig asteroidConfig)
        {
            _asteroidSpawner = asteroidSpawner;
            _worldConfig = worldConfig;
            _asteroidConfig = asteroidConfig;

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
            AsteroidView asteroidView = _asteroidSpawner.Spawn(position, 0);
            asteroidView.Asteroid.Destroyed += OnDestroyed;
        }
        
        private void OnDestroyed(IEnemyView enemyView)
        {
            AsteroidView view = enemyView as AsteroidView; 
            
            _asteroidSpawner.Return(view);
            view.Asteroid.Destroyed -= OnDestroyed;
            int generation = view.Asteroid.Generation;
            
            if (generation >= 2)
                return;
            
            int newGeneration = generation + 1;
            
            for (int i = 0; i < _asteroidConfig.ChildCount; i++)
            {
                AsteroidView child = _asteroidSpawner.Spawn(view.Asteroid.Mover.Position, newGeneration);
                child.Asteroid.Destroyed += OnDestroyed;
                
                Debug.Log(view.gameObject.name + " Spawned asteroid of " + newGeneration + " generation");
            }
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