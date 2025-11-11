namespace Practice13;

public class Course
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public decimal Price { get; set; }

    public Course(string title, string description, string author, decimal price)
    {
        Title = title;
        Description = description;
        Author = author;
        Price = price;
    }

    public virtual void Learn()
    {
        Console.WriteLine($"Изучение курса: {Title}");
    }
}

public class VideoCourse : Course
{
    public int VideoCount { get; set; }
    public int TotalDuration { get; set; } // minutes

    public VideoCourse(string title, string description, string author, decimal price,
        int videoCount, int totalDuration)
        : base(title, description, author, price)
    {
        VideoCount = videoCount;
        TotalDuration = totalDuration;
    }

    public override void Learn()
    {
        Console.WriteLine($"Просмотр видео курса: {Title}. Видео: {VideoCount}, Длительность: {TotalDuration} мин.");
    }
}

public class TextCourse : Course
{
    public int Chapters { get; set; }
    public int TextVolume { get; set; } // pages

    public TextCourse(string title, string description, string author, decimal price,
        int chapters, int textVolume)
        : base(title, description, author, price)
    {
        Chapters = chapters;
        TextVolume = textVolume;
    }

    public override void Learn()
    {
        Console.WriteLine($"Чтение текстового курса: {Title}. Глав: {Chapters}, Объем: {TextVolume} стр.");
    }
}

public class InteractiveCourse : Course
{
    public int ExerciseCount { get; set; }
    public string CheckingSystem { get; set; }

    public InteractiveCourse(string title, string description, string author, decimal price,
        int exerciseCount, string checkingSystem)
        : base(title, description, author, price)
    {
        ExerciseCount = exerciseCount;
        CheckingSystem = checkingSystem;
    }

    public override void Learn()
    {
        Console.WriteLine($"Прохождение интерактивного курса: {Title}. Упражнений: {ExerciseCount}, Проверка: {CheckingSystem}.");
    }
}
