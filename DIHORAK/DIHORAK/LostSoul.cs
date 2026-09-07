using System;

namespace DIHORAK
{
    class LostSoul : Enemy
    {
        public LostSoul() : base("Lost Soul", 10, 2, 5) { }

        public override void PerformTurn(ref int playerHP)
        {
            int damage = Attack + 2;
            playerHP -= damage;
            Console.WriteLine("\n" + Name + " wails in agony! (Special Ability)");
            Console.WriteLine(Name + " dealt " + damage + " soul damage!");
        }
    }
}