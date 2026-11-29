using FlavorHub.Services;
using Xunit;

namespace FlavorHub.Tests
{
    public class RatingCalculatorTests
    {
        [Fact]
        public void Average_OfFiveFourThree_IsFour()
        {
            RatingCalculator calc = new RatingCalculator();
            Assert.Equal(4.0, calc.Average(new List<int> { 5, 4, 3 }));
        }

        [Fact]
        public void Average_RoundsToOneDecimal()
        {
            RatingCalculator calc = new RatingCalculator();
            Assert.Equal(4.3, calc.Average(new List<int> { 5, 4, 4 }));
        }

        [Fact]
        public void Average_WithNoRatings_IsZero()
        {
            RatingCalculator calc = new RatingCalculator();
            Assert.Equal(0, calc.Average(new List<int>()));
        }
    }
}