namespace CG_BTTHBuoi15
{
    public class Archer : Character, IAttack
    {
        public Archer(int id, string name, int hp, int attackPower)
        : base(id, name, hp, attackPower)
        {
        }

        public override void ShowInfo()
        {
            Console.WriteLine(
                $"[Archer ] ID: {Id} | Name: {Name} | HP: {HP} | Attack: {AttackPower}");
        }

        public void Attack(Character target)
        {
            target.HP -= AttackPower;

            Console.WriteLine(
                $"{Name} bắn tên vào {target.Name} gây {AttackPower} sát thương!");

            if (target.HP < 0)
                target.HP = 0;
        }
    }
}
