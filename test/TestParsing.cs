using System.Globalization;
using System.Threading;
using Xunit;

namespace CronExpressionDescriptor.Test
{
    public class TestParsing
    {
        [Theory]
        [InlineData("30  11 * * 1-5")]
        [InlineData("30\t11 * * 1-5")]
        [InlineData("30  \t11\t  * * 1-5")]
        public void TestHorizontalWhitespaceBetweenFields(string expression)
        {
            var result = ExpressionDescriptor.GetDescription(expression, new Options { Locale = "en" });

            Assert.Equal("At 11:30 AM, Monday through Friday", result);
        }

        [Fact]
        public void TestWeekDayAndMonthParsing()
        {
            const string expression = "0 59 23 31 DEC Fri *";

            var options = new Options
            {
                Locale = "en"
            };

            var oldCulture = Thread.CurrentThread.CurrentCulture;

            try
            {
                foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
                {
                    Thread.CurrentThread.CurrentCulture = culture;

                    var res = ExpressionDescriptor.GetDescription(expression, options);

                    Assert.Equal("At 11:59 PM, on day 31 of the month, or on Friday, only in December", res);
                }
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = oldCulture;
            }
        }
    }
}
