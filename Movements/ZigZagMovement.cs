using GameFrameWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace FirstDesktopApp.Movements
{
    public class ZigZagMovement : IMovement
    {
        float angle = 0f;
        int speed;
        int amplitude;

        public ZigZagMovement(int speed, int amplitude)
        {
            this.speed = speed;
            this.amplitude = amplitude;
        }

        public void Move(GameObject obj, GameTime gameTime)
        {
            obj.Y -= speed;
            obj.X += (int)(Math.Sin(angle) * amplitude);
            angle += 0.1f;
        }

     
    }

}

