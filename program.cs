
enum SkillType { TransformToSukuna, CallShinigami, DivergentFist, BlackFlash, ToadSummon, RabbitEscape, Heal }


interface ICursedTechnique
{
    void Activate(Character target);
}

record TechniqueInfo(string Name, int Damage, int EnergyCost, SkillType Skill);

class NotEnoughEnergyException : Exception
{
    public NotEnoughEnergyException(string message) : base(message) { }
}


abstract class Character
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }  
    public int CursedEnergy { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public List<TechniqueInfo> Techniques { get; set; }

    public Character(string name, int health, int cursedEnergy, int attack, int defense)
    {
        Name = name;
        Health = health;
        MaxHealth = health; 
        CursedEnergy = cursedEnergy;
        Attack = attack;
        Defense = defense;
        Techniques = new List<TechniqueInfo>();
    }

    public virtual void AttackTarget(Character target, int damageMultiplier = 1)  
    {
        int damage = (Attack * damageMultiplier) - target.Defense;
        if (damage < 0) damage = 0;
        Console.WriteLine($"{Name} атакует {target.Name} и наносит {damage} урона!");
        target.Health -= damage;
        Console.WriteLine($"{target.Name} имеет {target.Health} здоровья.");
        if (target.Health < 0)
        {
            target.Health = 0; 
        }
    }


    public abstract void UseSkill(SkillType skillType, Character target);


    public void Heal(int amount)
    {
        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth; 
        }
        Console.WriteLine($"{Name} восстанавливает {amount} здоровья. Текущее здоровье: {Health}");
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public override string ToString()
    {
        return $"Имя: {Name}, Здоровье: {Health}, Энергия: {CursedEnergy}, Атака: {Attack}, Защита: {Defense}";
    }

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        {
            return false;
        }

        Character other = (Character)obj;
        return (Name == other.Name) && (Health == other.Health) && (CursedEnergy == other.CursedEnergy) && (Attack == other.Attack) && (Defense == other.Defense);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name, Health, CursedEnergy, Attack, Defense);
    }
}


class DivergentFist : ICursedTechnique
{
    public void Activate(Character target)
    {
        Console.WriteLine("Использована техника Расширение территорий");
    }
}

class ItadoriYuji : Character
{
    private readonly DivergentFist divergentFist = new DivergentFist();

    public ItadoriYuji() : base("Юдзи Итадори", 150, 450, 25, 15)
    {
        Techniques.Add(new TechniqueInfo("Расширение территорий", 50, 20, SkillType.DivergentFist));
        Techniques.Add(new TechniqueInfo("Черная молния", 80, 30, SkillType.BlackFlash));
        Techniques.Add(new TechniqueInfo("Лечение", 30, 40, SkillType.Heal)); 
    }

    public override void UseSkill(SkillType skillType, Character target)
    {
        try
        {
            switch (skillType)
            {
                case SkillType.TransformToSukuna:
                    if (CursedEnergy >= 20)
                    {
                        Console.WriteLine($"{Name} обращается в Сукуну! Время вызывать Годжо!");
                        int damage = 4000 - target.Defense;
                        if (damage < 0) damage = 0;
                        target.Health -= damage;
                        CursedEnergy -= 20;
                        Console.WriteLine($"{target.Name} получает {damage} урона. У {Name} осталось {CursedEnergy} проклятой энергии.");
                        Console.WriteLine($"{target.Name} имеет {target.Health} здоровья.");
                    }
                    else
                    {
                        throw new NotEnoughEnergyException($"{Name} недостаточно энергии для трансформации!");
                    }
                    break;
                case SkillType.DivergentFist:
                    UseTechnique(skillType, target);
                    break;
                case SkillType.BlackFlash:
                    UseTechnique(skillType, target, 2); 
                    break;
                case SkillType.Heal:
                    if (CursedEnergy >= 40)
                    {
                        Heal(30);
                        CursedEnergy -= 40;
                        Console.WriteLine($"{Name} использовал Лечение. Осталось {CursedEnergy} энергии.");
                    }
                    else
                    {
                        throw new NotEnoughEnergyException($"{Name} недостаточно энергии для исцеления!");
                    }
                    break;
                default:
                    Console.WriteLine($"{Name} попытался использовать {skillType}, но ничего не произошло.");
                    break;
            }
        }
        catch (NotEnoughEnergyException e)
        {
            Console.WriteLine(e.Message);
        }
    }


    private void UseTechnique(SkillType skillType, Character target, int damageMultiplier = 1)
    {
        TechniqueInfo? technique = Techniques.FirstOrDefault(t => t.Skill == skillType);
        if (technique != null && CursedEnergy >= technique.EnergyCost)
        {
            Console.WriteLine($"{Name} использует {technique.Name}!");
            AttackTarget(target, damageMultiplier); 
            CursedEnergy -= technique.EnergyCost;
            Console.WriteLine($"{Name} потратил {technique.EnergyCost} энергии.  Осталось {CursedEnergy} проклятой энергии.");

        }
        else
        {
            throw new NotEnoughEnergyException($"{Name} недостаточно энергии для использования {skillType}!");
        }
    }
}

