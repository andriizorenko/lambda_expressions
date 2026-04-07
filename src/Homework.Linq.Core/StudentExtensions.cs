namespace Homework.Linq.Core;

public static class StudentExtensions
{
    public static bool IsTop(this Student s) => s.IsActive && s.Avg >= 90;
}
