using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities
{
    public class Explosion
    {
        public Vector2 Position;
        public float Radius;
        public float Timer;
        public const float Duration = 0.3f;
        public bool IsActive => Timer > 0;

        public Explosion(Vector2 position, float radius)
        {
            Position = position;
            Radius = radius;
            Timer = Duration;
        }

        public void Update(float deltaTime)
        {
            Timer -= deltaTime;
        }
    }
}