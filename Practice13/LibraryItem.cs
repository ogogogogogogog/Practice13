namespace Practice13;

public class LibraryItem
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public bool Available { get; set; }

    public LibraryItem(string title, string author, int year, bool available)
    {
        Title = title;
        Author = author;
        Year = year;
        Available = available;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine($"{Title} - {Author}, {Year}. Доступно: {Available}");
    }
}

public class Book : LibraryItem
{
    public int Pages { get; set; }
    public string ISBN { get; set; }

    public Book(string title, string author, int year, bool available, int pages, string isbn)
        : base(title, author, year, available)
    {
        Pages = pages;
        ISBN = isbn;
    }

    public override void ShowInfo()
    {
        base.ShowInfo();
        Console.WriteLine($"Страниц: {Pages}, ISBN: {ISBN}");
    }
}

public class Magazine : LibraryItem
{
    public int IssueNumber { get; set; }
    public string Frequency { get; set; }

    public Magazine(string title, string author, int year, bool available, int issueNumber, string frequency)
        : base(title, author, year, available)
    {
        IssueNumber = issueNumber;
        Frequency = frequency;
    }
}

public class DVD : LibraryItem
{
    public int Duration { get; set; }
    public string Rating { get; set; }

    public DVD(string title, string author, int year, bool available, int duration, string rating)
        : base(title, author, year, available)
    {
        Duration = duration;
        Rating = rating;
    }
}

public class Audiobook : LibraryItem
{
    public int Length { get; set; }
    public string Narrator { get; set; }

    public Audiobook(string title, string author, int year, bool available, int length, string narrator)
        : base(title, author, year, available)
    {
        Length = length;
        Narrator = narrator;
    }
}
