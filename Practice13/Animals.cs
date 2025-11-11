namespace Practice13;

public class Animal
{
    public string Species { get; protected set; }
    public int Age { get; protected set; }
    public string Habitat { get; protected set; }
    public string Diet { get; protected set; }

    public Animal(string species, int age, string habitat, string diet)
    {
        Species = species;
        Age = age;
        Habitat = habitat;
        Diet = diet;
    }

    public virtual void Feed()
    {
        Console.WriteLine($"{Species} питается: {Diet}");
    }
}

public class Mammal : Animal
{
    public string FurType { get; protected set; }
    public int PregnancyDuration { get; protected set; }

    public Mammal(string species, int age, string habitat, string diet, string furType, int pregnancyDuration)
        : base(species, age, habitat, diet)
    {
        FurType = furType;
        PregnancyDuration = pregnancyDuration;
    }
}

public class Bird : Animal
{
    public double WingSpan { get; protected set; }
    public string NestingType { get; protected set; }

    public Bird(string species, int age, string habitat, string diet, double wingSpan, string nestingType)
        : base(species, age, habitat, diet)
    {
        WingSpan = wingSpan;
        NestingType = nestingType;
    }
}

public class Reptile : Animal
{
    public string SkinType { get; protected set; }
    public double PreferredTemp { get; protected set; }

    public Reptile(string species, int age, string habitat, string diet, string skinType, double preferredTemp)
        : base(species, age, habitat, diet)
    {
        SkinType = skinType;
        PreferredTemp = preferredTemp;
    }
}

public class Fish : Animal
{
    public string ScaleType { get; protected set; }
    public int Depth { get; protected set; }

    public Fish(string species, int age, string habitat, string diet, string scaleType, int depth)
        : base(species, age, habitat, diet)
    {
        ScaleType = scaleType;
        Depth = depth;
    }
}
