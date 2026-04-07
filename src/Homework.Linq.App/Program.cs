using Homework.Linq.Core;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var command = args.FirstOrDefault()?.ToLowerInvariant() ?? "demo";

switch (command)
{
    case "students":
        RunStudents();
        break;
    case "events":
        RunEvents();
        break;
    case "text":
        RunText();
        break;
    case "products":
        RunProducts();
        break;
    case "optimize":
        RunOptimize();
        break;
    default:
        RunStudents();
        Console.WriteLine();
        RunEvents();
        Console.WriteLine();
        RunText();
        Console.WriteLine();
        RunProducts();
        Console.WriteLine();
        RunOptimize();
        break;
}

static void RunStudents()
{
    var students = SampleData.Students();

    Console.WriteLine("== Task 1. Student analytics ==");
    Console.WriteLine("Active students with Avg >= 80:");
    foreach (var item in StudentAnalytics.ActiveHighAchievers(students))
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();
    Console.WriteLine("Group stats:");
    foreach (var item in StudentAnalytics.GroupStats(students))
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();
    Console.WriteLine("Top students by group:");
    foreach (var item in StudentAnalytics.TopNamesByGroup(students))
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();
    Console.WriteLine("Distinct emails:");
    foreach (var email in StudentAnalytics.DistinctEmails(students))
    {
        Console.WriteLine(email);
    }
}

static void RunEvents()
{
    Console.WriteLine("== Task 2. Events and delegates ==");

    Notifier multicast = NamedNotification;
    multicast += delegate (string message) { Console.WriteLine($"anonymous delegate: {message}"); };
    multicast += message => Console.WriteLine($"lambda: {message}");
    multicast("First multicast call");

    Console.WriteLine();
    var demo = new SubscriptionDemo();
    demo.Run();
}

static void NamedNotification(string message) => Console.WriteLine($"named notifier: {message}");

static void RunText()
{
    Console.WriteLine("== Task 3. Mini DSL for text ==");
    string? source = "   LINQ   makes   text  processing   simpler  and  123  faster   ";

    var words = source
        .NormalizeSpaces()
        .Words()
        .Distinct(StringComparer.OrdinalIgnoreCase)
        .OrderBy(w => w, StringComparer.OrdinalIgnoreCase)
        .ToList();

    Console.WriteLine($"Capitalize: {source.Capitalize()}");
    Console.WriteLine($"Truncate(20): {source.Truncate(20)}");
    Console.WriteLine("Words:");
    foreach (var word in words)
    {
        Console.WriteLine(word);
    }

    Console.WriteLine();
    Console.WriteLine("Frequency:");
    foreach (var pair in source.Words().Frequency().OrderBy(p => p.Key, StringComparer.OrdinalIgnoreCase))
    {
        Console.WriteLine($"{pair.Key} = {pair.Value}");
    }

    Console.WriteLine();
    Console.WriteLine("Numbers:");
    foreach (var number in TextDslExtensions.ExtractNumbers(source.Words()))
    {
        Console.WriteLine(number);
    }

    Console.WriteLine();
    Console.WriteLine("Lookup by first letter:");
    var lookup = source.Words().Distinct(StringComparer.OrdinalIgnoreCase).FirstLetterLookup();
    foreach (var bucket in lookup.OrderBy(g => g.Key))
    {
        Console.WriteLine($"{bucket.Key}: {string.Join(", ", bucket.OrderBy(x => x, StringComparer.OrdinalIgnoreCase))}");
    }
}

static void RunProducts()
{
    Console.WriteLine("== Task 4. Func vs Expression ==");
    var products = SampleData.Products();

    var funcFilter = ProductExpressions.BuildFuncFilter("Books", 500m, 900m);
    var funcResult = products
        .Where(funcFilter)
        .OrderBy(p => p.Price)
        .ThenBy(p => p.Name)
        .Select(p => new { p.Id, p.Name, p.Price })
        .ToList();

    Console.WriteLine("Func result:");
    foreach (var item in funcResult)
    {
        Console.WriteLine(item);
    }

    Console.WriteLine();
    var expr = ProductExpressions.OnlyActive()
        .AndAlso(ProductExpressions.ByCategory("Books"))
        .AndAlso(ProductExpressions.ByPriceRange(500m, 900m));

    Console.WriteLine($"Expression formula: {expr}");

    var compiled = expr.Compile();
    var exprResult = products.Where(compiled).Select(p => p.Name).ToList();
    Console.WriteLine("Expression result: " + string.Join(", ", exprResult));
}

static void RunOptimize()
{
    Console.WriteLine("== Task 5. LINQ pipeline optimization ==");
    var students = SampleData.Students();

    var naive = PipelineOptimization.NaiveNames(students);
    var optimized = PipelineOptimization.OptimizedNames(students);

    Console.WriteLine("Naive pipeline:");
    foreach (var line in naive)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine();
    Console.WriteLine("Optimized pipeline:");
    foreach (var line in optimized)
    {
        Console.WriteLine(line);
    }

    Console.WriteLine();
    Console.WriteLine($"Has any top student: {PipelineOptimization.HasAnyTopStudent(students)}");

    Console.WriteLine();
    var benchmark = PipelineOptimization.BenchmarkJoin();
    Console.WriteLine($"Naive join: {benchmark.naive.TotalMilliseconds:F2} ms");
    Console.WriteLine($"Optimized join: {benchmark.optimized.TotalMilliseconds:F2} ms");
}
