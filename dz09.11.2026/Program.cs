using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine("\n=== Модуль 13 ===");
    Console.WriteLine("1. Завдання 1 (дроби)");
    Console.WriteLine("2. Завдання 2 (журнал)");
    Console.WriteLine("3. Завдання 3 (журнал зі статтями)");
    Console.WriteLine("4. Завдання 4 (масив журналів)");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");
    string choice = Console.ReadLine()!;
    if (choice == "0") break;

    switch (choice)
    {
        case "1": Task1(); break;
        case "2": Task2(); break;
        case "3": Task3(); break;
        case "4": Task4(); break;
    }
}

static string Menu(params string[] items)
{
    Console.WriteLine();
    for (int i = 0; i < items.Length; i++)
        Console.WriteLine($"{i + 1}. {items[i]}");
    Console.WriteLine("0. Назад");
    Console.Write("Вибір: ");
    return Console.ReadLine()!;
}

static string ReadStr(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()!;
}

static int ReadInt(string prompt)
{
    Console.Write(prompt);
    return int.Parse(Console.ReadLine()!);
}

static DateTime ReadDate(string prompt)
{
    Console.Write(prompt);
    return DateTime.Parse(Console.ReadLine()!);
}

static void Task1()
{
    var fractions = new List<Fraction>();
    string serialized = "";

    while (true)
    {
        string choice = Menu(
            "Ввести масив дробів",
            "Показати масив",
            "Серіалізувати масив",
            "Зберегти серіалізований масив у файл",
            "Завантажити з файлу та десеріалізувати");
        if (choice == "0") return;

        switch (choice)
        {
            case "1":
                fractions = new List<Fraction>();
                int n = ReadInt("Скільки дробів: ");
                for (int i = 0; i < n; i++)
                {
                    var f = new Fraction();
                    f.Numerator = ReadInt("Чисельник: ");
                    f.Denominator = ReadInt("Знаменник: ");
                    fractions.Add(f);
                }
                break;
            case "2":
                foreach (var f in fractions) Console.WriteLine($"{f.Numerator}/{f.Denominator}");
                break;
            case "3":
                serialized = JsonSerializer.Serialize(fractions);
                Console.WriteLine(serialized);
                break;
            case "4":
                File.WriteAllText("fractions.json", serialized);
                Console.WriteLine("Збережено у fractions.json");
                break;
            case "5":
                string text = File.ReadAllText("fractions.json");
                fractions = JsonSerializer.Deserialize<List<Fraction>>(text)!;
                Console.WriteLine($"Десеріалізовано дробів: {fractions.Count}");
                break;
        }
    }
}

static void Task2()
{
    Magazine? magazine = null;
    string serialized = "";

    while (true)
    {
        string choice = Menu(
            "Ввести інформацію про журнал",
            "Вивести інформацію про журнал",
            "Серіалізувати журнал",
            "Зберегти серіалізований журнал у файл",
            "Завантажити з файлу та десеріалізувати");
        if (choice == "0") return;

        switch (choice)
        {
            case "1":
                magazine = new Magazine();
                ReadMagazineInfo(magazine);
                break;
            case "2":
                if (magazine == null) Console.WriteLine("Журнал не задано");
                else PrintMagazineInfo(magazine);
                break;
            case "3":
                if (magazine == null) { Console.WriteLine("Журнал не задано"); break; }
                serialized = JsonSerializer.Serialize(magazine);
                Console.WriteLine(serialized);
                break;
            case "4":
                File.WriteAllText("magazine.json", serialized);
                Console.WriteLine("Збережено у magazine.json");
                break;
            case "5":
                string text = File.ReadAllText("magazine.json");
                magazine = JsonSerializer.Deserialize<Magazine>(text);
                Console.WriteLine("Журнал десеріалізовано");
                break;
        }
    }
}

