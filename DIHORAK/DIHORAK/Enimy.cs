using System;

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

        // Virtuele methode voor de unieke ability (Polymorphism)
        public virtual void PerformTurn(ref int playerHP)
        {
            playerHP -= Attack;
            Console.WriteLine("\n" + Name + " dealt " + Attack + " damage!");
        }
    }
}