using Common.Interfaces;

namespace WebApplication1.StrategyDesignPattern
{
    public class SortingFactory
    {
        public ISortingPolicy Create(string choice)
        {
            if (choice.Equals("Sort By Name"))
            {
                return new SortByName();
            }
            else if (choice.Equals("Sort By Year"))
            {
                return new SortByYear();
            }
            else return new SortByYearAndName();
        }
    }
}
