using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DefendTheMine.Entities.Weapons
{
    public abstract class Weapon
    {
        public string Name { get; set; }
        public float Cooldown { get; set; }
        public int Damage { get; set; }
        public float CooldownTimer { get; set; } = 0f;
        public float ProjectileSpeed { get; set; }

        protected Weapon(string name, float cooldown, int damage, float projectileSpeed)
        {
            Name = name;
            Cooldown = cooldown;
            Damage = damage;
            ProjectileSpeed = projectileSpeed;
        }

        public void ReduceCooldown(float deltaTime, float AttackSpeed)
        {
            if (CooldownTimer > 0)
                CooldownTimer -= deltaTime * AttackSpeed;

        }
        public bool CanShoot()
        {
            return CooldownTimer <= 0;
        }
    }
}
