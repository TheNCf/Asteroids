using System.Collections.Generic;

namespace Game.Scripts.Gameplay.Movement
{
    public class MovableRegistry
    {
        private HashSet<Mover> _movables = new();
        
        public IReadOnlyCollection<Mover> Movables => _movables;
        
        public void Register(Mover movable)
        {
            _movables.Add(movable);
        }

        public void Unregister(Mover movable)
        {
            _movables.Remove(movable);
        }
    }
}