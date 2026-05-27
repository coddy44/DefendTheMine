using System;
using System.Collections.Generic;
using DefendTheMine.Entities;
using DefendTheMine.Entities.Weapons;
using DefendTheMine.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DefendTheMine.Core
{
    public class Game1 : Game
    {
        // Техническое
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Texture2D _pixel;
        private Random _rand = new();
        private SpriteFont _font;
        private Texture2D _card;
        private KeyboardState _prevKeyboard;
        private List<Explosion> _explosions = new();
        private List<SpawnWarning> _spawnWarnings = new();

        // Состояние игры
        private enum GameState { Playing, LevelUp }
        private GameState _currentState = GameState.Playing;
        private bool _gameState = true;
        private List<StatUpgrade> _currentUpgrades;

        // Враги
        private List<Enemy> _enemies = new();
        private float _enemyDamage = 5f;
        private float _enemyHealth = 10f;
        private int _enemySpawnCounter = 0; 

        // Игрок
        private Player _player;
        private bool _isInvulnerable = false;
        private float _vulnerabilityDuration = 0;

        // Оружие
        private List<Projectile> _projectiles = new();

        // Опыт
        private List<ExperienceGem> _experienceGems = new();

        // Волны
        private float _waveDuration = 20;
        public float _waveTimer = 0;
        private int _wavenumber = 1;
        private float _spawnDuration = 0.8f;
        private float _spawnTimer = 0;
        private float _breakDuration = 5;
        private float _breakTimer = 0;
        private bool _isBreak = false;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = false;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferWidth = GraphicsDevice.DisplayMode.Width;
            _graphics.PreferredBackBufferHeight = GraphicsDevice.DisplayMode.Height;
            _graphics.IsFullScreen = true;
            _graphics.ApplyChanges();
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _waveTimer = 0;
            _breakTimer = 0;
            _isBreak = false;
            _wavenumber = 1;
            _font = Content.Load<SpriteFont>("Font");
            _card = Content.Load<Texture2D>("card");
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _player = new Player(new Vector2(
                _graphics.PreferredBackBufferWidth / 2,
                _graphics.PreferredBackBufferHeight / 2
            ));
            _pixel = new Texture2D(GraphicsDevice, 1, 1);
            _pixel.SetData(new[] { Color.White });
        }

        protected override void Update(GameTime gameTime)
        {
            var deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            var kbd = Keyboard.GetState();
            if (kbd.IsKeyDown(Keys.Escape))
                Exit();
            if (_player.Health <= 0)
                _gameState = false;
            if (!_gameState)
            {
                HandleGameOver(kbd);
                _prevKeyboard = kbd;
                return;
            }
            if (_currentState == GameState.LevelUp)
            {
                HandleLevelUpInput(kbd);
                _prevKeyboard = kbd;
                return;
            }
            UpdateGame(deltaTime, kbd);
            _prevKeyboard = kbd;
            base.Update(gameTime);
        }

        private void HandleGameOver(KeyboardState kbd)
        {
            if (kbd.IsKeyDown(Keys.R))
            {
                _player = new Player(new Vector2(
                    _graphics.PreferredBackBufferWidth / 2,
                    _graphics.PreferredBackBufferHeight / 2
                ));
                _enemies.Clear();
                _projectiles.Clear();
                _experienceGems.Clear();
                _gameState = true;
                _currentState = GameState.Playing;
                _explosions.Clear();
                _spawnWarnings.Clear();
                _enemySpawnCounter = 0;
            }
        }

        private void HandleLevelUpInput(KeyboardState kbd)
        {
            if (kbd.IsKeyDown(Keys.D1) && _prevKeyboard.IsKeyUp(Keys.D1))
                ApplyUpgradeAndResume(0);
            else if (kbd.IsKeyDown(Keys.D2) && _prevKeyboard.IsKeyUp(Keys.D2))
                ApplyUpgradeAndResume(1);
            else if (kbd.IsKeyDown(Keys.D3) && _prevKeyboard.IsKeyUp(Keys.D3))
                ApplyUpgradeAndResume(2);
        }

        private void ApplyUpgradeAndResume(int index)
        {
            _player.ApplyUpgrade(_currentUpgrades[index]);
            _currentState = GameState.Playing;
        }

        private void UpdateGame(float deltaTime, KeyboardState kbd)
        {
            int screenW = _graphics.PreferredBackBufferWidth;
            int screenH = _graphics.PreferredBackBufferHeight;
            UpdatePlayer(deltaTime, kbd, screenW, screenH);
            UpdateEnemies(deltaTime, screenW, screenH);
            UpdateCombat(deltaTime, screenW, screenH);
            UpdateExperience(deltaTime);
            UpdateRegeneration(deltaTime);
            CheckLevelUp();
            //взрывы
            for (int i = _explosions.Count - 1; i >= 0; i--)
            {
                _explosions[i].Update(deltaTime);
                if (!_explosions[i].IsActive)
                    _explosions.RemoveAt(i);
            }
            //предупреждения о спавне
            for (int i = _spawnWarnings.Count - 1; i >= 0; i--)
            {
                _spawnWarnings[i].Update(deltaTime);

                if (_spawnWarnings[i].IsReady)
                {
                    var w = _spawnWarnings[i];
                    _enemies.Add(new Enemy(w.Position, w.EnemyDamage, w.EnemyHealth));
                    _spawnWarnings.RemoveAt(i);
                }
            }
        }

        private void UpdatePlayer(float deltaTime, KeyboardState kbd, int screenW, int screenH)
        {
            _player.Move(kbd, screenW, screenH, deltaTime);
        }

        private void UpdateEnemies(float deltaTime, int screenW, int screenH)
        {
            SpawnEnemies(deltaTime, screenW, screenH);
            MoveEnemies(deltaTime);
            CheckPlayerCollision(deltaTime);
            UpdateWave(deltaTime);
        }


        private void UpdateWave(float deltaTime)
        {
            if (_isBreak && _enemies.Count == 0)
            {
                _breakTimer += deltaTime;

                if (_breakTimer >= _breakDuration)
                {
                    _wavenumber += 1;
                    _breakTimer = 0;
                    _isBreak = false;
                    _waveTimer = 0;
                    _spawnTimer = 0;  
                }
            }
            else
            {
                _waveTimer += deltaTime;

                if (_waveTimer >= _waveDuration)
                {
                    _waveTimer = 0;
                    _waveDuration = Math.Min(60, _waveDuration + 5);
                    _isBreak = true;
                    _breakTimer = 0;
                }
            }
        }

        private void SpawnEnemies(float deltaTime, int screenW, int screenH)
        {
            _spawnTimer += deltaTime;
            if (_spawnTimer > _spawnDuration && !_isBreak)
            {
                _spawnTimer = 0;
                _enemySpawnCounter++;
                if (_enemySpawnCounter >= 7)
                {
                    _enemySpawnCounter = 0;
                    SpawnEnemyGroup(screenW, screenH);
                }
                else
                {
                    SpawnSingleEnemy(screenW, screenH);
                }
            }
        }

        private void SpawnSingleEnemy(int screenW, int screenH)
        {
            float x = _rand.Next(50, screenW - 50);
            float y = _rand.Next(50, screenH - 50);
            float damage = _enemyDamage + (_wavenumber - 1) * 3;
            float health = _enemyHealth + (_wavenumber - 1) * 6;
            _spawnWarnings.Add(new SpawnWarning(new Vector2(x, y), damage, health));
        }

        private void SpawnEnemyGroup(int screenW, int screenH)
        {
            float centerX = _rand.Next(80, screenW - 80);
            float centerY = _rand.Next(80, screenH - 80);
            float damage = _enemyDamage + (_wavenumber - 1) * 3;
            float health = _enemyHealth + (_wavenumber - 1) * 6;
            for (int i = 0; i < 5; i++)
            {
                float offsetX = (float)(_rand.NextDouble() * 240 - 120);
                float offsetY = (float)(_rand.NextDouble() * 240 - 120);
                Vector2 pos = new Vector2(centerX + offsetX, centerY + offsetY);

                _spawnWarnings.Add(new SpawnWarning(pos, damage, health));
            }
        }

        private void MoveEnemies(float deltaTime)
        {
            foreach (var enemy in _enemies)
            {
                enemy.MoveTowards(_player.PlayerPos, deltaTime);
                enemy.AvoidOtherEnemies(_enemies, deltaTime);
            }
        }

        private void CheckPlayerCollision(float deltaTime)
        {
            if (_isInvulnerable)
            {
                _vulnerabilityDuration += deltaTime;
                if (_vulnerabilityDuration > 0.3f)
                {
                    _vulnerabilityDuration = 0;
                    _isInvulnerable = false;
                }
            }

            foreach (var enemy in _enemies)
            {
                float dist = Vector2.Distance(_player.PlayerPos, enemy.Position);
                if (dist <= _player.Radius + enemy.Radius && !_isInvulnerable)
                {
                    _player.TakeDamage(enemy);
                    _isInvulnerable = true;
                    _vulnerabilityDuration = 0;
                    break;
                }
            }
        }

        private void UpdateCombat(float deltaTime, int screenW, int screenH)
        {
            UpdateWeaponCooldowns(deltaTime);
            ShootAtClosestEnemy();
            UpdateProjectiles(deltaTime, screenW, screenH);
            _player.ActivateVoidStaff(_enemies);
            _player.UpdateVoidStaffVisual(deltaTime);
        }

        private void UpdateWeaponCooldowns(float deltaTime)
        {
            foreach (var weapon in _player.Weapons)
                weapon.ReduceCooldown(deltaTime, _player.AttackSpeed);
        }

        private void ShootAtClosestEnemy()
        {
            if (_enemies.Count == 0) return;

            float minDist = float.MaxValue;
            int closestIndex = -1;

            for (int i = 0; i < _enemies.Count; i++)
            {
                float dist = Vector2.Distance(_enemies[i].Position, _player.PlayerPos);
                if (dist < minDist)
                {
                    minDist = dist;
                    closestIndex = i;
                }
            }

            var shootDir = _enemies[closestIndex].Position - _player.PlayerPos;
            if (shootDir != Vector2.Zero)
                shootDir.Normalize();
            _player.ShootAll(_projectiles, shootDir);
        }

        private void UpdateProjectiles(float deltaTime, int screenW, int screenH)
        {
            for (int i = _projectiles.Count - 1; i >= 0; i--)
            {
                var p = _projectiles[i];
                p.Move(deltaTime, screenW, screenH);

                if (!p.IsActive)
                {
                    _projectiles.RemoveAt(i);
                    continue;
                }

                for (int j = 0; j < _enemies.Count; j++)
                {
                    if (p.IsCollided(_enemies[j]))
                    {
                        if (p is Fireball fireball)
                        {
                            fireball.Explode(_enemies);
                            _explosions.Add(new Explosion(p.Position, fireball.ExplosionRadius));
                        }
                        else
                        {
                            _enemies[j].TakeDamage(p.Damage);
                        }
                        _projectiles.RemoveAt(i);
                        for (int k = _enemies.Count - 1; k >= 0; k--)
                        {
                            if (_enemies[k].Health <= 0)
                            {
                                _experienceGems.Add(new ExperienceGem(_enemies[k].Position));
                                _enemies.RemoveAt(k);
                            }
                        }

                        break;
                    }
                }
            }
        }

        private void UpdateExperience(float deltaTime)
        {
            for (int i = _experienceGems.Count - 1; i >= 0; i--)
            {
                var gem = _experienceGems[i];
                gem.MoveToPlayer(_player.PlayerPos, deltaTime);

                if (gem.IsCollected(_player.PlayerPos, _player.Radius))
                {
                    _experienceGems.RemoveAt(i);
                    _player.CurrentXP += 1;
                }
            }
        }

        private void UpdateRegeneration(float deltaTime)
        {
            if (_player.Health != _player.MaxHealth)
                _player.Regenerate(deltaTime);
        }

        private void CheckLevelUp()
        {
            if (_player.CurrentXP >= _player.XPToNextLevel)
            {
                _player.CurrentXP -= _player.XPToNextLevel;
                _player.LevelUp();
                _player.XPToNextLevel = (int)Math.Round(_player.XPToNextLevel * 1.2);

                _currentState = GameState.LevelUp;
                _currentUpgrades = _player.GetRandomUpgrades(3);
            }
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();

            DrawGameObjects();
            DrawUI();

            if (_currentState == GameState.LevelUp)
                DrawLevelUpMenu();

            if (!_gameState)
                DrawGameOverScreen();

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        private void DrawGameObjects()
        {
            DrawPlayer();
            DrawEnemies();
            DrawProjectiles();
            DrawExperienceGems();
            DrawVoidAura();
            DrawExplosions();
            DrawSpawnWarnings();
        }


        private void DrawPlayer()
        {
            _spriteBatch.Draw(_pixel, new Rectangle(
                (int)_player.PlayerPos.X - _player.Radius,
                (int)_player.PlayerPos.Y - _player.Radius,
                _player.Radius * 2, _player.Radius * 2),
                Color.Red);
        }

        private void DrawEnemies()
        {
            foreach (var enemy in _enemies)
            {
                _spriteBatch.Draw(_pixel, new Rectangle(
                    (int)enemy.Position.X - enemy.Radius,
                    (int)enemy.Position.Y - enemy.Radius,
                    enemy.Radius * 2, enemy.Radius * 2),
                    Color.DarkBlue);
            }
        }

        private void DrawProjectiles()
        {
            foreach (var p in _projectiles)
            {
                if (p is Fireball fireball)
                {
                    _spriteBatch.Draw(_pixel, new Rectangle(
                        (int)(p.Position.X - p.Radius),
                        (int)(p.Position.Y - p.Radius),
                        p.Radius * 2,
                        p.Radius * 2),
                        Color.OrangeRed);
                }
                else
                {
                    _spriteBatch.Draw(_pixel, new Rectangle(
                        (int)(p.Position.X - p.Radius),
                        (int)(p.Position.Y - p.Radius),
                        p.Radius * 2,
                        p.Radius * 2),
                        Color.Yellow);
                }
            }
        }

        private void DrawExperienceGems()
        {
            foreach (var gem in _experienceGems)
            {
                _spriteBatch.Draw(_pixel, new Rectangle(
                    (int)gem.Position.X - 4,
                    (int)gem.Position.Y - 4,
                    8, 8),
                    Color.Cyan);
            }
        }

        private void DrawVoidAura()
        {
            foreach (var weapon in _player.Weapons)
            {
                if (weapon is VoidStaff staff)
                {
                    float flash = staff.IsActive ? staff.VisualTimer / 0.3f : 0f;
                    Color auraColor = Color.Purple * (0.06f + flash * 0.35f);

                    int lines = 600;
                    for (int i = 0; i < lines; i++)
                    {
                        float angle = i * MathHelper.TwoPi / lines;
                        Vector2 end = _player.PlayerPos + new Vector2(
                            (float)Math.Cos(angle) * staff.Radius,
                            (float)Math.Sin(angle) * staff.Radius);

                        DrawLine(_spriteBatch, _pixel, _player.PlayerPos, end, auraColor);
                    }
                }
            }
        }

        private void DrawExplosions()
        {
            foreach (var exp in _explosions)
            {
                float alpha = exp.Timer / Explosion.Duration;
                Color outerColor = Color.OrangeRed * alpha * 0.5f;
                Color middleColor = Color.Orange * alpha * 0.6f;
                Color innerColor = Color.Yellow * alpha * 0.7f;
                int lines = 300;
                for (int i = 0; i < lines; i++)
                {
                    float angle = i * MathHelper.TwoPi / lines;
                    Vector2 end = exp.Position + new Vector2(
                        (float)Math.Cos(angle) * exp.Radius,
                        (float)Math.Sin(angle) * exp.Radius);
                    DrawLine(_spriteBatch, _pixel, exp.Position, end, outerColor);
                }
                float middleRadius = exp.Radius * 0.6f;
                for (int i = 0; i < lines; i++)
                {
                    float angle = i * MathHelper.TwoPi / lines;
                    Vector2 end = exp.Position + new Vector2(
                        (float)Math.Cos(angle) * middleRadius,
                        (float)Math.Sin(angle) * middleRadius);
                    DrawLine(_spriteBatch, _pixel, exp.Position, end, middleColor);
                }
                float innerRadius = exp.Radius * 0.3f;
                for (int i = 0; i < lines; i++)
                {
                    float angle = i * MathHelper.TwoPi / lines;
                    Vector2 end = exp.Position + new Vector2(
                        (float)Math.Cos(angle) * innerRadius,
                        (float)Math.Sin(angle) * innerRadius);
                    DrawLine(_spriteBatch, _pixel, exp.Position, end, innerColor);
                }
            }
        }

        private void DrawSpawnWarnings()
        {
            foreach (var w in _spawnWarnings)
            {
                float alpha = w.Timer / SpawnWarning.Duration;
                float size = 12f;
                _spriteBatch.Draw(_pixel, new Rectangle(
                    (int)(w.Position.X - size / 2), (int)(w.Position.Y - size / 2),
                    (int)size, (int)size), Color.Red * alpha);
            }
        }
        private void DrawLine(SpriteBatch sb, Texture2D pixel, Vector2 start, Vector2 end, Color color)
        {
            Vector2 edge = end - start;
            float angle = (float)Math.Atan2(edge.Y, edge.X);

            sb.Draw(pixel,
                new Rectangle((int)start.X, (int)start.Y, (int)edge.Length(), 2),
                null,
                color,
                angle,
                Vector2.Zero,
                SpriteEffects.None,
                0);
        }

        private void DrawUI()
        {
            DrawHealthBar();
            DrawExperienceBar();
        }

        private void DrawHealthBar()
        {
            int barW = 200, barH = 20, barX = 10, barY = 10;

            _spriteBatch.Draw(_pixel, new Rectangle(barX, barY, barW, barH), Color.DarkRed);

            float percent = _player.Health / _player.MaxHealth;
            int fillW = (int)(barW * percent);

            _spriteBatch.Draw(_pixel, new Rectangle(barX, barY, fillW, barH), Color.Red);
            DrawRectangle(_spriteBatch, _pixel, new Rectangle(barX, barY, barW, barH), Color.White);
        }

        private void DrawExperienceBar()
        {
            int barW = 200, barH = 20, barX = 10, barY = 45;

            _spriteBatch.Draw(_pixel, new Rectangle(barX, barY, barW, barH), Color.DarkGreen);

            float percent = (float)_player.CurrentXP / _player.XPToNextLevel;
            int fillW = (int)(barW * percent);

            _spriteBatch.Draw(_pixel, new Rectangle(barX, barY, fillW, barH), Color.LimeGreen);
            DrawRectangle(_spriteBatch, _pixel, new Rectangle(barX, barY, barW, barH), Color.White);
        }

        private void DrawLevelUpMenu()
        {
            int screenW = _graphics.PreferredBackBufferWidth;
            int screenH = _graphics.PreferredBackBufferHeight;

            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, screenW, screenH), new Color(0, 0, 0, 200));

            string title = $"LEVEL UP! (Level {_player.Level})";
            Vector2 titleSize = _font.MeasureString(title);
            _spriteBatch.DrawString(_font, title, new Vector2(screenW / 2 - titleSize.X / 2, 60), Color.Gold);

            int cardW = 160, cardH = 220, spacing = 50;
            int totalW = cardW * 3 + spacing * 2;
            int startX = screenW / 2 - totalW / 2;
            int cardY = screenH / 2 - cardH / 2;

            for (int i = 0; i < 3; i++)
            {
                int cardX = startX + i * (cardW + spacing);
                var upgrade = _currentUpgrades[i];

                _spriteBatch.Draw(_card, new Rectangle(cardX, cardY, cardW, cardH), Color.White);

                Vector2 nameSize = _font.MeasureString(upgrade.Name);
                _spriteBatch.DrawString(_font, upgrade.Name, new Vector2(cardX + cardW / 2 - nameSize.X / 2, cardY + 40), Color.White);

                string valueText = upgrade.Type == StatType.DamageBoost || upgrade.Type == StatType.AttackSpeed
                    ? $"+{upgrade.Value * 100:0}%"
                    : $"+{upgrade.Value:0.##}";
                Vector2 valueSize = _font.MeasureString(valueText);
                _spriteBatch.DrawString(_font, valueText, new Vector2(cardX + cardW / 2 - valueSize.X / 2, cardY + 90), Color.LimeGreen);

                Vector2 descSize = _font.MeasureString(upgrade.Description);
                _spriteBatch.DrawString(_font, upgrade.Description, new Vector2(cardX + cardW / 2 - descSize.X / 2, cardY + 140), Color.LightGray);

                string key = $"[{i + 1}]";
                Vector2 keySize = _font.MeasureString(key);
                _spriteBatch.DrawString(_font, key, new Vector2(cardX + cardW / 2 - keySize.X / 2, cardY + 185), Color.Gold);
            }
        }

        private void DrawGameOverScreen()
        {
            string text1 = "GAME OVER";
            string text2 = "PRESS \"R\" TO RESTART";
            Vector2 size1 = _font.MeasureString(text1);
            Vector2 size2 = _font.MeasureString(text2);

            Vector2 pos1 = new Vector2(
                _graphics.PreferredBackBufferWidth / 2 - size1.X / 2,
                _graphics.PreferredBackBufferHeight / 2 - size1.Y);
            Vector2 pos2 = new Vector2(
                _graphics.PreferredBackBufferWidth / 2 - size2.X / 2,
                _graphics.PreferredBackBufferHeight / 2 - size2.Y / 4);

            _spriteBatch.DrawString(_font, text1, pos1, Color.Red);
            _spriteBatch.DrawString(_font, text2, pos2, Color.White);
        }

        private void DrawRectangle(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color)
        {
            sb.Draw(pixel, new Rectangle(rect.X, rect.Y, rect.Width, 1), color);
            sb.Draw(pixel, new Rectangle(rect.X, rect.Y + rect.Height - 1, rect.Width, 1), color);
            sb.Draw(pixel, new Rectangle(rect.X, rect.Y, 1, rect.Height), color);
            sb.Draw(pixel, new Rectangle(rect.X + rect.Width - 1, rect.Y, 1, rect.Height), color);
        }
    }
}