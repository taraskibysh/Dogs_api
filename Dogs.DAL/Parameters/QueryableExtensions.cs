using System.Linq.Expressions;
using Dogs.DAL.Enums;

namespace Dogs.DAL.Parameters;

public static class QueryableExtensions
{
    public static IQueryable<T> ApplySort<T>(this IQueryable<T> query, string propertyName, Order order)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
            return query;

        if (!typeof(T).GetProperties().Any(p => p.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidDataException("property not found");

        
        var param = Expression.Parameter(typeof(T), "x");
        var property = Expression.PropertyOrField(param, propertyName);
        var lambda = Expression.Lambda(property, param);

        string method = order == Order.Asc ? "OrderBy" : "OrderByDescending";

        var result = typeof(Queryable).GetMethods()
            .Where(m => m.Name == method && m.GetParameters().Length == 2)
            .Single()
            .MakeGenericMethod(typeof(T), property.Type)
            .Invoke(null, new object[] { query, lambda });

        return (IQueryable<T>)result!;
    }
}