namespace Game.Scripts.Gameplay.Configs
{
    public class WorldConfig
    {
        public WorldConfig(float width, float height, float asteroidSpawnDelay)
        {
            Width = width;
            Height = height;
            AsteroidSpawnDelay = asteroidSpawnDelay;
        }

        public float Width { get; private set; }
        public float Height { get; private set; }
        public float AsteroidSpawnDelay { get; private set; }
    }
}