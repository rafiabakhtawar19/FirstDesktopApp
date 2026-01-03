using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDesktopApp.Movements
{
    public class AllMovement : IMovement
    {
        private float leftBound;
        private float rightBound;
        private float speed = 2f;

        private float upbound;
        private float downbound;

        public AllMovement(float left, float right,float up, float down)
        {
            leftBound = left;
            rightBound = right;
            this.upbound = up;
            this.downbound = down;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X + speed, obj.Position.Y);

            obj.Position = new PointF(obj.Position.X, obj.Position.Y + speed);

            if (obj.Position.X < leftBound)
            {
                obj.Position = new PointF(leftBound, obj.Position.Y);
                speed = Math.Abs(speed); // Move right
            }
            else if (obj.Position.X > rightBound)
            {
                obj.Position = new PointF(rightBound, obj.Position.Y);
                speed = -Math.Abs(speed); // Move left
            }
            if (obj.Position.Y < upbound)
            {
                obj.Position = new PointF(obj.Position.X, upbound);
                speed = Math.Abs(speed); // move down
            }
            else if (obj.Position.Y > downbound)
            {
                obj.Position = new PointF(obj.Position.X, downbound);
                speed = -Math.Abs(speed); // move up
            }

        }
    }
}

