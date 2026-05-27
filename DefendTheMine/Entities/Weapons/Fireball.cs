using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace DefendTheMine.Entities.Weapons
{
    public class Fireball : Projectile
    {
        public int ExplosionRadius;
        public Fireball(Vector2 position, Vector2 direction, float speed, int damage, int radius, float damageMultiplier, int explosionRadius)
            : base(position, direction, speed, damage, radius, damageMultiplier)
        {
            ExplosionRadius = explosionRadius;
        }

        public void Explode(List<Enemy> enemies)
        {
            foreach (Enemy enemy in enemies)
            {
                if (Vector2.Distance(Position, enemy.Position) < ExplosionRadius)
                {
                    enemy.TakeDamage(Damage);
                }
            }
        }
    }
}