class MegumiFusiguro : Character
{
    public MegumiFusiguro() : base("Мегуми Фушигуро", 250, 350, 10, 30)
    {
        Techniques.Add(new TechniqueInfo("Nue", 150, 30, SkillType.CallShinigami));
        Techniques.Add(new TechniqueInfo("Техника Десяти Теней", 40, 25, SkillType.ToadSummon));
        Techniques.Add(new TechniqueInfo("Теневой Сад Химер", 20, 15, SkillType.RabbitEscape));
        Techniques.Add(new TechniqueInfo("Лечение", 25, 35, SkillType.Heal));  
    }

    public override void UseSkill(SkillType skillType, Character target)
    {
        try
        {
            switch (skillType)
            {
                case SkillType.CallShinigami:
                    UseTechnique(skillType, target);
                    break;
                case SkillType.ToadSummon:
                    UseTechnique(skillType, target);
                    break;
                case SkillType.RabbitEscape:
                    UseTechnique(skillType, target);
                    break;
                case SkillType.Heal:
                    if (CursedEnergy >= 35)
                    {
                        Heal(25);
                        CursedEnergy -= 35;
                        Console.WriteLine($"{Name} использовал Лечение. Осталось {CursedEnergy} энергии.");
                    }
                    else
                    {
                        throw new NotEnoughEnergyException($"{Name} недостаточно энергии для исцеления!");
                    }
                    break;
                default:
                    Console.WriteLine($"{Name} попытался использовать {skillType}, но ничего не произошло.");
                    break;
            }
        }
        catch (NotEnoughEnergyException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    private void UseTechnique(SkillType skillType, Character target)
    {
        TechniqueInfo? technique = Techniques.FirstOrDefault(t => t.Skill == skillType);
        if (technique != null && CursedEnergy >= technique.EnergyCost)
        {
            Console.WriteLine($"{Name} использует {technique.Name}!");
            AttackTarget(target); 
            CursedEnergy -= technique.EnergyCost;
            Console.WriteLine($"{Name} потратил {technique.EnergyCost} энергии.  Осталось {CursedEnergy} проклятой энергии.");
        }
        else
        {
            throw new NotEnoughEnergyException($"{Name} недостаточно энергии для использования {skillType}!");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        ItadoriYuji yuji = new ItadoriYuji();
        MegumiFusiguro megumi = new MegumiFusiguro();

        Console.WriteLine("Сражение началось!");
        Console.WriteLine($"Бойцы: \n{yuji}\n{megumi}");

        while (yuji.IsAlive() && megumi.IsAlive())
        {
            // Ход Юдзи
            Console.WriteLine("\nХод Юдзи Итадори:");
            Console.WriteLine("1. Атака");
            Console.WriteLine("2. Divergent Fist");
            Console.WriteLine("3. Black Flash");
            Console.WriteLine("4. Трансформироваться в Сукуну (очень опасно!)");
            Console.WriteLine("5. Heal");
            Console.Write("Выберите действие: ");
            string choice = Console.ReadLine();

            SkillType yujiChoice = SkillType.DivergentFist; 
            switch (choice)
            {
                case "1":
                    yuji.AttackTarget(megumi);
                    continue;
                case "2":
                    yujiChoice = SkillType.DivergentFist;
                    break;
                case "3":
                    yujiChoice = SkillType.BlackFlash;
                    break;
                case "4":
                    yujiChoice = SkillType.TransformToSukuna;
                    break;
                case "5":
                    yujiChoice = SkillType.Heal;
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Юдзи пропускает ход.");
                    continue;
            }
            yuji.UseSkill(yujiChoice, megumi);
            if (!megumi.IsAlive()) break;


    
            Console.WriteLine("\nХод Мегуми Фушигуро:");
            Console.WriteLine("1. Атака");
            Console.WriteLine("2. Nue");
            Console.WriteLine("3. Toad Summon");
            Console.WriteLine("4. Rabbit Escape");
            Console.WriteLine("5. Heal");
            Console.Write("Выберите действие: ");
            choice = Console.ReadLine();

            SkillType megumiChoice = SkillType.CallShinigami; 
            switch (choice)
            {
                case "1":
                    megumi.AttackTarget(yuji);
                    continue;
                case "2":
                    megumiChoice = SkillType.CallShinigami;
                    break;
                case "3":
                    megumiChoice = SkillType.ToadSummon;
                    break;
                case "4":
                    megumiChoice = SkillType.RabbitEscape;
                    break;
                case "5":
                    megumiChoice = SkillType.Heal;
                    break;
                default:
                    Console.WriteLine("Неверный ввод. Мегуми пропускает ход.");
                    continue;
            }
            megumi.UseSkill(megumiChoice, yuji);
            if (!yuji.IsAlive()) break;

        }

        if (yuji.IsAlive()) { Console.WriteLine($"\n{yuji.Name} победил!"); }
        else { Console.WriteLine($"\n{megumi.Name} победил!"); }

        Console.WriteLine("Игра окончена!");
        Console.ReadKey();
    }
}
