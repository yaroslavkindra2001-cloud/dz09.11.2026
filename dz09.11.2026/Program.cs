using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine(" Завдання 1: масиви країн ");
string[] countries1 = { "Ukraine", "Poland", "Germany", "France", "Poland", "Italy", "Germany" };
string[] countries2 = { "Poland", "Spain", "France", "Japan", "Spain" };

var diff = (from c in countries1 select c).Except(from c in countries2 select c);
var inter = (from c in countries1 select c).Intersect(from c in countries2 select c);
var union = (from c in countries1 select c).Union(from c in countries2 select c);
var distinct1 = (from c in countries1 select c).Distinct();

Console.WriteLine("Різниця (1 \\ 2):  " + string.Join(", ", diff));
Console.WriteLine("Перетин:          " + string.Join(", ", inter));
Console.WriteLine("Об'єднання:       " + string.Join(", ", union));
Console.WriteLine("Перший без повторів: " + string.Join(", ", distinct1));

Console.WriteLine("\n Завдання 2: пристрої (критерій — виробник) ");
Device[] devices1 =
{
    new Device("Galaxy Tab", "Samsung", 450),
    new Device("iPad", "Apple", 700),
    new Device("PlayStation 5", "Sony", 500),
    new Device("Mi Band", "Xiaomi", 40)
};
Device[] devices2 =
{
    new Device("Galaxy Watch", "Samsung", 250),
    new Device("MacBook", "Apple", 1500),
    new Device("Surface", "Microsoft", 1000)
};

var cmp = new DeviceManufacturerComparer();

var devDiff = (from d in devices1 select d).Except(from d in devices2 select d, cmp);
var devInter = (from d in devices1 select d).Intersect(from d in devices2 select d, cmp);
var devUnion = (from d in devices1 select d).Union(from d in devices2 select d, cmp);

Console.WriteLine("Різниця:");
foreach (var d in devDiff) Console.WriteLine("  " + d);
Console.WriteLine("Перетин (з першого масиву):");
foreach (var d in devInter) Console.WriteLine("  " + d);
Console.WriteLine("Об'єднання:");
foreach (var d in devUnion) Console.WriteLine("  " + d);

Console.WriteLine("\n Завдання 3: агрегатні операції ");
Phone[] phones =
{
    new Phone("iPhone 13",   "Apple",    800, new DateTime(2021, 9, 24)),
    new Phone("iPhone 13",   "Apple",    780, new DateTime(2021, 10, 5)),
    new Phone("iPhone 12",   "Apple",    650, new DateTime(2020, 10, 23)),
    new Phone("iPhone 14",   "Apple",    900, new DateTime(2022, 9, 16)),
    new Phone("Galaxy S22",  "Samsung",  750, new DateTime(2022, 2, 25)),
    new Phone("Galaxy S21",  "Samsung",  550, new DateTime(2021, 1, 29)),
    new Phone("Galaxy A52",  "Samsung",  400, new DateTime(2021, 3, 26)),
    new Phone("Xperia 5",    "Sony",     600, new DateTime(2019, 9, 6)),
    new Phone("Xperia 10",   "Sony",     300, new DateTime(2019, 4, 5)),
    new Phone("Redmi Note 11","Xiaomi",  180, new DateTime(2022, 1, 26)),
    new Phone("Poco X3",     "Xiaomi",    90, new DateTime(2020, 9, 22)),
    new Phone("Pixel 6",     "Google",   599, new DateTime(2021, 10, 28))
};

string brand = "Samsung";

int total = (from p in phones select p).Count();
int over100 = (from p in phones where p.Price > 100 select p).Count();
int range400_700 = (from p in phones where p.Price >= 400 && p.Price <= 700 select p).Count();
int byBrand = (from p in phones where p.Manufacturer == brand select p).Count();

decimal minPrice = (from p in phones select p.Price).Min();
decimal maxPrice = (from p in phones select p.Price).Max();
var cheapest = (from p in phones where p.Price == minPrice select p).First();
var priciest = (from p in phones where p.Price == maxPrice select p).First();

DateTime oldestDate = (from p in phones select p.ReleaseDate).Min();
DateTime newestDate = (from p in phones select p.ReleaseDate).Max();
var oldest = (from p in phones where p.ReleaseDate == oldestDate select p).First();
var newest = (from p in phones where p.ReleaseDate == newestDate select p).First();

decimal avg = (from p in phones select p.Price).Average();

Console.WriteLine($"Всього телефонів: {total}");
Console.WriteLine($"З ціною > 100: {over100}");
Console.WriteLine($"З ціною 400..700: {range400_700}");
Console.WriteLine($"Виробник {brand}: {byBrand}");
Console.WriteLine($"Найдешевший: {cheapest}");
Console.WriteLine($"Найдорожчий: {priciest}");
Console.WriteLine($"Найстаріший: {oldest}");
Console.WriteLine($"Найсвіжіший: {newest}");
Console.WriteLine($"Середня ціна: {avg:F2}");

Console.WriteLine("\n Завдання 4: Skip / Take ");
int count = phones.Length;

var top5Expensive = (from p in phones orderby p.Price descending select p).Take(5);
var top5Cheapest = (from p in phones orderby p.Price descending select p).Skip(count - 5);
var oldest3 = (from p in phones orderby p.ReleaseDate select p).Take(3);
var newest3 = (from p in phones orderby p.ReleaseDate select p).Skip(count - 3);

Print("5 найдорожчих", top5Expensive);
Print("5 найдешевших", top5Cheapest.Reverse());
Print("3 найстаріші", oldest3);
Print("3 найновіші", newest3.Reverse());

Console.WriteLine("\n Завдання 5: статистика ");

var byManufacturer = from p in phones
                     group p by p.Manufacturer into g
                     orderby g.Count() descending
                     select new { Name = g.Key, Count = g.Count() };

var byModel = from p in phones
              group p by p.Name into g
              orderby g.Count() descending
              select new { Name = g.Key, Count = g.Count() };

var byYear = from p in phones
             group p by p.ReleaseDate.Year into g
             orderby g.Key descending
             select new { Year = g.Key, Count = g.Count() };

Console.WriteLine("За виробниками:");
foreach (var x in byManufacturer) Console.WriteLine($"  {x.Name} — {x.Count}");
Console.WriteLine("За моделями:");
foreach (var x in byModel) Console.WriteLine($"  {x.Name} — {x.Count}");
Console.WriteLine("За роками:");
foreach (var x in byYear) Console.WriteLine($"  {x.Year} — {x.Count}");

static void Print(string title, IEnumerable<Phone> items)
{
    Console.WriteLine(title + ":");
    foreach (var p in items) Console.WriteLine("  " + p);
}

class Device
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public decimal Price { get; set; }

    public Device(string name, string manufacturer, decimal price)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
    }

    public override string ToString() => $"{Name} ({Manufacturer}) — {Price}";
}

class DeviceManufacturerComparer : IEqualityComparer<Device>
{
    public bool Equals(Device? x, Device? y) => x?.Manufacturer == y?.Manufacturer;
    public int GetHashCode(Device obj) => obj.Manufacturer.GetHashCode();
}

class Phone
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public decimal Price { get; set; }
    public DateTime ReleaseDate { get; set; }

    public Phone(string name, string manufacturer, decimal price, DateTime releaseDate)
    {
        Name = name;
        Manufacturer = manufacturer;
        Price = price;
        ReleaseDate = releaseDate;
    }

    public override string ToString() =>
        $"{Name} | {Manufacturer} | {Price} | {ReleaseDate:dd.MM.yyyy}";
}
