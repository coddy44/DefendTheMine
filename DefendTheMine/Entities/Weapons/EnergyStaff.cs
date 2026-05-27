using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities.Weapons
{
    internal class EnergyStaff : Weapon
    {
        public EnergyStaff() : base("EnergyStuff", 0.25f, 5, 800) { } // имя, кулдаун, урон, таймер, скорость
        public void Shoot(Vector2 playerPos, Vector2 direction, List<Projectile> projectiles, float DamageMultiplier)
        {
            if (!CanShoot())
                return;
            projectiles.Add(new Projectile(playerPos, direction, ProjectileSpeed, Damage, 5, DamageMultiplier));
            CooldownTimer = Cooldown;
        }
    }
}
