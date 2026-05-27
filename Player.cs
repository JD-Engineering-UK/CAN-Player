using System;
using System.Collections.Generic;
using System.Text;

namespace CAN_Player
{
    internal class Player
    {
        public int duration { get; private set; }
        public Player() { 

        }

        public void LoadFile(string filePath)
        {
            Thread.Sleep(2000);
        }
    }
}
