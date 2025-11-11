using Practice13;
using System;

class Program
{
    static void Main(string[] args)
    {
        // ===== Задание 1: Employees =====
        var manager = new Manager("Алексей", 90000, DateTime.Now, 10);
        manager.Work();
        manager.HoldMeeting();

        var developer = new Developer("Мария", 80000, DateTime.Now, "C#");
        developer.Work();
        developer.WriteCode();

        var director = new Director("Иван", 150000, DateTime.Now, "IT");
        director.Work();
        director.ApproveBudget();

        Console.WriteLine();

        // ===== Задание 2: Bank Accounts =====
        var checkAcc = new CheckingAccount("001", 1000, "Алексей", 500);
        checkAcc.Deposit(200);
        checkAcc.Withdraw(1500);

        var saveAcc = new SavingsAccount("002", 2000, "Мария", 3.5);
        saveAcc.Withdraw(500);

        var creditAcc = new CreditAccount("003", 500, "Иван", 2000, DateTime.Now.AddMonths(6));
        creditAcc.Withdraw(1000);

        Console.WriteLine();

        // ===== Задание 3: Library System =====
        var book = new Book("Война и мир", "Толстой", 1869, true, 1225, "123-456");
        book.ShowInfo();

        var dvd = new DVD("Интерстеллар", "Нолан", 2014, true, 169, "PG-13");
        dvd.ShowInfo();

        Console.WriteLine();

        // ===== Задание 4: Courses =====
        var videoCourse = new VideoCourse("Основы C#", "Введение в C#", "Алексей", 50, 20, 600);
        videoCourse.Learn();

        var textCourse = new TextCourse("Теория ООП", "Текстовый курс ООП", "Мария", 40, 10, 200);
        textCourse.Learn();

        var interactiveCourse = new InteractiveCourse("Алгоритмы", "Интерактив", "Иван", 80, 50, "AutoCheck");
        interactiveCourse.Learn();

        Console.WriteLine();

        // ===== Задание 5: Animals =====
        var mammal = new Mammal("Лев", 5, "Savannah", "Meat", "Thick", 110);
        mammal.Feed();

        var bird = new Bird("Орел", 3, "Mountains", "Meat", 2.0, "Cliffs");
        bird.Feed();

        var reptile = new Reptile("Змея", 2, "Desert", "Rodents", "Scales", 35);
        reptile.Feed();

        var fish = new Fish("Лосось", 1, "River", "Plankton", "Fine", 50);
        fish.Feed();

        Console.ReadLine();
    }
}
