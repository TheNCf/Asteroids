using Game.Scripts.Core;
using Game.Scripts.Gameplay.Enemies;
using Game.Scripts.Gameplay.Enemies.Asteroid;
using Game.Scripts.Gameplay.Enemies.Spawners;
using Game.Scripts.Gameplay.Enemies.UFO;
using Game.Scripts.Gameplay.Movement;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.Gameplay.Signals;
using Game.Scripts.Gameplay.Weapons;
using Game.Scripts.Gameplay.Weapons.Projectiles.Bullet;
using Game.Scripts.Gameplay.Weapons.Projectiles.Laser;
using Game.Scripts.Gameplay.Weapons.Spawners;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay
{
    public class GameplayInstaller : MonoInstaller<GameplayInstaller>
    {
        [SerializeField] private PlayerCharacterView _playerCharacterViewPrefab;
        
        [SerializeField] private BulletView _bulletPrefab;
        [SerializeField] private LaserView _laserPrefab;
        [SerializeField] private AsteroidView _asteroidPrefab;
        [SerializeField] private UfoView _ufoPrefab;
        [SerializeField] private int _initialBulletPoolSize;
        [SerializeField] private int _initialLaserPoolSize;
        [SerializeField] private int _initialAsteroidPoolSize;
        [SerializeField] private int _initialUfoPoolSize;

        public override void InstallBindings()
        {
            DeclareSignals();
            
            BindMovableRegistry();
            BindMovingService();
            
            BindPlayerCharacterView();
            BindPlayerCharacterMovement();
            BindPlayerCharacterMovementInputHandler();
            
            BindBulletPool();
            BindBulletSpawner();
            BindMachineGun();
            
            BindLaserPool();
            BindLaserSpawner();
            BindLaserGun();
            
            BindWeaponInputHandler();
            
            BindAsteroidPool();
            BindAsteroidSpawner();
            BindAsteroidGenerator();
            
            BindUfoPool();
            BindUfoSpawner();
        }

        private void BindUfoSpawner()
        {
            Container
                .Bind<UfoSpawner>()
                .AsSingle()
                .NonLazy();
        }

        private void BindAsteroidGenerator()
        {
            Container
                .BindInterfacesAndSelfTo<AsteroidGenerator>()
                .AsSingle()
                .NonLazy();
        }

        private void BindAsteroidSpawner()
        {
            Container
                .BindInterfacesAndSelfTo<AsteroidSpawner>()
                .AsSingle()
                .NonLazy();
        }

        private void BindLaserGun()
        {
            Container
                .BindInterfacesAndSelfTo<LaserGun>()
                .AsSingle()
                .NonLazy();
        }

        private void BindLaserSpawner()
        {
            Container
                .BindInterfacesAndSelfTo<LaserSpawner>()
                .AsSingle()
                .NonLazy();
        }

        private void BindWeaponInputHandler()
        {
            Container
                .BindInterfacesAndSelfTo<PlayerCharacterWeaponInputHandler>()
                .AsSingle()
                .NonLazy();
        }

        private void BindMachineGun()
        {
            Container
                .BindInterfacesAndSelfTo<MachineGun>()
                .AsSingle()
                .NonLazy();
        }

        private void BindBulletSpawner()
        {
            Container
                .BindInterfacesAndSelfTo<BulletSpawner>()
                .AsSingle()
                .NonLazy();
        }

        private void BindBulletPool()
        {
            Container.Bind<ObjectPool<BulletView>>()
                .FromMethod(_ => ObjectPoolFactory.CreateMonoPool(
                    Container,
                    _bulletPrefab,
                    _initialBulletPoolSize,
                    bullet => bullet.Activate(),
                    bullet => bullet.ResetObject()
                ))
                .AsSingle();
        }
        
        private void BindLaserPool()
        {
            Container.Bind<ObjectPool<LaserView>>()
                .FromMethod(_ => ObjectPoolFactory.CreateMonoPool(
                    Container,
                    _laserPrefab,
                    _initialLaserPoolSize,
                    laser => laser.Activate(),
                    laser => laser.ResetObject()
                ))
                .AsSingle();
        }
        
        private void BindAsteroidPool()
        {
            Container.Bind<ObjectPool<AsteroidView>>()
                .FromMethod(_ => ObjectPoolFactory.CreateMonoPool(
                    Container,
                    _asteroidPrefab,
                    _initialAsteroidPoolSize,
                    asteroid => asteroid.Activate(),
                    asteroid => asteroid.ResetObject()
                ))
                .AsSingle();
        }
        
        private void BindUfoPool()
        {
            Container.Bind<ObjectPool<UfoView>>()
                .FromMethod(_ => ObjectPoolFactory.CreateMonoPool(
                    Container,
                    _ufoPrefab,
                    _initialUfoPoolSize,
                    ufo => ufo.Activate(),
                    ufo => ufo.ResetObject()
                ))
                .AsSingle();
        }

        private void BindPlayerCharacterMovementInputHandler()
        {
            Container
                .BindInterfacesAndSelfTo<PlayerCharacterMovementInputHandler>()
                .AsSingle()
                .NonLazy();
        }

        private void BindPlayerCharacterMovement()
        {
            Container
                .BindInterfacesAndSelfTo<PlayerCharacterMovement>()
                .AsSingle()
                .NonLazy();
        }

        private IfNotBoundBinder BindPlayerCharacterView()
        {
            return Container
                .BindInterfacesAndSelfTo<PlayerCharacterView>()
                .FromComponentInNewPrefab(_playerCharacterViewPrefab)
                .AsSingle()
                .NonLazy();
        }

        private void BindMovingService()
        {
            Container
                .BindInterfacesAndSelfTo<MovingService>()
                .AsSingle()
                .NonLazy();
        }

        private void BindMovableRegistry()
        {
            Container
                .BindInterfacesAndSelfTo<MovableRegistry>()
                .AsSingle()
                .NonLazy();
        }

        private void DeclareSignals()
        {
            Container.DeclareSignal<PlayerCharacterHitSignal>();
            Container.DeclareSignal<InvulnerabilityEndedSignal>();
            Container.DeclareSignal<PlayerLoseSignal>();
            Container.DeclareSignal<EnemyDestroySignal>();
        }
    }
}