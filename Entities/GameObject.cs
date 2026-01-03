using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;

namespace GameFrameWork
{

    public class GameObject : IDrawable, IUpdatable, IMovable, ICollidable, IPhysicsObject
    {
        public int X;
        public int Y;
        public IMovement? Movement { get; set; }
        // Position of the object in the game world (encapsulated state)
        public PointF Position { get; set; }

        // Size of the object (width and height)
        // Used to compute the bounding box for collision detection (single responsibility: size responsibility)
        public SizeF Size { get; set; }

        // Velocity of the object (speed and direction)
        // Part of the IMovable contract and used by physics systems to update positions
        public PointF Velocity { get; set; } = PointF.Empty;

        // Whether this object is active (used for cleanup)
        public bool IsActive { get; set; } = true;

        // Physics related properties (optional)
        public bool HasPhysics { get; set; } = false;

        // Custom gravity 
        public float? CustomGravity { get; set; } = null;

        // Mark this object as a rigid body. When a rigid body collides, it should stop
        // (velocity will be cleared and physics disabled to prevent gravity from moving it).
        public bool IsRigidBody { get; set; } = false;

        // Optional sprite for rendering
        public Image? Sprite { get; set; } = null;

        // Bounds of the object for collision detection
        // Exposed as a computed property rather than stored state (keeps consistency)

        // Ye property humein animations chalane mein madad degi
        public AnimationComponent? Animator { get; set; }
        public RectangleF Bounds => new RectangleF(Position, Size);

        // Default update advances position by velocity.
        // Derived classes should call unless they fully replace movement behavior.
        // Demonstrates polymorphism and the Template Method pattern: derived types customize behavior.
        // Standard update for movements and physics
        public virtual void Update(GameTime gameTime)
        {
            // Update animation if animator exists
            Animator?.Update();

            // Apply movement logic if assigned
            Movement?.Move(this,gameTime);

            // Basic velocity movement
            Position = new PointF(Position.X + Velocity.X, Position.Y + Velocity.Y);
        }

        // Standard Draw method with Animation Support
        public virtual void Draw(Graphics graphics)
        {
            if (Sprite != null)
            {
                // Agar animator mojood hai to sirf current frame draw karo
                if (Animator != null)
                {
                    Rectangle srcRect = Animator.GetCurrentFrame();
                    graphics.DrawImage(Sprite, new RectangleF(Position, Size), srcRect, GraphicsUnit.Pixel);
                }
                else
                {
                    // Warna poori image draw karo
                    graphics.DrawImage(Sprite, Bounds);
                }
            }
            else
            {
                // Default rectangle agar sprite na ho
                using (Brush brush = new SolidBrush(Color.Gray))
                {
                    graphics.FillRectangle(brush, Bounds);
                }
            }
        }

        public virtual void OnCollision(GameObject other)
        {
            // Collision logic implementation for derived classes
        }
    }
}
