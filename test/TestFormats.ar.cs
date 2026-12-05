using Xunit;

namespace CronExpressionDescriptor.Test
{
  /// <summary>
  /// Tests for Arabic translation
  /// </summary>
  public class TestFormatsAR : Support.BaseTestFormats
  {
    protected override string GetLocale()
    {
      return "ar";
    }

    // ---------- Every ----------

    [Fact]
    public void TestEveryMinute()
    {
      Assert.Equal("كل دقيقة", GetDescription("* * * * *"));
    }

    [Fact]
    public void TestEveryMinuteWithZeroSeconds()
    {
      Assert.Equal("كل دقيقة", GetDescription("0 * * * * *"));
    }

    [Fact]
    public void TestEverySecond()
    {
      Assert.Equal("كل ثانية", GetDescription("* * * * * *"));
    }

    [Fact]
    public void TestEveryHour()
    {
      Assert.Equal("كل ساعة", GetDescription("0 0 * * * ?"));
    }

    [Fact]
    public void TestEveryMinuteVerbose()
    {
      Options options = new Options();
      options.Verbose = true;

      Assert.Equal("كل دقيقة, كل ساعة، كل يوم", GetDescription("* * * * *", options));
    }

    // ---------- Time of day (12-hour, default for ar) ----------

    [Fact]
    public void TestDailyAtTimeMorning()
    {
      Assert.Equal("عند 11:30 صباحاً", GetDescription("30 11 * * *"));
    }

    [Fact]
    public void TestDailyAtTimeAfternoon()
    {
      Assert.Equal("عند 02:30 مساءً", GetDescription("30 14 * * *"));
    }

    [Fact]
    public void TestMidnight()
    {
      Assert.Equal("عند 12:00 صباحاً", GetDescription("0 0 * * *"));
    }

    [Fact]
    public void TestNoon()
    {
      Assert.Equal("عند 12:00 مساءً", GetDescription("0 12 * * *"));
    }

    [Fact]
    public void TestTimeWithSeconds()
    {
      Assert.Equal("عند 02:02:30 مساءً", GetDescription("30 02 14 * * *"));
    }

    [Fact]
    public void TestTwentyFourHourFormatWhenRequested()
    {
      Options options = new Options();
      options.Use24HourTimeFormat = true;

      Assert.Equal("عند 14:30", GetDescription("30 14 * * *", options));
    }

    [Fact]
    public void TestTwelveHourFormatWhenRequested()
    {
      Options options = new Options();
      options.Use24HourTimeFormat = false;

      Assert.Equal("عند 11:00 مساءً, الاثنين حتى الجمعة", GetDescription("0 23 ? * MON-FRI", options));
    }

    // ---------- Time lists and ranges ----------

    [Fact]
    public void TestTwoTimesDaily()
    {
      Assert.Equal("عند 09:30 صباحاً و 05:30 مساءً", GetDescription("30 9,17 * * *"));
    }

    [Fact]
    public void TestThreeTimesDaily()
    {
      Assert.Equal("عند 06:30 صباحاً, 02:30 مساءً و 04:30 مساءً", GetDescription("30 6,14,16 * * *"));
    }

    [Fact]
    public void TestMinuteRangeInSingleHour()
    {
      Assert.Equal("كل دقيقة من 11:00 صباحاً إلى 11:10 صباحاً", GetDescription("0-10 11 * * *"));
    }

    [Fact]
    public void TestHourRange()
    {
      Assert.Equal("من 09:00 صباحاً إلى 05:59 مساءً", GetDescription("0 9-17 * * *"));
    }

    // ---------- Days of week ----------

    [Fact]
    public void TestWeekdaysAtTime()
    {
      Assert.Equal("عند 11:30 صباحاً, الاثنين حتى الجمعة", GetDescription("30 11 * * 1-5"));
    }

    // ---------- Days of month ----------

    [Fact]
    public void TestDayOfMonth()
    {
      Assert.Equal("عند 12:23 مساءً، في اليوم 15 من الشهر", GetDescription("23 12 15 * *"));
    }

