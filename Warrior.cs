namespace CG_BTTHBuoi15
{
    public class Warrior : Character, IAttack
    {
        public Warrior(int id, string name, int hp, int attackPower)
        : base(id, name, hp, attackPower)
        {
        }

        public override void ShowInfo()
        {
            Console.WriteLine(
                $"[Warrior] ID: {Id} | Name: {Name} | HP: {HP} | Attack: {AttackPower}");
        }

        public void Attack(Character target)
        {
            target.HP -= AttackPower;

            Console.WriteLine(
                $"{Name} tấn công {target.Name} gây {AttackPower} sát thương!");

            if (target.HP < 0)
                target.HP = 0;
        }
    }
}