static void Task3()
{
    MagazineWithArticles? magazine = null;
    string serialized = "";

    while (true)
    {
        string choice = Menu(
            "Ввести інформацію про журнал і статті",
            "Вивести інформацію про журнал",
            "Серіалізувати журнал",
            "Зберегти серіалізований журнал у файл",
            "Завантажити з файлу та десеріалізувати");
        if (choice == "0") return;

        switch (choice)
        {
            case "1":
                magazine = ReadMagazineWithArticles();
                break;
            case "2":
                if (magazine == null) Console.WriteLine("Журнал не задано");
                else PrintMagazineWithArticles(magazine);
                break;
            case "3":
                if (magazine == null) { Console.WriteLine("Журнал не задано"); break; }
                serialized = JsonSerializer.Serialize(magazine);
                Console.WriteLine(serialized);
                break;
            case "4":
                File.WriteAllText("magazine_articles.json", serialized);
                Console.WriteLine("Збережено у magazine_articles.json");
                break;
            case "5":
                string text = File.ReadAllText("magazine_articles.json");
                magazine = JsonSerializer.Deserialize<MagazineWithArticles>(text);
                Console.WriteLine("Журнал десеріалізовано");
                break;
        }
    }
}

static void Task4()
{
    var magazines = new List<MagazineWithArticles>();
    string serialized = "";

    while (true)
    {
        string choice = Menu(
            "Додати журнал зі статтями",
            "Вивести всі журнали",
            "Серіалізувати масив журналів",
            "Зберегти серіалізований масив у файл",
            "Завантажити з файлу та десеріалізувати");
        if (choice == "0") return;

        switch (choice)
        {
            case "1":
                magazines.Add(ReadMagazineWithArticles());
                break;
            case "2":
                foreach (var m in magazines) PrintMagazineWithArticles(m);
                break;
            case "3":
                serialized = JsonSerializer.Serialize(magazines);
                Console.WriteLine(serialized);
                break;
            case "4":
                File.WriteAllText("magazines.json", serialized);
                Console.WriteLine("Збережено у magazines.json");
                break;
            case "5":
                string text = File.ReadAllText("magazines.json");
                magazines = JsonSerializer.Deserialize<List<MagazineWithArticles>>(text)!;
                Console.WriteLine($"Десеріалізовано журналів: {magazines.Count}");
                break;
        }
    }
}

static void ReadMagazineInfo(Magazine m)
{
    m.Title = ReadStr("Назва журналу: ");
    m.Publisher = ReadStr("Видавництво: ");
    m.ReleaseDate = ReadDate("Дата випуску: ");
    m.PageCount = ReadInt("Кількість сторінок: ");
}

static void PrintMagazineInfo(Magazine m)
{
    Console.WriteLine($"{m.Title}, {m.Publisher}, {m.ReleaseDate:dd.MM.yyyy}, {m.PageCount} стор.");
}

static MagazineWithArticles ReadMagazineWithArticles()
{
    var m = new MagazineWithArticles();
    ReadMagazineInfo(m);

    int n = ReadInt("Скільки статей: ");
    for (int i = 0; i < n; i++)
    {
        var a = new Article();
        a.Title = ReadStr("Назва статті: ");
        a.CharCount = ReadInt("Кількість символів: ");
        a.Announcement = ReadStr("Анонс: ");
        m.Articles.Add(a);
    }
    return m;
}

static void PrintMagazineWithArticles(MagazineWithArticles m)
{
    PrintMagazineInfo(m);
    foreach (var a in m.Articles)
        Console.WriteLine($"  - {a.Title} ({a.CharCount} символів): {a.Announcement}");
}

class Fraction
{
    public int Numerator { get; set; }
    public int Denominator { get; set; }
}

class Article
{
    public string Title { get; set; } = "";
    public int CharCount { get; set; }
    public string Announcement { get; set; } = "";
}

class Magazine
{
    public string Title { get; set; } = "";
    public string Publisher { get; set; } = "";
    public DateTime ReleaseDate { get; set; }
    public int PageCount { get; set; }
}

class MagazineWithArticles : Magazine
{
    public List<Article> Articles { get; set; } = new();
}
