namespace Homework.Linq.Core;

public static class SampleData
{
    public static List<Student> Students() =>
    [
        new(1, "Anna Kovalenko", "PZ-21", 95, true, "anna@uni.test"),
        new(2, "Bohdan Melnyk", "PZ-21", 81, true, "bohdan@uni.test"),
        new(3, "Iryna Koval", "PZ-22", 77, true, "iryna@uni.test"),
        new(4, "Maksym Bondar", "PZ-22", 90, false, "maksym@uni.test"),
        new(5, "Olha Shevchenko", "PZ-23", 88, true, "olha@uni.test"),
        new(6, "Petro Hnatiuk", "PZ-21", 93, true, "petro@uni.test"),
        new(7, "Sofia Tkachenko", "PZ-23", 84, true, "sofia@uni.test"),
        new(8, "Yaroslav Didenko", "PZ-23", 68, false, "yaroslav@uni.test"),
        new(9, "Daria Lysenko", "PZ-22", 91, true, "daria@uni.test"),
        new(10, "Nazar Oliinyk", "PZ-21", 72, true, "bohdan@uni.test")
    ];

    public static List<Product> Products() =>
    [
        new(1, "CLR via C#", "Books", 700m, true),
        new(2, "LINQ in Action", "Books", 630m, true),
        new(3, "Mechanical Keyboard", "Tech", 2800m, true),
        new(4, "Notebook A5", "Office", 95m, true),
        new(5, "Old Book", "Books", 120m, false),
        new(6, "Clean Code", "Books", 850m, true),
        new(7, "Pen Blue", "Office", 35m, true),
        new(8, "Monitor 24", "Tech", 5300m, false)
    ];

    public static List<Customer> Customers(int count = 100_000) =>
        Enumerable.Range(1, count)
            .Select(i => new Customer(i, $"Customer {i}", $"customer{i}@mail.test"))
            .ToList();

    public static List<Order> Orders(int count = 100_000) =>
        Enumerable.Range(1, count)
            .Select(i => new Order(i, (i % 100_000) + 1, (i % 5000) + 10, i % 3 == 0))
            .ToList();
}
