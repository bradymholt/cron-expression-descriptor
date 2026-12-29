using CronExpressionDescriptor;
using System.Globalization;
using System.Threading;
using Xunit;

namespace CronExpressionDescriptor.Test
{
  public class TestGetDescription
  {

    [Theory]
    [InlineData("th-TH", "* * * * * 2013", "Every minute, only in 2013")]
    [InlineData("ar-SA", "0 5 7 ? * ? 2016/4", "At 07:05 AM, every 4 years, 2016 through 9999")]
    public void TestYearIsIndependentOfCurrentCulture(string culture, string expression, string expected)
    {
      var oldCulture = Thread.CurrentThread.CurrentCulture;
      try
      {
        Thread.CurrentThread.CurrentCulture = new CultureInfo(culture, false);
        Assert.Equal(expected, ExpressionDescriptor.GetDescription(expression, new Options { Locale = "en" }));
      }
      finally
      {
        Thread.CurrentThread.CurrentCulture = oldCulture;
      }
    }

    [Fact]
    public void TestUnspecifiedSeconds()
    {
      const string expression = "0 59 23 31 DEC Fri *";

      var options = new Options
      {
        Locale = "en"
      };

      var oldCulture = Thread.CurrentThread.CurrentCulture;


      var expressionDescriptor = new ExpressionDescriptor(expression);
      try
      {
        foreach (var culture in CultureInfo.GetCultures(CultureTypes.AllCultures))
        {
          Thread.CurrentThread.CurrentCulture = culture;

          var res = expressionDescriptor.GetDescription(DescriptionTypeEnum.SECONDS);
          Assert.Equal("", res);
        }
      }
      finally
      {
        Thread.CurrentThread.CurrentCulture = oldCulture;
      }
    }
  }
}
