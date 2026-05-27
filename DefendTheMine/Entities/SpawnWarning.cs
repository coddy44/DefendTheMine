using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities
{
    public class SpawnWarning
    {
        public Vector2 Position;
        public float Timer;
        public float EnemyDamage;
        public float EnemyHealth;
        public const float Duration = 2f;
        public bool IsReady => Timer <= 0;

        public SpawnWarning(Vector2 position, float damage, float health)
        {
            Position = position;
            Timer = Duration;
            EnemyDamage = damage;
            EnemyHealth = health;
        }

        public void Update(float deltaTime)
        {
            Timer -= deltaTime;
        }
    }
}