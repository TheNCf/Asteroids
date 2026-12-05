using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Scripts.Gameplay.Configs;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.Gameplay.Weapons.Spawners;
using UniRx;
using UnityEngine;
using Timer = Game.Scripts.Gameplay.Utils.Timer;

namespace Game.Scripts.Gameplay.Weapons
{
    public class MachineGun : IWeapon
    {
        private MachineGunConfig _config;
        private BulletSpawner _bulletSpawner;
        private PlayerCharacterView _characterView;

        private Timer _timer;
        
        public MachineGun(BulletSpawner bulletSpawner, MachineGunConfig config, PlayerCharacterView characterView)
        {
            _bulletSpawner = bulletSpawner;
            _config = config;
            _characterView = characterView;

            _timer = new Timer(_config.ReloadTime);
        }
        
        public IReadOnlyReactiveProperty<bool> IsReady => _timer.IsReady;
        public IReadOnlyReactiveProperty<float> CooldownProgress => _timer.Progress;
        
        public void Fire()
        {
            if (IsReady.Value == false)
                return;
            
            _bulletSpawner.Spawn(_characterView.transform.position, _characterView.transform.right);
            
            _timer.Start();
        }

        public void Dispose()
        {
            
        }
    }
}