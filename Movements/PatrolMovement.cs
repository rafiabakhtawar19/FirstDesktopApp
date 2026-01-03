using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    public class PatrolMovement : IMovement
    {
        int speed = 3;
        int direction = 1;
        Random rnd = new Random();

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.X += speed * direction;

            if (rnd.Next(0, 100) < 5)
                direction *= -1;
        }

        public void Move(GameObject gameObject)
        {
            throw new NotImplementedException();
        }
    }

}
