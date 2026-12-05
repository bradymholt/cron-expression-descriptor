using Xunit;

namespace CronExpressionDescriptor.Test
{
  /// <summary>
  /// Tests for Persian (Farsi) translation
  /// </summary>
  public class TestFormatsFA : Support.BaseTestFormats
  {
    protected override string GetLocale()
    {
      return "fa";
    }

    [Fact]

    public void TestEveryMinute()
    {
      Assert.Equal("هر دقیقه", GetDescription("* * * * *"));
    }

    [Fact]
    public void TestTwoTimesEachAfternoon()
    {
      Assert.Equal("مدت 02:30 PM و 04:30 PM", GetDescription("30 14,16 * * *"));
    }

    [Fact]
    public void TestThreeTimesDaily()
    {
      Assert.Equal("مدت 06:30 AM, 02:30 PM و 04:30 PM", GetDescription("30 6,14,16 * * *"));
    }
  }
}
