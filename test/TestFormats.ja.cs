using Xunit;

namespace CronExpressionDescriptor.Test
{
  public class TestFormatsJA : Support.BaseTestFormats
  {
    protected override string GetLocale()
    {
      return "ja";
    }

    [Fact]
    public void TestEveryMinute()
    {
      Assert.Equal("毎分", GetDescription("* * * * *"));
    }

    [Fact]
    public void TestEvery5Minutes()
    {
      Assert.Equal("5 分ごと", GetDescription("*/5 * * * *"));
    }

    [Fact]
    public void TestTimeOfDay()
    {
      Assert.Equal("11:30 午前", GetDescription("30 11 * * *"));
    }

    [Fact]
    public void TestTwoTimesEachAfternoon()
    {
      Assert.Equal("02:30 午後 と 04:30 午後", GetDescription("30 14,16 * * *"));
    }

    [Fact]
    public void TestThreeTimesDaily()
    {
      Assert.Equal("06:30 午前, 02:30 午後 と 04:30 午後", GetDescription("30 6,14,16 * * *"));
    }

    [Fact]
    public void TestDayOfWeekOnceInMonth()
    {
      Assert.Equal("毎分, 月の3 番目の 月曜日", GetDescription("* * * * MON#3"));
    }

    [Fact]
    public void TestLastDayOfTheWeekOfTheMonth()
    {
      Assert.Equal("毎分, 月の最後の 木曜日", GetDescription("* * * * 4L"));
    }

    [Fact]
    public void TestLastDayInList()
    {
      Assert.Equal("毎分, 1 日 と 月の最終日", GetDescription("* * 1,L * *"));
      Assert.Equal("毎分, 1 日 と 月の最後の平日", GetDescription("* * 1,LW * *"));
    }
  }
}
