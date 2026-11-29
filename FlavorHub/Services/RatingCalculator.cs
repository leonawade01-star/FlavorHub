namespace FlavorHub.Services
{
    public class RatingCalculator : IRatingCalculator
    {
        public double Average(IEnumerable<int> ratings)
        {
            List<int> list = ratings.ToList();
            if (list.Count == 0)
            {
                return 0;
            }
            return Math.Round(list.Average(), 1);
        }
    }
}