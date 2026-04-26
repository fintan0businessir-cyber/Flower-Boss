using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FlowerBoss
{
    public class FlowerProperties
    {
        public float health = 1400;
        private Level.Mode mode;
        public char[] currentPhase = { 'E', 'J', 'J', 'E', 'J','J', 'E', 'J' };
        public char[] phaseTwo = { 'J', 'E', 'J', 'B', 'U', 'J', 'E', 'J', 'U', 'B', 'J','J', 'E' };
        public char[] phaseThree = { 'T', 'J', 'J', 'J', 'E', 'J', 'B','J', 'J', 'J', 'U', 'J', 'E', 'E', 'T', 'J', 'J', 'U', 'B', 'J','J', 'E' };
        public char[] phaseFour = { 'T', 'J','E', 'B', 'P','J', 'U','E', 'E', 'T','J', 'U', 'B', 'J', 'P','E' };
        public int delay = 25;
        public float bulletspeed = 9;
        public float Speed = 1;
        public float groundY = -277;
        public int trainEyeCount = 12;
        public FlowerProperties(Level.Mode m)
        {
            this.mode = m;
        }
    }
}
