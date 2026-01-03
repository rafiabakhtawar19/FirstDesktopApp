using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GameFrameWork
{
    public class VerticalMovement : IMovement
    {
        private float upbound;
        private float downbound;
        private float speed = 2f;

        public VerticalMovement(float up, float down)
        {
            this.upbound = up;
            this.downbound = down;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Position = new PointF(obj.Position.X, obj.Position.Y + speed);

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

        public void Move(GameObject gameObject)
        {
            throw new NotImplementedException();
        }
    }



}
