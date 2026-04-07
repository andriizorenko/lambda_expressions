namespace Homework.Linq.Core;

public record Student(int Id, string Name, string Group, int Avg, bool IsActive, string Email);
public record Product(int Id, string Name, string Category, decimal Price, bool IsActive);
public record Customer(int Id, string Name, string Email);
public record Order(int Id, int CustomerId, decimal Total, bool IsPaid);
