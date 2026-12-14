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

    [Fact]
    public void TestLastWeekdayOfTheMonth()
    {
      Assert.Equal("هر دقیقه, در آخرین روز کاری ماه", GetDescription("* * LW * *"));
    }

    [Fact]
    public void TestFirstWeekdayOfTheMonth()
    {
      Assert.Equal("هر دقیقه, در اولین روز کاری از ماه", GetDescription("* * 1W * *"));
    }

    [Fact]
    public void TestParticularWeekdayOfTheMonth()
    {
      Assert.Equal("هر دقیقه, در روز کاری نزدیک به روز 5 از ماه", GetDescription("* * 5W * *"));
    }
  }
}
