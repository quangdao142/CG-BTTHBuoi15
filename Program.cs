using CG_BTTHBuoi15;

Character[] characters = new Character[100];

int count = 0;
int nextId = 1;

while (true)
{
    Console.WriteLine("\nARMY MANAGER");
    Console.WriteLine("1. Thêm Warrior");
    Console.WriteLine("2. Thêm Archer");
    Console.WriteLine("3. Hiển thị danh sách");
    Console.WriteLine("4. Tấn công");
    Console.WriteLine("5. Thoát");
    Console.WriteLine("------------------------");
    Console.Write("Lựa chọn: ");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddWarrior();
            break;

        case "2":
            AddArcher();
            break;

        case "3":
            ShowAll();
            break;

        case "4":
            Battle();
            break;

        case "5":
            Console.WriteLine("Thoát chương trình");
            return;

        default:
            Console.WriteLine("Lựa chọn không hợp lệ!");
            break;
    }
}

void AddWarrior()
{
    Console.Write("Tên Warrior: ");
    string name = Console.ReadLine();

    Console.Write("HP: ");
    int hp = int.Parse(Console.ReadLine());

    Console.Write("Attack: ");
    int attack = int.Parse(Console.ReadLine());

    characters[count] = new Warrior(nextId, name, hp, attack);

    count++;
    nextId++;

    Console.WriteLine("Đã thêm Warrior!");
}

void AddArcher()
{
    Console.Write("Tên Archer: ");
    string name = Console.ReadLine();

    Console.Write("HP: ");
    int hp = int.Parse(Console.ReadLine());

    Console.Write("Attack: ");
    int attack = int.Parse(Console.ReadLine());

    characters[count] = new Archer(nextId, name, hp, attack);

    count++;
    nextId++;

    Console.WriteLine("Đã thêm Archer!");
}

void ShowAll()
{
    if (count == 0)
    {
        Console.WriteLine("Danh sách trống!");
        return;
    }

    Console.WriteLine("\nDANH SÁCH NHÂN VẬT");

    for (int i = 0; i < count; i++)
    {
        characters[i].ShowInfo();
    }
}

void Battle()
{
    if (count < 2)
    {
        Console.WriteLine("Cần ít nhất 2 nhân vật!");
        return;
    }

    ShowAll();

    Console.Write("\nNhập ID người tấn công: ");
    int attackerId = int.Parse(Console.ReadLine());

    Console.Write("Nhập ID mục tiêu: ");
    int targetId = int.Parse(Console.ReadLine());

    Character attacker = null;
    Character target = null;

    for (int i = 0; i < count; i++)
    {
        if (characters[i].Id == attackerId)
            attacker = characters[i];

        if (characters[i].Id == targetId)
            target = characters[i];
    }

    if (attacker is IAttack fighter)
    {
        fighter.Attack(target);
    }

    Console.WriteLine($"HP còn lại của {target.Name}: {target.HP}");

    if (target.HP <= 0)
    {
        Console.WriteLine($"{target.Name} đã bị hạ gục!");
    }
}