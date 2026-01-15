public class Animal
{
    // Fields
    public string name;
    public string color;
    public string favoriteFood;

    // Constructor
    public Animal(string name, string color, string favoriteFood)
    {
        this.name = name;
        this.color = color;
        this.favoriteFood = favoriteFood;
    }

    // Methods
    public void Eat()
    {
        Console.WriteLine($"{name} is eating {favoriteFood}.");
    }

    public virtual void Speak()
    {
        Console.WriteLine($"{name} makes a sound.");
    }

    public void Sleep()
    {
        Console.WriteLine($"{name} is sleeping.");
    }
}
