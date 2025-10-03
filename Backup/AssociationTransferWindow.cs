// Decompiled with JetBrains decompiler
// Type: AssociationTransferWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class AssociationTransferWindow
{
  private const int MaxLoanTransferWindows = 4;

  internal List<TransferWindow> TransferWindows { get; } = new List<TransferWindow>();

  internal DateTime StartDate { get; set; }

  internal DateTime EndDate { get; set; }

  internal DateTime NextStartDate { get; set; }

  internal int PercentComplete { get; set; }

  internal eWhichTransferWindow WindowId
  {
    get
    {
      return this.TransferWindows.Count > 0 && !this.TransferWindows[this.TransferWindows.Count > 1 ? 1 : 0].IsPreSeasonWindow ? eWhichTransferWindow.MidSeason : eWhichTransferWindow.PreSeason;
    }
  }

  internal void SortWindowsOrder()
  {
    if ((int) this.TransferWindows[0].startMonth <= (int) this.TransferWindows[1].startMonth)
      return;
    this.TransferWindows.Reverse(0, 2);
  }

  internal void Update(CountryAssociationID assocId, bool transferWindowAnalytics)
  {
    if (this.EndDate == DateTime.MinValue)
    {
      this.StartDate = this.NextStartDate;
      if (!(Game.instance.CurrentDate >= this.StartDate))
        return;
      this.EndDate = this.CalculateCurrentTransferWindowEndDate;
      this.NextStartDate = this.CalculateNextTransferWindowDate;
      this.StartDate = new DateTime(Game.instance.CurrentDate.Year, Game.instance.CurrentDate.Month, 1);
      if (!transferWindowAnalytics)
        return;
      AnalyticsController.LogEvent("transferWindowOpen", "saveID", FirebaseEventParam.GetsaveUIDParamValue());
    }
    else
    {
      if (!(Game.instance.CurrentDate >= this.EndDate))
        return;
      if (transferWindowAnalytics)
        AnalyticsController.LogEvent("transferWindowShut", "saveID", FirebaseEventParam.GetsaveUIDParamValue());
      this.EndDate = this.CalculateCurrentTransferWindowEndDate;
      this.NextStartDate = this.CalculateNextTransferWindowDate;
      this.StartDate = DateTime.MinValue;
      this.PercentComplete = this.CalculatePercentComplete;
    }
  }

  private int CalculatePercentComplete
  {
    get
    {
      if (!(this.StartDate != DateTime.MinValue) || !(this.EndDate != DateTime.MinValue))
        return 100;
      double totalDays = (this.EndDate - this.StartDate).TotalDays;
      return (int) ((Game.instance.CurrentDate - this.StartDate).TotalDays / totalDays * 100.0);
    }
  }

  private DateTime CalculateCurrentTransferWindowEndDate
  {
    get
    {
      DateTime transferWindowEndDate = DateTime.MinValue;
      if (this.TransferWindows.Count > 0)
      {
        DateTime currentDate = Game.instance.CurrentDate;
        int day = currentDate.Day;
        int month = currentDate.Month;
        foreach (TransferWindow transferWindow in this.TransferWindows)
        {
          int startDay = (int) transferWindow.startDay;
          int startMonth = (int) transferWindow.startMonth;
          int endDay = (int) transferWindow.endDay;
          int endMonth = (int) transferWindow.endMonth;
          if (startMonth <= endMonth)
          {
            if (month >= startMonth && month <= endMonth && (month != startMonth && month != endMonth || month == startMonth && day >= startDay || month == endMonth && day <= endDay))
              transferWindowEndDate = new DateTime(currentDate.Year, endMonth, endDay, 23, 59, 0);
          }
          else if (startMonth > endMonth && (month >= startMonth || month <= endMonth) && (month != startMonth && month != endMonth || month == startMonth && day >= startDay || month == endMonth && day <= endDay))
          {
            if (month >= startMonth)
            {
              try
              {
                transferWindowEndDate = new DateTime(currentDate.Year + 1, endMonth, endDay, 23, 59, 0);
              }
              catch (Exception ex)
              {
                if (endMonth == 2)
                {
                  if (endDay == 29)
                    transferWindowEndDate = new DateTime(currentDate.Year + 1, endMonth, endDay - 1, 23, 59, 0);
                }
              }
            }
            else
              transferWindowEndDate = new DateTime(currentDate.Year, endMonth, endDay, 23, 59, 0);
          }
        }
      }
      return transferWindowEndDate;
    }
  }

  internal List<DateTime> ValidLoanEndDates(CountryAssociationID assocId)
  {
    List<DateTime> dateTimeList = new List<DateTime>();
    DateTime theDate1 = Game.instance.CurrentDate;
    if (this.CalculatePercentComplete == 100)
      theDate1 = this.NextTransferWindowStartDate(theDate1);
    int year = theDate1.Year;
    byte seasonOneEnd = Game.instance.g_association[assocId].GetTopDivision().SeasonOneEnd;
    for (int index = 0; index < 4; ++index)
    {
      DateTime theDate2 = this.NextTransferWindowStartDate(theDate1);
      if (this.NextTransferWindowIsPreSeason(theDate2))
      {
        DateTime nthDayOfMonth = TimeDateHelpers.GetNthDayOfMonth(1, DayOfWeek.Saturday, (int) seasonOneEnd, year);
        theDate2 = nthDayOfMonth < Game.instance.CurrentDate ? TimeDateHelpers.GetNthDayOfMonth(1, DayOfWeek.Saturday, (int) seasonOneEnd, year + 1) : nthDayOfMonth;
        ++year;
      }
      dateTimeList.Add(theDate2);
      theDate1 = theDate2.AddDays(1.0);
    }
    if (!this.NextTransferWindowIsPreSeason(theDate1))
      dateTimeList.RemoveAt(1);
    dateTimeList.RemoveAt(2);
    return dateTimeList;
  }

  internal DateTime NextPreSeasonStartDate
  {
    get
    {
      DateTime theDate = Game.instance.CurrentDate;
      do
      {
        theDate = this.NextTransferWindowStartDate(theDate);
      }
      while (!this.NextTransferWindowIsPreSeason(theDate));
      return theDate;
    }
  }

  internal DateTime CalculateNextTransferWindowDate
  {
    get => this.NextTransferWindowStartDate(Game.instance.CurrentDate);
  }

  private DateTime NextTransferWindowStartDate(DateTime theDate)
  {
    DateTime dateTime = DateTime.MinValue;
    int month = theDate.Month;
    foreach (TransferWindow transferWindow in this.TransferWindows)
    {
      if ((int) transferWindow.startMonth == month && (int) transferWindow.startDay > theDate.Day)
      {
        dateTime = new DateTime(theDate.Year, month, (int) transferWindow.startDay);
        break;
      }
      if ((int) transferWindow.startMonth > month)
      {
        dateTime = new DateTime(theDate.Year, (int) transferWindow.startMonth, (int) transferWindow.startDay);
        break;
      }
    }
    if (dateTime == DateTime.MinValue && this.TransferWindows.Count > 0)
      dateTime = new DateTime(theDate.Year + 1, (int) this.TransferWindows[0].startMonth, (int) this.TransferWindows[0].startDay);
    return dateTime;
  }

  private bool NextTransferWindowIsPreSeason(DateTime theDate)
  {
    bool flag = false;
    foreach (TransferWindow transferWindow in this.TransferWindows)
    {
      if ((int) transferWindow.startMonth > theDate.Month || (int) transferWindow.startMonth == theDate.Month && (int) transferWindow.startDay >= theDate.Day)
      {
        flag = transferWindow.IsPreSeason;
        break;
      }
    }
    return flag;
  }

  internal bool IsBigPlayerBidPeriod
  {
    get
    {
      double calculatePercentComplete = (double) this.CalculatePercentComplete;
      return calculatePercentComplete >= 30.0 && calculatePercentComplete <= 90.0;
    }
  }

  internal DateTime MidSeasonTransferWindowDate
  {
    get
    {
      if (this.TransferWindows.Count <= 1)
        return DateTime.MinValue;
      TransferWindow transferWindow = this.TransferWindows[0];
      return new DateTime(Game.instance.CurrentDate.Year, (int) transferWindow.startMonth, (int) transferWindow.startDay);
    }
  }

  internal bool WindowsExist => this.TransferWindows.Count > 0;
}
