using FirstDesktopApp.Properties;
using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork   
{
    public class EnemyBullet : GameObject
    {
        public EnemyBullet(PointF pos)
        {
            Position = pos;
            Size = new Size(10, 20);
            Velocity = new PointF(0, 5); // neeche
            Sprite = Resources.fire;
            IsActive = true;
        }

        public override void Update(GameTime gameTime)
        {
            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);

            if (Position.Y > Screen.PrimaryScreen.Bounds.Height)
                IsActive = false;
        }

        public override void OnCollision(GameObject other)
        {
            if (other is Player player)
            {
                player.Health -= 10;
                IsActive = false;

                // Optional: update progress bar
                GameForm form = Application.OpenForms.OfType<GameForm>().FirstOrDefault();
                form?.UpdateHealthBar();
            }
        }
    }

}
