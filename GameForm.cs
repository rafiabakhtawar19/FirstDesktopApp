using EZInput;
using FirstDesktopApp.Movements;
using FirstDesktopApp.Properties;
using GameFrameWork;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GameFrameWork
{
    public partial class GameForm : Form
    {
        public class Star
        {
            public float X;
            public float Y;
            public float Speed;
            public int Size;
            public Color Color;

            public Star(Random rand, int screenWidth, int screenHeight)
            {
                X = rand.Next(0, screenWidth);
                Y = rand.Next(0, screenHeight);
                Size = rand.Next(1, 4);
                Speed = (float)(rand.NextDouble() * 3 + 1);
                Color = Color.White;
            }

            public void Move(int width)
            {
                X += Speed;
                if (X > width) X = 0;
            }
        }

        private List<Star> stars = new List<Star>();
        private Random rand = new Random();

        Game game = new Game();
        PhysicsSystem physics = new PhysicsSystem();
        CollisionSystem collisions = new CollisionSystem();
        private System.Windows.Forms.Timer starTimer = new System.Windows.Forms.Timer();

        public GameForm()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(11, 13, 23);
            this.WindowState = FormWindowState.Maximized;

            // Stars initialization
            this.Layout += (s, e) =>
            {
                if (stars.Count == 0) // Sirf ek baar initialize karne ke liye
                {
                    for (int i = 0; i < 150; i++)
                    {
                        stars.Add(new Star(rand, this.Width, this.Height));
                    }
                }
            };

            // Timer 2 (Stars ke liye)
            starTimer.Interval = 20;
            starTimer.Tick += timer2_Tick;
            starTimer.Start();


            timer1.Interval = 20;
            timer1.Tick -= timer1_Tick_1;
            timer1.Tick += timer1_Tick_1;
            timer1.Start();

            Setting();
        }
        private void Setting()
        {
            this.BackColor = Color.FromArgb(10, 10, 30);

            // Player setup
            var player = new Player
            {
                Position = new PointF(100, 300),
                Size = new Size(80, 60),
                Sprite = Resources.playersprite,
                Movement = new KeyboardMovement(),
                IsActive = true
            };
            game.AddObject(player);

            // Enemy setup
            game.AddObject(new Enemy
            {
                Game = game,
                Position = new PointF(600, 300),
                Size = new Size(70, 70),
                Sprite = Resources.enemy,
                RotationSpeed = 4.0f,
                Velocity = new PointF(-2, 0),
                IsActive = true
            });
          
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // 1. Draw stars first
            foreach (var star in stars)
            {
                using (Brush b = new SolidBrush(star.Color))
                {
                    g.FillEllipse(b, star.X, star.Y, star.Size, star.Size);
                }
            }

            // 2. Draw game objects after stars
            game.Draw(g);

            base.OnPaint(e);
        }
        int fireDelay = 0;
        int enemySpawnDelay = 0;

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            // 1. Firing Logic with Delay (Har 10 ticks baad fire karega)
            if (fireDelay > 0) fireDelay--;

            var currentPlayer = game.Objects.OfType<Player>().FirstOrDefault();
            if (EZInput.Keyboard.IsKeyPressed(Key.Space) && fireDelay <= 0)
            {
                if (currentPlayer != null)
                {
                    Bullet b = new Bullet();

                    // center of player
                    float bulletX = currentPlayer.Position.X + (currentPlayer.Size.Width / 2) - (b.Size.Width / 2);
                    float bulletY = currentPlayer.Position.Y - b.Size.Height; // upar start

                    b.Position = new PointF(bulletX, bulletY);

                    game.AddObject(b);
                    fireDelay = 10;
                }
            }
            // Random enemy spawn
            if (enemySpawnDelay > 0)
                enemySpawnDelay--;
            else
            {
                Random rand = new Random();
                Enemy enemy = new Enemy()
                {
                    Game = game,
                    Position = new PointF(rand.Next(50, this.Width - 50), -60),

                    Size = new Size(70, 70),

                    Velocity = new PointF(
                        0f,
                        (float)(rand.NextDouble() * 1.5 + 1f) 
                    ),

                    Sprite = Resources.enemy,
                    IsActive = true
                };

                game.AddObject(enemy);
                enemySpawnDelay = 120; // spawn delay
            }



            // 2. Standard Updates
            game.Update(new GameTime());
            physics.Apply(game.Objects.ToList());

            // Collision check: Ye Bullet aur Enemy ke 'OnCollision' ko trigger karega
            collisions.Check(game.Objects.ToList());

            // Cleanup: IsActive = false wale objects (Bullet/Enemy) ko remove karega
            game.Cleanup();

            foreach (var obj in game.Objects)
            {
                if (obj.Animator != null) obj.Animator.Update();
            }

            Invalidate();
            if (currentPlayer != null && currentPlayer.Health <= 0)
            {
                MessageBox.Show("GAME OVER");
                timer1.Stop();
                starTimer.Stop();
            }
            UpdateHealthBar(); // har tick me progress bar refresh

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            foreach (var star in stars)
            {
                star.Move(this.Width);
            }
            this.Invalidate();
        }

        private void Healthbox_Click(object sender, EventArgs e) { }
        private void ScoreBox_Click(object sender, EventArgs e) { game.Update(new GameTime()); }


        private void GameForm_Load(object sender, EventArgs e)
        {
            
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
        public void UpdateHealthBar()
        {
            var player = game.Objects.OfType<Player>().FirstOrDefault();
            if (player != null)
            {
                progressBar1.Maximum = player.MaxHealth;
                progressBar1.Value = Math.Max(0, player.Health); // 0 se kam na ho
            }
        }

    }
}


