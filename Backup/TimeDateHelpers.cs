// Decompiled with JetBrains decompiler
// Type: TimeDateHelpers
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
public static class TimeDateHelpers
{
  public const int DaysInAWeek = 7;
  public const int WeeksInAYear = 52;
  public const int MonthsInAYear = 12;
  public static List<string> UnsupportedCultures = new List<string>()
  {
    "th-TH"
  };

  public static DateTime GetStartOfMonth(DateTime date)
  {
    return new DateTime(date.Year, date.Month, 1, 0, 0, 0);
  }

  public static DateTime GetEndOfMonth(DateTime date)
  {
    int daysInMonth = TimeDateHelpers.GetDaysInMonth(date);
    return new DateTime(date.Year, date.Month, daysInMonth, 23, 59, 59);
  }

  public static int GetDaysInMonth(DateTime date) => DateTime.DaysInMonth(date.Year, date.Month);

  public static DateTime GetNthDayOfMonth(int index, DayOfWeek day, int month, int year)
  {
    DateTime now = DateTime.Now;
    if (year == 0)
      year = now.Year;
    if (month == 0)
      month = now.Month;
    if (month == 13)
    {
      ++year;
      month = 1;
    }
    int day1 = 1;
    DateTime nthDayOfMonth = new DateTime(year, month, day1, 0, 0, 0, 0);
    int dayOfWeek = (int) nthDayOfMonth.DayOfWeek;
    while (nthDayOfMonth.DayOfWeek != day)
      nthDayOfMonth = new DateTime(year, month, ++day1, 0, 0, 0, 0);
    switch (index)
    {
      case 2:
        nthDayOfMonth = nthDayOfMonth.AddDays(7.0);
        break;
      case 3:
        nthDayOfMonth = nthDayOfMonth.AddDays(14.0);
        break;
      case 4:
        nthDayOfMonth = nthDayOfMonth.AddDays(21.0);
        break;
      case 5:
        nthDayOfMonth = nthDayOfMonth.AddDays(28.0);
        if (nthDayOfMonth.Month != month)
        {
          nthDayOfMonth = DateTime.MinValue;
          break;
        }
        break;
    }
    return nthDayOfMonth;
  }

  public static string FormatShortDateForVersion(DateTime date)
  {
    string locale = TimeDateHelpers.GetLocale();
    switch (locale)
    {
      case "zh-CN":
        return date.ToString("yyyy-MM-dd", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
      case "ko-KR":
        return date.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
      default:
        return Constants.usingRTL ? date.ToString("dd MM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : date.ToString("dd MMM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    }
  }

  public static string FormatShortDateForFixture(DateTime date)
  {
    string locale = TimeDateHelpers.GetLocale();
    switch (locale)
    {
      case "zh-CN":
        return date.ToString("yyyy-MM-dd", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
      case "ko-KR":
        return date.ToString("yyyy년 M월 d일 HH:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
      default:
        int num = Constants.usingRTL ? 1 : 0;
        return date.ToString("dd MMM H:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    }
  }

  public static string FormatDayAndTimeForVersion(DateTime date)
  {
    return date.ToString("ddd HH:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static string FormatShorterDateForVersion(DateTime date)
  {
    return date.ToString("dd/MM/yy", (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static string FormatTimeOnly(DateTime date)
  {
    return date.ToString("HH:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static string GetMonthAbrvAndDate(DateTime date)
  {
    return date.ToString("MMM dd", (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static DateTime GetFirstOfMonthDate(DateTime thedate)
  {
    return new DateTime(thedate.Year, thedate.Month, 1, 0, 0, 0);
  }

  public static DateTime UnixTimeStampToDateTimeMilliseconds(long timestamp)
  {
    return new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds((double) timestamp).ToLocalTime();
  }

  public static string Format(this DateTime date, string format)
  {
    return date.ToString(format, (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static string HourMinDateMonthYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("yyyy년 M월 d일 tt hh시 mm분", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("HH:mm dd/MM/yy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonth(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd/MM", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonthAbbrv(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("dd MM", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd MMM", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonthYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd/MM/yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DayAbbrvDateMonthAbbrvYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("dd MM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("ddd dd MMM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonthAbbrvYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("dd MM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd MMM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonthAbbrvShortYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("dd MM yy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd MMM yy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DateMonthAbbrvYearHourMinutes(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("yyyy년 M월 d일 tt hh시 mm분", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("dd MM yyyy HH:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("d MMM yyyy HH:mm", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string MonthAndYear(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    if (locale == "ko-KR")
      return dateTime.ToString("yyyy년 M월", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
    return Constants.usingRTL ? dateTime.ToString("MM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("MMMM yyyy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string DayName(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dddd", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string MonthName(this DateTime dateTime)
  {
    return dateTime.ToString("MMMM", (IFormatProvider) CultureInfo.CreateSpecificCulture(TimeDateHelpers.GetLocale()));
  }

  public static string NumericDate(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("yyyy년 M월 d일", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd/MM/yy", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string NumericDateTime(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("yyyy년 M월 d일 tt hh시 mm분 ss초", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("dd/MM/yy HH:mm:ss", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  public static string AbbrvDateTimeOfDay(this DateTime dateTime)
  {
    string locale = TimeDateHelpers.GetLocale();
    return locale == "ko-KR" ? dateTime.ToString("yyyy년 M월 d일 tt hh시 mm분", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale)) : dateTime.ToString("MMM dd, yyyy HH:mm tt", (IFormatProvider) CultureInfo.CreateSpecificCulture(locale));
  }

  private static string GetLocale()
  {
    string locale = Helpers.GetLocale();
    if (TimeDateHelpers.UnsupportedCultures.Contains(locale))
      locale = "en-EN";
    return locale;
  }

  public static double GetProgressToDate(
    this DateTime dateTime,
    DateTime firstDate,
    DateTime secondDate)
  {
    int days = (secondDate - firstDate).Days;
    return (double) Math.Min((dateTime - firstDate).Days, days) / (double) days * 100.0;
  }
}
