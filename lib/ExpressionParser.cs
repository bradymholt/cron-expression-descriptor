using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;

namespace CronExpressionDescriptor
{
  /// <summary>
  /// Cron Expression Parser
  /// </summary>
  public class ExpressionParser
  {
    /* Cron reference

      ┌───────────── minute (0 - 59)
      │ ┌───────────── hour (0 - 23)
      │ │ ┌───────────── day of month (1 - 31)
      │ │ │ ┌───────────── month (1 - 12)
      │ │ │ │ ┌───────────── day of week (0 - 6) (Sunday to Saturday; 7 is also Sunday on some systems)
      │ │ │ │ │
      │ │ │ │ │
      │ │ │ │ │
      * * * * *  command to execute

     */

    private string m_expression;
    private Options m_options;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionParser"/> class
    /// </summary>
    /// <param name="expression">The cron expression string</param>
    /// <param name="options">Parsing options</param>
    public ExpressionParser(string expression, Options options)
    {
      m_expression = expression;
      m_options = options;
    }

    /// <summary>
    /// Parses the cron expression string
    /// </summary>
    /// <returns>A 7 part string array, one part for each component of the cron expression (seconds, minutes, etc.)</returns>
    public string[] Parse()
    {
      string[] parsed = Enumerable.Repeat(string.Empty, 7).ToArray();

      if (string.IsNullOrEmpty(m_expression))
      {
        throw new MissingFieldException("Field 'expression' not found.");
      }
      else
      {
        string[] expressionPartsTemp = m_expression.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

        if (expressionPartsTemp.Length < 5)
        {
          throw new FormatException(string.Format("Error: Expression only has {0} parts.  At least 5 part are required.", expressionPartsTemp.Length));
        }
        else if (expressionPartsTemp.Length == 5)
        {
          //5 part cron so shift array past seconds element
          Array.Copy(expressionPartsTemp, 0, parsed, 1, 5);
        }
        else if (expressionPartsTemp.Length == 6)
        {
          /* We will detect if this 6 part expression has a year specified and if so we will shift the parts and treat the 
             first part as a minute part rather than a second part. 

             Ways we detect:
               1. Last part has a literal year in it (i.e. 2020, 2020-2030 or 2020/2), which a day of week never has
               2. 3rd or 5th part is specified as "?" (DOM or DOW)
          */                    
          bool isYearWithNoSecondsPart = Regex.IsMatch(expressionPartsTemp[5], "\\d{4}") || expressionPartsTemp[4] == "?" || expressionPartsTemp[2] == "?";

          if (isYearWithNoSecondsPart)
          {
            // Shift parts over by one
            Array.Copy(expressionPartsTemp, 0, parsed, 1, 6);
          }
          else
          {
            Array.Copy(expressionPartsTemp, 0, parsed, 0, 6);
          }
        }
        else if (expressionPartsTemp.Length == 7)
        {
          parsed = expressionPartsTemp;
        }
        else
        {
          throw new FormatException(string.Format("Error: Expression has too many parts ({0}).  Expression must not have more than 7 parts.", expressionPartsTemp.Length));
        }
      }

      NormalizeExpression(parsed);

      return parsed;
    }

