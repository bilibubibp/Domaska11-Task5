using System;

class Pet
{
    private string name;
    private string type;
    private int hunger;

    public string Name { get { return name; } set { name = value; } }
    public string Type { get { return type; } set { type = value; } }

    public int Hunger
    {
        get { return hunger; }
        set
        {
            if (value >= 0 && value <= 100)
                hunger = value;
            else
                Console.WriteLine("Уровень голода должен быть от 0 до 100!");
        }
    }

    public Pet(string name, string type, int hunger)
    {
        this.name = name;
        this.type = type;
        this.Hunger = hunger;
    }

    public void Feed()
    {
        hunger = Math.Max(0, hunger - 10);
        Console.WriteLine($"{name} покормлен, уровень голода: {hunger}.");
    }

    public void Play()
    {
        hunger = Math.Min(100, hunger + 20);
        Console.WriteLine($"{name} поиграл, уровень голода: {hunger}.");
    }
}

class Program
{
    static void Main()
    {
        Pet pet = new Pet("Бобик", "собака", 0);
        pet.Play();
        pet.Feed();

        Console.ReadLine();
    }
}