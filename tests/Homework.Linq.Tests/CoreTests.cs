using Homework.Linq.Core;
using System.Linq.Expressions;

namespace Homework.Linq.Tests;

public class CoreTests
{
    [Fact]
    public void IsTop_Returns_True_For_Active_Student_With_High_Avg()
    {
        var student = new Student(1, "Test", "PZ-21", 91, true, "t@test");
        Assert.True(student.IsTop());
    }

    [Fact]
    public void NormalizeSpaces_Compresses_Whitespace()
    {
        var text = "  one   two    three  ";
        Assert.Equal("one two three", text.NormalizeSpaces());
    }

    [Fact]
    public void AndAlso_Composes_Expressions_Correctly()
    {
        Expression<Func<Product, bool>> expr = ProductExpressions.OnlyActive()
            .AndAlso(ProductExpressions.ByCategory("Books"))
            .AndAlso(ProductExpressions.ByPriceRange(500m, 900m));

        var compiled = expr.Compile();
        var product = new Product(1, "CLR via C#", "Books", 700m, true);
        Assert.True(compiled(product));
    }

    [Fact]
    public void DistinctEmails_Removes_Duplicates()
    {
        var emails = StudentAnalytics.DistinctEmails(SampleData.Students()).ToList();
        Assert.Equal(emails.Count, emails.Distinct().Count());
    }
}
