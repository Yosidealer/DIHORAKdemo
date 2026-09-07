using System;

namespace DIHORAK
{
    class MemoryCrawler : Enemy
    {
        public MemoryCrawler() : base("Memory Crawler", 15, 3, 8) { }

        public override void PerformTurn(ref int playerHP)
        {
            playerHP -= Attack;
            Console.WriteLine("\n" + Name + " drains your corrupted memories! (Special Ability)");
            Console.WriteLine(Name + " dealt " + Attack + " damage!");
        }
    }
}