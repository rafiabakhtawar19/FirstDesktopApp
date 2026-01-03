using System.Drawing;
using System.Drawing;

using System.Drawing;

namespace GameFrameWork
{
    public class Enemy : GameObject
    {
        private int shootCooldown = 0;
        private const int SHOOT_DELAY = 40; // adjust (40–80)

        public float Angle { get; set; } = 0;
        public float RotationSpeed { get; set; } = 5.0f;
        public Game Game { get; set; }

        public Enemy() { }

        private void Shoot()
        {
            if (Game == null) return;

            EnemyBullet bullet = new EnemyBullet(
                new PointF(
                    Position.X + Size.Width / 2 - 5, // center
                    Position.Y + Size.Height
                )
            );

            Game.AddObject(bullet);
        }



        public override void Update(GameTime gameTime)
        {
            // Movement
            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);

       
            if (shootCooldown > 0)
                shootCooldown--;
            else
            {
                Shoot();             
                shootCooldown = SHOOT_DELAY;
            }

            // Screen se bahar
            if (Position.Y > Screen.PrimaryScreen.Bounds.Height)
                IsActive = false;
        }


        public override void Draw(Graphics g)
        {
            if (Sprite != null)
                g.DrawImage(Sprite, Position.X, Position.Y, Size.Width, Size.Height);
            else
                g.FillRectangle(Brushes.Red, Position.X, Position.Y, Size.Width, Size.Height);
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Bullet)
                IsActive = false; // player bullet hits enemy
        }
    }
}
