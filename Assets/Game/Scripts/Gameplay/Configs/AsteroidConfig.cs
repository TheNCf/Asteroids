namespace Game.Scripts.Gameplay.Configs
{
    public class AsteroidConfig
    {
        public AsteroidConfig(float childSizeFactor, int childCount, int divisionsCount, float speed, float childSpeedFactor, float maxAngularSpeed)
        {
            ChildSizeFactor = childSizeFactor;
            ChildCount = childCount;
            DivisionsCount = divisionsCount;
            Speed = speed;
            ChildSpeedFactor = childSpeedFactor;
            MaxAngularSpeed = maxAngularSpeed;
        }

        public float ChildSizeFactor { get; private set; }
        public int ChildCount { get; private set; }
        public int DivisionsCount { get; private set; }
        public float Speed { get; private set; }
        public float MaxAngularSpeed { get; private set; }
        public float ChildSpeedFactor { get; private set; }
    }
}