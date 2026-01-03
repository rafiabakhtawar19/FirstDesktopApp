using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameFrameWork
{
    public class AnimationComponent
    {
        private List<Rectangle> _frames = new List<Rectangle>();
        private int _currentFrameIndex = 0;
        private int _frameDelayCounter = 0;
        private int _frameDelay; // Kitne ticks baad frame badle ga

        public AnimationComponent(int frameCount, int width, int height, int row, int delay)
        {
            _frameDelay = delay;
            for (int i = 0; i < frameCount; i++)
            {
                // Sprite sheet se frame ka rectangle area nikalna
                _frames.Add(new Rectangle(i * width, row * height, width, height));
            }
        }

        // Ye method har game tick par call hota hai
        public void Update()
        {
            _frameDelayCounter++;
            if (_frameDelayCounter >= _frameDelay)
            {
                _currentFrameIndex = (_currentFrameIndex + 1) % _frames.Count;
                _frameDelayCounter = 0;
            }
        }

        // Current frame ka rectangle return karta hai drawing ke liye
        public Rectangle GetCurrentFrame()
        {
            if (_frames.Count == 0) return Rectangle.Empty;
            return _frames[_currentFrameIndex];
        }
    }
}

