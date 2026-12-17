using System;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public class PlayerCharacterView : MonoBehaviour, IPlayerCharacterPositionProvider
    {
        public event Action<Collider2D> EnteredTrigger;

        public Vector2 Position => transform.position;

        private void OnTriggerEnter2D(Collider2D other)
        {
            EnteredTrigger?.Invoke(other);
        }
    }
}