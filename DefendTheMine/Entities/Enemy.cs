using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace DefendTheMine.Entities
{
    public class Enemy
    {
        public Vector2 Position;
        public float Speed = 310f;
        public int Radius = 20;
        public float Damage;
        public float MaxHealth;
        public float Health;

        public Enemy(Vector2 pos, float damage, float maxHealth)
        {
            Position = pos;
            Damage = damage;
            MaxHealth = maxHealth;
            Health = MaxHealth;
        }

        public void TakeDamage(float damage)
        {
            Health -= (int)damage;
            if (Health < 0) Health = 0;
        }

        public void MoveTowards(Vector2 target, float deltaTime)
        {
            var direction = target - Position;
            if (direction.Length() > 1)
            {
                direction.Normalize();
                Position += direction * Speed * deltaTime;
            }
        }
        public void AvoidOtherEnemies(List<Enemy> enemies, float deltaTime)
        {
            foreach (var other in enemies)
            {
                if (other == this) continue;

                float dist = Vector2.Distance(Position, other.Position);
                float minDist = Radius + other.Radius;

                if (dist < minDist && dist > 0)
                {
                    Vector2 pushDir = Position - other.Position;
                    pushDir.Normalize();

                    float pushStrength = (minDist - dist) / minDist;
                    float pushSpeed = 50f;

                    Position += pushDir * pushStrength * pushSpeed * deltaTime;
                }
            }
        }
    }
}