    /// <summary>
    /// Converts cron expression components into consistent, predictable formats.
    /// </summary>
    /// <param name="expressionParts">A 7 part string array, one part for each component of the cron expression</param>
    private void NormalizeExpression(string[] expressionParts)
    {
      // Special characters are case-insensitive (Quartz upper-cases the whole expression), so "5l" is "5L"
      for (int i = 0; i < expressionParts.Length; i++)
      {
        expressionParts[i] = expressionParts[i].ToUpperInvariant();
      }

      // Convert ? to * only for DOM and DOW
      expressionParts[3] = expressionParts[3].Replace("?", "*");
      expressionParts[5] = expressionParts[5].Replace("?", "*");

      // Day of month and day of week are combined with AND only when one of them starts with "*" (as in Vixie cron
      // and cronie), otherwise with OR. So "0 0 5,* * MON" runs every day, while "0 0 *,5 * MON" runs on Mondays.
      foreach (int[] dayParts in new[] { new[] { 3, 5 }, new[] { 5, 3 } })
      {
        string part = expressionParts[dayParts[0]];
        string otherPart = expressionParts[dayParts[1]];
        if (HasWildcardListItem(part, dayParts[0]) && !part.StartsWith("*") && !otherPart.StartsWith("*"))
        {
          expressionParts[dayParts[1]] = "*";
        }
      }

      // A list that has "*" (or "*/1") as one of its items covers every value ("*,5" and "*/1,L-2" are "*")
      for (int i = 0; i < expressionParts.Length; i++)
      {
        if (HasWildcardListItem(expressionParts[i], i))
        {
          expressionParts[i] = "*";
        }
      }

      // Convert a step from the first value ("0/" or "1/") to */. With Sunday as 0, a day of week "1/" starts on
      // Monday, so it is not */.
      for (int i = 0; i < expressionParts.Length; i++)
      {
        string startPrefix = GetFirstValue(i) + "/";
        if (expressionParts[i].StartsWith(startPrefix))
        {
          expressionParts[i] = "*/" + expressionParts[i].Substring(startPrefix.Length);
        }
      }

      if (m_options.DayOfWeekStartIndexZero)
      {
        // "0-7" (or "SUN-7") runs from Sunday to Sunday again, i.e. every day. Read it as 0-6 so that
        // 7 => 0 below does not turn it into "0-0" (Sunday through Sunday).
        expressionParts[5] = string.Join(",", expressionParts[5].Split(',').Select(item =>
          Regex.Replace(item, @"^(0|SUN)-7(?=/|$)", "$1-6", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)));
      }

      // Adjust DOW based on dayOfWeekStartIndexZero option
      expressionParts[5] = Regex.Replace(expressionParts[5], @"(^\d)|([^#/\s]\d)", t =>
      { //skip anything preceding by # or /
        string dowDigits = Regex.Replace(t.Value, @"\D", ""); // extract digit part (i.e. if "-2" or ",2", just take 2)
        string dowDigitsAdjusted = dowDigits;

        if (m_options.DayOfWeekStartIndexZero)
        {
          // "7" also means Sunday so we will convert to "0" to normalize it
          if (dowDigits == "7")
          {
            dowDigitsAdjusted = "0";
          }
        }
        else
        {
          // If dayOfWeekStartIndexZero==false, Sunday is specified as 1 and Saturday is specified as 7.
          // To normalize, we will shift the  DOW number down so that 1 becomes 0, 2 becomes 1, and so on.
          dowDigitsAdjusted = (Int32.Parse(dowDigits) - 1).ToString();
        }

        return t.Value.Replace(dowDigits, dowDigitsAdjusted);
      });

      // Convert DOW 'L' to '6' (Saturday), also when it is one item of a list ("1,L")
      expressionParts[5] = string.Join(",", expressionParts[5].Split(',').Select(item => item == "L" ? "6" : item));

      // Convert SUN-SAT format to 0-6 format
      for (int i = 0; i <= 6; i++)
      {
        DayOfWeek currentDay = (DayOfWeek)i;
        string currentDayOfWeekDescription = currentDay.ToString().Substring(0, 3).ToUpperInvariant();
        expressionParts[5] = Regex.Replace(expressionParts[5], currentDayOfWeekDescription, i.ToString(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

      }

      // Sunday can be written as both 0 and 7 ("0,7"), which are the same item once normalized; list it once
      string[] dowItems = expressionParts[5].Split(',');
      expressionParts[5] = string.Join(",", dowItems.Where((item, index) => item == "" || Array.IndexOf(dowItems, item) == index));

      // Convert JAN-DEC format to 1-12 format
      for (int i = 1; i <= 12; i++)
      {
        DateTime currentMonth = new DateTime(DateTime.Now.Year, i, 1);
        string currentMonthDescription = currentMonth.ToString("MMM", CultureInfo.InvariantCulture).ToUpperInvariant();
        expressionParts[4] = Regex.Replace(expressionParts[4], currentMonthDescription, i.ToString(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
      }

      // Convert 0 second to (empty)
      if (expressionParts[0] == "0")
      {
        expressionParts[0] = string.Empty;
      }

      // If time interval is specified for seconds or minutes and next time part is single item, make it a "self-range" so
      // the expression can be interpreted as an interval 'between' range.
      //     For example:
      //     0-20/3 9 * * * => 0-20/3 9-9 * * * (9 => 9-9)
      //     */5 3 * * * => */5 3-3 * * * (3 => 3-3)
      if (expressionParts[2].IndexOfAny(new char[] { '*', '-', ',', '/' }) == -1
        && (Regex.IsMatch(expressionParts[1], @"\*|\/") || Regex.IsMatch(expressionParts[0], @"\*|\/")))
      {
        expressionParts[2] += $"-{expressionParts[2]}";
      }

      // Loop through all parts and apply global normalization
      for (int i = 0; i < expressionParts.Length; i++)
      {
        // convert all '*/1' to '*'
        if (expressionParts[i] == "*/1")
        {
          expressionParts[i] = "*";
        }

        /* Convert Month,DOW,Year step values with a starting value (i.e. not '*') to between expressions.
           This allows us to reuse the between expression handling for step values.

           For Example:
            - month part '3/2' will be converted to '3-12/2' (every 2 months between March and December)
            - DOW part '3/2' will be converted to '3-6/2' (every 2 days between Tuesday and Saturday)
        */

        if (expressionParts[i].Contains("/"))
        {
          string stepRangeThrough = null;
          switch (i)
          {
            case 4: stepRangeThrough = "12"; break;
            case 5: stepRangeThrough = "6"; break;
            case 6: stepRangeThrough = "9999"; break;
            default: stepRangeThrough = null; break;
          }

          // A DOW list whose step comes last (e.g. 'TUE,FRI/4') is a weekly interval for the whole list, so
          // it is left as is.
          bool isWeeklyInterval = i == 5 && expressionParts[i].Contains(",")
              && !expressionParts[i].Split('/')[1].Contains(",");

          if (stepRangeThrough != null && !isWeeklyInterval)
          {
            // Each list item is converted on its own (e.g. month part '3/2,12' becomes '3-12/2,12')
            expressionParts[i] = string.Join(",", expressionParts[i].Split(',')
                .Select(item =>
                {
                  if (!item.Contains("/") || item.IndexOfAny(new char[] { '*', '-' }) != -1)
                  {
                    return item;
                  }

                  string[] parts = item.Split('/');
                  return string.Format("{0}-{1}/{2}", parts[0], stepRangeThrough, parts[1]);
                }));
          }
        }
      }
    }

    private bool HasWildcardListItem(string expressionPart, int partIndex)
    {
      // "*/1" and "<first value>/1" also cover every value
      string firstValueStep = GetFirstValue(partIndex) + "/1";
      return expressionPart.Contains(",")
        && expressionPart.Split(',').Any(item => item == "*" || item == "*/1" || item == firstValueStep);
    }

    // Seconds, minutes, hours and (zero-based) day of week start at 0; the rest start at 1
    private string GetFirstValue(int partIndex)
    {
      return partIndex <= 2 || (partIndex == 5 && m_options.DayOfWeekStartIndexZero) ? "0" : "1";
    }
  }
}
