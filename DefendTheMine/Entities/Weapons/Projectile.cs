using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities.Weapons
{
    public class Projectile
    {
        public Vector2 Position;
        public Vector2 Direction;
        public float Speed;
        public float Damage;
        public int Radius;
        public bool IsActive = true;
        public Projectile(Vector2 position, Vector2 direction, float speed, int damage, int radius, float damageMultiplier)
        {
            Position = position;
            Direction = direction;
            Speed = speed;
            Damage = damage * damageMultiplier;
            Radius = radius;
        }
        public void Move(float deltaTime, int screenWidth, int screenHeight)
        {
            Position += Direction * Speed * deltaTime;

            if (Position.X < -Radius ||
                Position.X > screenWidth + Radius ||
                Position.Y < -Radius ||
                Position.Y > screenHeight + Radius)
            {
                IsActive = false;
            }
        }

        public bool IsCollided(Enemy enemy)
        {
            return Vector2.Distance(Position, enemy.Position) < enemy.Radius + Radius;
        }

    }
}
