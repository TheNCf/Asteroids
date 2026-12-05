using UnityEngine;

namespace Game.Scripts.Gameplay.Movement
{
    public interface IMovable
    {
        void ChangePosition(Vector2 position);
        void ChangeVelocity(Vector2 velocity);
        void ChangeAngularVelocity(float angularVelocity);
    }
}