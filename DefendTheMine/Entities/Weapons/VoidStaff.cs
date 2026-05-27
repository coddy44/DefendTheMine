using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace DefendTheMine.Entities.Weapons
{
    public class VoidStaff : Weapon
    {
        public float Radius { get; set; } = 200f;
        public bool IsActive { get; set; } = false;
        public float VisualTimer { get; set; } = 0f;
        private const float VISUAL_DURATION = 0.3f;

        public VoidStaff() : base("Void Staff", 3f, 15, 0f) { }

        public void UpdateVisual(float deltaTime)
        {
            if (IsActive)
            {
                VisualTimer -= deltaTime;
                if (VisualTimer <= 0)
                    IsActive = false;
            }
        }

        public void TryActivate(Vector2 playerPos, List<Enemy> enemies)
        {
            if (!CanShoot())
                return;

            bool hitAny = false;

            foreach (var enemy in enemies)
            {
                float dist = Vector2.Distance(playerPos, enemy.Position);
                if (dist <= Radius)
                {
                    enemy.TakeDamage(Damage);
                    hitAny = true;
                }
            }

            if (hitAny)
            {
                CooldownTimer = Cooldown;
                IsActive = true;
                VisualTimer = VISUAL_DURATION;
            }
        }
    }
}