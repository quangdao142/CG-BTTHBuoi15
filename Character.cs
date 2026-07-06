namespace CG_BTTHBuoi15
{
    public abstract class Character
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int HP { get; set; }
        public int AttackPower { get; set; }

        public Character(int id, string name, int hp, int attackPower)
        {
            Id = id;
            Name = name;
            HP = hp;
            AttackPower = attackPower;
        }

        public abstract void ShowInfo();
    }
}
