using System.Drawing;
using FirstDesktopApp.Properties; // Ensure karein ke Resources ke liye sahi namespace hai

namespace GameFrameWork
{
    public class Bullet : GameObject
    {
        public Bullet()
        {
            // X ko 0 karny sy goli sidha uupar jaye gi
            // Y ko -15 kar dein (Negative Y ka matlab uupar jana hota hai)
            Velocity = new PointF(0, -15);
            Size = new Size(25, 25); 
            Sprite = Resources.fire;
            IsActive = true;
        }

        public override void Update(GameTime gameTime)
        {
            // Base update position ko velocity ke mutabiq update karega
            base.Update(gameTime);

            // Agar goli screen se bahar nikal jaye to deactivate kar dein
            // 'this.Width' use karna behtar hai lekin 1500 safe limit hai
            if (Position.X > 1500)
                IsActive = false;
        }

        public override void Draw(Graphics g)
        {
            if (Sprite != null)
            {
                // Bullet ki image draw karein
                g.DrawImage(Sprite, new RectangleF(Position, Size));
            }
            else
            {
                // Backup: Agar image na mile to yellow ellipse dikhaye
                g.FillEllipse(Brushes.Yellow, Bounds);
            }
        }

        public override void OnCollision(GameObject other)
        {
            // Agar bullet Enemy (Asteroid) se takraye
            if (other is Enemy)
            {
                this.IsActive = false;   // Goli khatam
                other.IsActive = false;  // Dushman (Enemy) khatam
            }
        }
    }
}