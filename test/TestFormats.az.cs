using Xunit;

namespace CronExpressionDescriptor.Test
{
    /// <summary>
    /// Tests for Azerbaijani translation
    /// </summary>
    public class TestFormatsAZ : Support.BaseTestFormats
    {
        protected override string GetLocale()
        {
            return "az";
        }

        [Theory]
        [InlineData("* * * * *", "Hər dəqiqə")]
        [InlineData("0 0 * * * ?", "Hər saat")]
        [InlineData("* * * * * *", "Hər saniyə")]
        [InlineData("*/45 * * * * *", "Hər 45 saniyədən bir")]
        [InlineData("*/5 * * * *", "Hər 5 dəqiqədən bir")]
        [InlineData("30 11 * * *", "Saat 11:30")]
        [InlineData("0-10 11 * * *", "Saat 11:00 və 11:10 arasında hər dəqiqə")]
        [InlineData("30 6,14,16 * * *", "Saat 06:30, 14:30 və 16:30")]
        [InlineData("0 23 ? * MON-FRI", "Saat 23:00, bazar ertəsi ilə cümə arasında")]
        [InlineData("46 9 * * 1", "Saat 09:46, yalnız bazar ertəsi günü")]
        [InlineData("23 12 15 * *", "Saat 12:23, ayın 15 tarixində")]
        [InlineData("23 12 * JAN *", "Saat 12:23, yalnız yanvar ayında")]
        [InlineData("* * * 3,6 *", "Hər dəqiqə, yalnız mart və iyun ayında")]
        [InlineData("23 12 * JAN-FEB * 2013-2014", "Saat 12:23, yanvar ilə fevral arasında, 2013 ilə 2014 arasında")]
        [InlineData("* * * * MON#3", "Hər dəqiqə, ayın üçüncü bazar ertəsi günü")]
        [InlineData("* * * * 4L", "Hər dəqiqə, ayın sonuncu cümə axşamı günü")]
        [InlineData("*/5 * L JAN *", "Hər 5 dəqiqədən bir, ayın son günü, yalnız yanvar ayında")]
        [InlineData("0 0 L-2 * *", "Saat 00:00, ayın son günündən 2 gün əvvəl")]
        [InlineData("* * LW * *", "Hər dəqiqə, ayın son iş günü")]
        [InlineData("* * 1W * *", "Hər dəqiqə, ayın ilk iş günü")]
        [InlineData("* * 5W * *", "Hər dəqiqə, ayın 5 tarixinə ən yaxın iş günü")]
        [InlineData("5-10 30-35 10-12 * * *", "Dəqiqənin 5 və 10 saniyələri arasında, saatın 30 və 35 dəqiqələri arasında, 10:00 ilə 12:59 arasında")]
        [InlineData("30 */5 * * * *", "Dəqiqəni 30 saniyə keçəndə, hər 5 dəqiqədən bir")]
        [InlineData("0 30 10-13 ? * WED,FRI", "Saatı 30 dəqiqə keçəndə, 10:00 ilə 13:59 arasında, yalnız çərşənbə və cümə günü")]
        [InlineData("2-59/3 1,9,22 11-26 1-6 ?", "Hər 3 dəqiqədən bir, saatın 2 və 59 dəqiqələri arasında, saat 01:00, 09:00, və 22:00, ayın 11 və 26 tarixləri arasında, yanvar ilə iyun arasında")]
        [InlineData("5/30 * * * * ?", "Hər 30 saniyədən bir, başlanğıc: dəqiqəni 5 saniyə keçəndə")]
        [InlineData("0 5 7 2/3 * ? *", "Saat 07:05, 3 gündən bir, başlanğıc: ayın 2 tarixində")]
        [InlineData("0 5 7 ? 3/2 ? *", "Saat 07:05, 2 aydan bir, mart ilə dekabr arasında")]
        [InlineData("0 5 7 ? * 2/3 *", "Saat 07:05, həftənin hər 3 günündən bir, çərşənbə axşamı ilə şənbə arasında")]
        [InlineData("0 5 7 ? * ? 2016/4", "Saat 07:05, 4 ildən bir, 2016 ilə 9999 arasında")]
        [InlineData("0 0/30 8-9 5,20 * ?", "Hər 30 dəqiqədən bir, 08:00 ilə 09:59 arasında, ayın 5 və 20 tarixində")]
        [InlineData("* * * * * 2013,2014", "Hər dəqiqə, yalnız 2013 və 2014 ilində")]
        public void TestDescription(string expression, string expected)
        {
            Assert.Equal(expected, GetDescription(expression));
        }
    }
}