    [Fact]
    public void TestLastDayOfTheMonth()
    {
      Assert.Equal("عند 12:00 صباحاً، في آخر يوم من الشهر", GetDescription("0 0 L * *"));
    }

    [Fact]
    public void TestLastWeekdayOfTheMonth()
    {
      Assert.Equal("كل دقيقة، في آخر يوم عمل من الشهر", GetDescription("* * LW * *"));
    }

    [Fact]
    public void TestLastWeekdayOfTheMonth2()
    {
      Assert.Equal("كل دقيقة، في آخر يوم عمل من الشهر", GetDescription("* * WL * *"));
    }

    [Fact]
    public void TestFirstWeekdayOfTheMonth()
    {
      Assert.Equal("كل دقيقة، في أول يوم عمل من الشهر", GetDescription("* * 1W * *"));
    }

    [Fact]
    public void TestFirstWeekdayOfTheMonth2()
    {
      Assert.Equal("كل دقيقة، في أول يوم عمل من الشهر", GetDescription("* * W1 * *"));
    }

    [Fact]
    public void TestParticularWeekdayOfTheMonth()
    {
      Assert.Equal("كل دقيقة، في يوم العمل الأقرب إلى يوم 5 من الشهر", GetDescription("* * 5W * *"));
    }

    [Fact]
    public void TestSteppedDayOfMonthRange()
    {
      Assert.Equal("كل دقيقة, كل 3 يوم, من اليوم 1 إلى 10 من الشهر", GetDescription("* * 1-10/3 * *"));
    }

    // ---------- Months ----------

    [Fact]
    public void TestOneMonthOnly()
    {
      Assert.Equal("كل دقيقة, فقط في مارس", GetDescription("* * * 3 *"));
    }

    [Fact]
    public void TestTwoMonthsOnly()
    {
      Assert.Equal("كل دقيقة, فقط في مارس ويونيو", GetDescription("* * * 3,6 *"));
    }

    [Fact]
    public void TestMonthRangeInsideList()
    {
      Assert.Equal("كل دقيقة, فقط في يناير حتى مارس ويونيو", GetDescription("* * * 1-3,6 *"));
    }

    [Fact]
    public void TestMonthName()
    {
      Assert.Equal("عند 12:23 مساءً, فقط في يناير", GetDescription("23 12 * JAN *"));
    }

    [Fact]
    public void TestMonthNameRange()
    {
      Assert.Equal("عند 12:23 مساءً, يناير حتى فبراير", GetDescription("23 12 * JAN-FEB *"));
    }

    [Fact]
    public void TestListWithStepDropsArabicCommaBeforeLaterItems()
    {
      Assert.Equal("كل دقيقة, فقط في يناير وكل 2 شهر", GetDescription("* * * 1,*/2 *"));
      Assert.Equal("كل دقيقة, فقط يوم الاثنين وكل 2 من أيام الأسبوع", GetDescription("* * * * 1,*/2"));
    }

    [Fact]
    public void TestLastDayOffsetInListDropsArabicComma()
    {
      Assert.Equal("كل دقيقة، في اليوم 1 من الشهر و3 يوم قبل آخر يوم من الشهر", GetDescription("* * 1,L-3 * *"));
      Assert.Equal("كل دقيقة، 3 يوم قبل آخر يوم من الشهر و1 يوم قبل آخر يوم من الشهر", GetDescription("* * L-3,L-1 * *"));
    }

    [Fact]
    public void TestStartingDayDropsArabicComma()
    {
      Assert.Equal("عند 12:00 صباحاً, كل 3 يوم، بدءاً من اليوم 5 من الشهر", GetDescription("0 0 5/3 * *"));
    }

    [Fact]
    public void TestStartingDropsDoubledPreposition()
    {
      Assert.Equal("كل 10 ثانية، بدءاً من الثانية 5 من بداية الدقيقة", GetDescription("5/10 * * * * *"));
      Assert.Equal("كل 10 دقيقة، بدءاً من الدقيقة 5 من بداية الساعة", GetDescription("5/10 * * * *"));
      Assert.Equal("كل 3 ساعة، بدءاً من 01:00 صباحاً", GetDescription("0 1/3 * * *"));
    }
  }
}
