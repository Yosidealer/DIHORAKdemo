using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIHORAK
{
    class Enemy
    {
        public string Name;
        public int HP;
        public int Attack;
        public int XPReward;

        public Enemy(string name, int hp, int attack, int xpReward)
        {
            Name = name;
            HP = hp;
            Attack = attack;
            XPReward = xpReward;
        }
    }
}