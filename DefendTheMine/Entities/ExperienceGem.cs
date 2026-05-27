using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace DefendTheMine.Entities
{
    public class ExperienceGem
    {
        public Vector2 Position;
        public ExperienceGem(Vector2 position)
        {
            Position = position;
        }

        public void MoveToPlayer(Vector2 playerPosition, float deltaTime)
        {
            var direction = playerPosition - Position;
            if (direction != Vector2.Zero && Vector2.Distance(playerPosition, Position) <= 200)
            {
                direction.Normalize();
                Position += direction * 500 * deltaTime;
            }
        }
        public bool IsCollected(Vector2 playerPosition, float playerRadius)
        {
            return Vector2.Distance(Position, playerPosition) < playerRadius;
        }
    }
}
