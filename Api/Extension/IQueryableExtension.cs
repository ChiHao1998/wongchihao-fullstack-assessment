using System.Linq.Expressions;

namespace Api.Extension
{
    public static class IQueryableExtension
    {
        public static IQueryable<T> WhereIf<T>(this IQueryable<T> source, Expression<Func<T, bool>> predicate, bool positive) where T : class
        {
            if (positive)
                return source.Where(predicate);
            else
                return source;
        }
    }
}
