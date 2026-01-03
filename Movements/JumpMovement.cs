using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FirstDesktopApp.Movements
{
    public class JumpMovement : IMovement
    {
        int jumpStrength = 10;
        bool goingUp = true;

        public void Move(GameObject obj, GameTime gameTime)
        {
            if (goingUp)
            {
                obj.Y -= jumpStrength;
                if (obj.Y < 200) goingUp = false;
            }
            else
            {
                obj.Y += jumpStrength;
                if (obj.Y >= 350) goingUp = true;
            }
        }
    }

}
