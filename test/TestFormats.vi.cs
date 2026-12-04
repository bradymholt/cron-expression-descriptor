using Xunit;

namespace CronExpressionDescriptor.Test
{
  public class TestFormatsVI : Support.BaseTestFormats
  {
    protected override string GetLocale()
    {
      return "vi";
    }

    [Fact]
    public void TestEveryMinute()
    {
      Assert.Equal("Mỗi phút", GetDescription("* * * * *"));
    }

    [Fact]
    public void TestEvery5Minutes()
    {
      Assert.Equal("Mỗi 5 phút", GetDescription("*/5 * * * *"));
    }

    [Fact]
    public void TestTimeOfDay()
    {
      Assert.Equal("Tại 11:30 AM", GetDescription("30 11 * * *"));
    }

    [Fact]
    public void TestLastWeekdayOfTheMonth()
    {
      Assert.Equal("Mỗi phút, vào ngày làm việc cuối cùng của tháng", GetDescription("* * LW * *"));
      Assert.Equal("Mỗi phút, vào ngày làm việc cuối cùng của tháng", GetDescription("* * WL * *"));
    }

    [Fact]
    public void TestFirstWeekdayOfTheMonth()
    {
      Assert.Equal("Mỗi phút, vào ngày làm việc đầu tiên của tháng", GetDescription("* * 1W * *"));
      Assert.Equal("Mỗi phút, vào ngày làm việc đầu tiên của tháng", GetDescription("* * W1 * *"));
    }

    [Fact]
    public void TestWeekdayNearestDayOfTheMonth()
    {
      Assert.Equal("Mỗi phút, vào ngày làm việc gần ngày 13 nhất của tháng", GetDescription("* * 13W * *"));
    }
  }
}
