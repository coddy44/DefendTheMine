using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DefendTheMine.Entities.Weapons;
using DefendTheMine.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace DefendTheMine.Entities
{
    internal class Player
    {
        //База
        public Vector2 PlayerPos;
        public int Radius = 25;
        private float _regenTimer = 0;
        private const float _regenInterval = 1;
        private List<StatUpgrade> _allUpgrades;
        private Random _rand = new();
        //Статы
        public float PlayerSpeed = 300;
        public float MaxHealth = 100;
        public float DamageMultiplier = 1;
        public float Regeneration = 1;
        public int DamageBlock = 0;
        public float AttackSpeed = 1;
        //Состояния
        public float Health = 100;
        public int CurrentXP = 0;
        public List<Weapon> Weapons;
        public int XPToNextLevel = 10;
        public int Level { get; set; } = 1;


        public Player(Vector2 startPosition)
        {
            PlayerPos = startPosition;
            Weapons = new List<Weapon>();
            Weapons.Add(new EnergyStaff());
            Weapons.Add(new VoidStaff());
            Weapons.Add(new FireStaff());
            InitializeUpgrades();
        }

        //Стрельба
        public void ReduceCooldowns(float deltaTime)
        {
            foreach (var weapon in Weapons)
            {
                weapon.ReduceCooldown(deltaTime, AttackSpeed);
            }
        }

        public void ShootAll(List<Projectile> projectiles, Vector2 direction)
        {
            foreach (var weapon in Weapons)
            {
                if (weapon is EnergyStaff staff)
                {
                    staff.Shoot(PlayerPos, direction, projectiles, DamageMultiplier);
                }
                else if (weapon is FireStaff fireStaff)
                {
                    fireStaff.Shoot(PlayerPos, direction, projectiles, DamageMultiplier);
                }
            }
        }

        //Посох бездны
        public void ActivateVoidStaff(List<Enemy> enemies)
        {
            foreach (var weapon in Weapons)
            {
                if (weapon is VoidStaff staff)
                {
                    staff.TryActivate(PlayerPos, enemies);
                }
            }
        }

        public void UpdateVoidStaffVisual(float deltaTime)
        {
            foreach (var weapon in Weapons)
            {
                if (weapon is VoidStaff staff)
                {
                    staff.UpdateVisual(deltaTime);
                }
            }
        }
        //Клавиатура
        public void Move(KeyboardState keyboardState, int screenWidth, int screenHeight, float deltaTime)
        {
            var move = Vector2.Zero;

            if (keyboardState.IsKeyDown(Keys.W)) move.Y -= 1;
            if (keyboardState.IsKeyDown(Keys.A)) move.X -= 1;
            if (keyboardState.IsKeyDown(Keys.S)) move.Y += 1;
            if (keyboardState.IsKeyDown(Keys.D)) move.X += 1;

            if (move != Vector2.Zero)
            {
                move.Normalize();
                PlayerPos += move * PlayerSpeed * deltaTime;
                PlayerPos.X = Math.Clamp(PlayerPos.X, 15, screenWidth - 15);
                PlayerPos.Y = Math.Clamp(PlayerPos.Y, 15, screenHeight - 15);
            }
        }

        //Урон
        public void TakeDamage(Enemy enemy)
        {
            Health -= Math.Max(1, enemy.Damage - DamageBlock);
            if (Health < 0) Health = 0;
        }

        //Регенерация
        public void Regenerate(float deltaTime)
        {
            _regenTimer += deltaTime;
            if (_regenTimer >= _regenInterval)
            {
                _regenTimer = 0;
                Health = Math.Min(Health + Regeneration, MaxHealth);
            }
        }

        //Опыт
        public void LevelUp()
        {
            Level++;
        }

        private void InitializeUpgrades()
        {
            _allUpgrades = new List<StatUpgrade>
            {
                new StatUpgrade("Крепкое тело", "+25 к макс. HP", 25, StatType.MaxHealth),
                new StatUpgrade("Зелье скорости", "+25 к скорости", 25, StatType.MovementSpeed),
                new StatUpgrade("Мастер заклинаний", "+20% урона", 0.2f, StatType.DamageBoost),
                new StatUpgrade("Быстрое заживление", "+2 HP/сек", 2, StatType.Regeneration),
                new StatUpgrade("Магический щит", "+2 блок урона", 2, StatType.DamageBlock),
                new StatUpgrade("Быстрый маг", "+15% скорости атаки", 0.15f, StatType.AttackSpeed),
            };
        }


        public List<StatUpgrade> GetRandomUpgrades(int count)
        {
            return _allUpgrades.OrderBy(x => _rand.Next()).Take(count).ToList();
        }

        public void ApplyUpgrade(StatUpgrade upgrade)
        {
            switch (upgrade.Type)
            {
                case StatType.MaxHealth:
                    MaxHealth += upgrade.Value;
                    Health += upgrade.Value;
                    break;
                case StatType.MovementSpeed:
                    PlayerSpeed += upgrade.Value;
                    break;
                case StatType.DamageBoost:
                    DamageMultiplier += upgrade.Value;
                    break;
                case StatType.Regeneration:
                    Regeneration += upgrade.Value;
                    break;
                case StatType.DamageBlock:
                    DamageBlock += (int)upgrade.Value;
                    break;
                case StatType.AttackSpeed:
                    AttackSpeed += upgrade.Value;
                    break;
            }
        }
    }

}
