namespace Homework.Linq.Core;

public static class StudentAnalytics
{
    public static IEnumerable<object> ActiveHighAchievers(IEnumerable<Student> students) =>
        students
            .Where(s => s.IsActive && s.Avg >= 80)
            .OrderByDescending(s => s.Avg)
            .ThenBy(s => s.Name)
            .Select(s => new { s.Name, s.Avg });

    public static IEnumerable<object> GroupStats(IEnumerable<Student> students)
    {
        var query = from s in students
                    group s by s.Group into g
                    let avgGroup = g.Average(x => x.Avg)
                    orderby avgGroup descending
                    select new
                    {
                        Group = g.Key,
                        Count = g.Count(),
                        AvgGroup = Math.Round(avgGroup, 2)
                    };

        return query;
    }

    public static IEnumerable<object> TopNamesByGroup(IEnumerable<Student> students) =>
        students
            .GroupBy(s => s.Group)
            .Select(g => new
            {
                Group = g.Key,
                TopNames = g.Where(s => s.IsTop()).Select(s => s.Name).OrderBy(n => n).ToList()
            });

    public static IEnumerable<string> DistinctEmails(IEnumerable<Student> students) =>
        students.DistinctBy(s => s.Email).Select(s => s.Email);
}
