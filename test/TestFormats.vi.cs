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

    [Fact]
    public void TestSecondsPastTheMinute()
    {
      Assert.Equal("Vào giây 10 của phút", GetDescription("10 * * * * *"));
      Assert.Equal("Vào giây 5 và 10 của phút", GetDescription("5,10 * * * * *"));
    }

    [Fact]
    public void TestSecondsRange()
    {
      Assert.Equal("Từ giây 5 tới giây 10 của phút", GetDescription("5-10 * * * * *"));
    }

    [Fact]
    public void TestMinutesPastTheHour()
    {
      Assert.Equal("Vào phút 5 của giờ", GetDescription("5 * * * *"));
      Assert.Equal("Vào phút 5 và 10 của giờ, tại 09:00 AM", GetDescription("5,10 9 * * *"));
    }

    [Fact]
    public void TestMinutesRange()
    {
      Assert.Equal("Từ phút 5 đến phút 10 của giờ", GetDescription("5-10 * * * *"));
    }

    [Fact]
    public void TestNthDayOfWeek()
    {
      Assert.Equal("Tại 09:00 AM, vào Thứ Hai thứ hai của tháng", GetDescription("0 9 * * 1#2"));
      Assert.Equal("Tại 09:00 AM, vào Thứ Hai thứ tư của tháng", GetDescription("0 9 * * 1#4"));
      Assert.Equal("Tại 09:00 AM, vào Thứ Năm đầu tiên của tháng", GetDescription("0 9 * * 4#1"));
    }

    [Fact]
    public void TestNthDayOfWeekList()
    {
      Assert.Equal("Tại 09:00 AM, vào Thứ Hai đầu tiên và Thứ Hai thứ ba của tháng", GetDescription("0 9 * * 1#1,1#3"));
      Assert.Equal("Tại 09:00 AM, vào Thứ Hai đầu tiên và Thứ Sáu thứ ba của tháng", GetDescription("0 9 * * 1#1,5#3"));
    }
  }
}
