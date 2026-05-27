using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities.Weapons
{
    internal class FireStaff : Weapon
    {
        public int ExplosionRadius = 100;
        public FireStaff() : base("FireStaff", 2f, 7, 400) { } // имя, кулдаун, урон, таймер, скорость

        public void Shoot(Vector2 playerPos, Vector2 direction, List<Projectile> projectiles, float DamageMultiplier)
        {
            if (!CanShoot())
                return;
            projectiles.Add(new Fireball(playerPos, direction, ProjectileSpeed, Damage, 15, DamageMultiplier, ExplosionRadius));
            CooldownTimer = Cooldown;
        }
    }
}
