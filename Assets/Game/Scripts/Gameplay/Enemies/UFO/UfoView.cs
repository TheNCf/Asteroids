using System;
using Game.Scripts.Core;
using Game.Scripts.Gameplay.Configs;
using Game.Scripts.Gameplay.Player;
using UnityEngine;
using Zenject;

namespace Game.Scripts.Gameplay.Enemies.UFO
{
    public class UfoView : MonoBehaviour, IPoolableObject, IEnemyView
    {
        private IPlayerCharacterPositionProvider _targetPositionProvider;
        
        public event Action<Collider2D> TriggerEntered;
        
        public Ufo Ufo { get; private set; }

        [Inject]
        private void Construct(IPlayerCharacterPositionProvider targetPositionProvider, UfoConfig config)
        {
            Debug.Log("Construct worked");
            _targetPositionProvider = targetPositionProvider;
            Ufo = new Ufo(this, targetPositionProvider, config.MaxSpeed);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            TriggerEntered?.Invoke(other);
        }

        public void Activate()
        {
            gameObject.SetActive(true);
            Ufo.Enable();
        }

        public void ResetObject()
        {
            gameObject.SetActive(false);
            Ufo.Disable();
        }

        private void OnDestroy()
        {
            Ufo.Dispose();
        }
    }
}