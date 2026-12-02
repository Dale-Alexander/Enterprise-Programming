using Common.Interfaces;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortByYearAndName : ISortingPolicy
    {
        public IQueryable<Book> Sort(IQueryable<Book> books, bool isAscending = true)
        {
            if (isAscending) return books.OrderBy(x => x.PublishedYear).ThenBy(x => x.Title);
            else return books.OrderByDescending(x => x.PublishedYear).ThenBy(x=>x.Title);

        }
    }
}
