using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public interface IPlayerCharacterPositionProvider
    {
        public Vector2 Position { get; }
    }
}