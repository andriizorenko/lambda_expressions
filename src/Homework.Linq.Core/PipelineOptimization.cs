using System.Diagnostics;

namespace Homework.Linq.Core;

public static class PipelineOptimization
{
    public static List<string> NaiveNames(IEnumerable<Student> students) =>
        students
            .Where(s => s.IsActive)
            .ToList()
            .Where(s => s.Avg >= 80)
            .ToList()
            .OrderBy(s => s.Name.ToLowerInvariant())
            .Select(s => $"{s.Name} ({s.Avg})")
            .ToList();

    public static List<string> OptimizedNames(IEnumerable<Student> students) =>
        students
            .Where(s => s.IsActive && s.Avg >= 80)
            .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
            .Select(s => $"{s.Name} ({s.Avg})")
            .ToList();

    public static bool HasAnyTopStudent(IEnumerable<Student> students) => students.Any(s => s.IsTop());

    public static List<object> NaiveJoin(List<Order> orders, List<Customer> customers) =>
        orders
            .Where(o => customers.Any(c => c.Id == o.CustomerId))
            .Select(o =>
            {
                var customer = customers.First(c => c.Id == o.CustomerId);
                return (object)new { o.Id, customer.Name, o.Total };
            })
            .ToList();

    public static List<object> OptimizedJoin(List<Order> orders, List<Customer> customers)
    {
        var byId = customers.ToDictionary(c => c.Id);

        return orders
            .Where(o => byId.ContainsKey(o.CustomerId))
            .Select(o =>
            {
                var customer = byId[o.CustomerId];
                return (object)new { o.Id, customer.Name, o.Total };
            })
            .ToList();
    }

    public static ILookup<int, Order> BuildOrderLookup(IEnumerable<Order> orders) => orders.ToLookup(o => o.CustomerId);

    public static (TimeSpan naive, TimeSpan optimized) BenchmarkJoin(int count = 100_000)
    {
        var customers = SampleData.Customers(count);
        var orders = SampleData.Orders(count);

        var sw = Stopwatch.StartNew();
        _ = NaiveJoin(orders, customers);
        sw.Stop();
        var naive = sw.Elapsed;

        sw.Restart();
        _ = OptimizedJoin(orders, customers);
        sw.Stop();
        var optimized = sw.Elapsed;

        return (naive, optimized);
    }
}
