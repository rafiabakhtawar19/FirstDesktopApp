using System.Drawing;
using static GameFrameWork.Bullet;
namespace GameFrameWork
{
    public class Player : GameObject
    {
        public int MaxHealth { get; set; } = 100;

        // Player ki health aur score
        public int Health { get; set; } = 100;
        public int Score { get; set; } = 0;

        public override void Update(GameTime gameTime)
        {
            // Keyboard ya automatic movement handle karein
            Movement?.Move(this, gameTime);

            // Base update Animator aur physics ko handle karta hai
            base.Update(gameTime);
        }

        public override void Draw(Graphics g)
        {
            // 1. Pehle rocket (sprite ya animation) draw karein
            base.Draw(g);

            // 2. Engine Exhaust (Flickering Flame Effect)
            // Ye effect rocket ke piche real-time animation create karega
            Random rnd = new Random();
            float flameHeight = rnd.Next(20, 40); // Random height taake aag hilti hui lage

            // Orange aur Red ka mix color
            using (Brush fireBrush = new SolidBrush(Color.FromArgb(220, Color.OrangeRed)))
            {
                // Flame position: Rocket ke bottom center mein
                float flameX = Position.X + (Size.Width / 2) - 10;
                float flameY = Position.Y + Size.Height - 10;

                g.FillEllipse(fireBrush, flameX, flameY, 20, flameHeight);
            }

            // Ek chota inner core (Yellow) zyada detail ke liye
            using (Brush coreBrush = new SolidBrush(Color.Yellow))
            {
                g.FillEllipse(coreBrush, Position.X + (Size.Width / 2) - 5,
                              Position.Y + Size.Height - 5, 10, flameHeight / 2);
            }
        }

        public override void OnCollision(GameObject other)
        {
            // Enemy se takrane par health kam hogi
            if (other is Enemy)
            {
                Health -= 10;
            }

            // PowerUp lene par health barhegi
            if (other is PowerUp)
            {
                Health += 20;
            }
        }
    }
}