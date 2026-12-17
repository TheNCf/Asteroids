using System;
using Game.Scripts.Gameplay.Enemies.Asteroid;
using Game.Scripts.Gameplay.Movement;

namespace Game.Scripts.Gameplay.Enemies
{
    public interface IEnemy
    {
        public event Action<IEnemyView> Destroyed;
        public Mover Mover { get; }
    }
}