// Decompiled with JetBrains decompiler
// Type: SponsorData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
internal class SponsorData
{
  internal int SeasonAmount { get; private set; }

  internal int MonthlyAmount { get; private set; }

  internal int WeeklyAmount { get; private set; }

  internal double MonthsPassed { get; private set; }

  public double CurrentSeasonEarnings => (double) this.MonthlyAmount * this.MonthsPassed;

  public SponsorData(Sponsor sponsor = null)
  {
    if (sponsor == null)
      return;
    this.SeasonAmount = sponsor.GetPerSeasonAmount();
    this.MonthlyAmount = this.SeasonAmount / 12;
    this.WeeklyAmount = this.MonthlyAmount / 4;
    this.MonthsPassed = this.CalculateMonthsPassed();
  }

  private double CalculateMonthsPassed()
  {
    DateTime dateSponsorTaken = Game.instance.CurrentManagedClub.DateSponsorTaken;
    return Math.Floor(Math.Round((double) Game.instance.CurrentDate.Subtract(dateSponsorTaken).Days / 30.436875, 1)) + 1.0;
  }
}
