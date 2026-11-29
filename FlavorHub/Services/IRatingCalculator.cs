namespace FlavorHub.Services
{
    public interface IRatingCalculator
    {
        double Average(IEnumerable<int> ratings);
    }
}