using System;

namespace DIHORAK
{
    class FacelessChild : Enemy
    {
        public FacelessChild() : base("Faceless Child", 18, 4, 10) { }

        public override void PerformTurn(ref int playerHP)
        {
            int damage = Attack + 3;
            playerHP -= damage;
            Console.WriteLine("\n" + Name + " stares cold-heartedly into your soul! (Special Ability)");
            Console.WriteLine(Name + " dealt " + damage + " fear damage!");
        }
    }
}