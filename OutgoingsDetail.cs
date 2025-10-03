// Decompiled with JetBrains decompiler
// Type: OutgoingsDetail
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
internal class OutgoingsDetail
{
  internal double PlayerWages { get; set; }

  internal double StaffWages { get; set; }

  internal double Grounds { get; set; }

  internal double Training { get; set; }

  internal double Youth { get; set; }

  internal double Transfers { get; set; }

  internal double Admin { get; set; }

  internal double Overhead { get; set; }

  internal double Other { get; set; }

  internal double WeeklyOutgoings { get; set; }

  internal double SeasonOutgoings { get; set; }

  internal void AssignWeeklyOutgoings(BalanceSheet balanceSheet)
  {
    this.WeeklyOutgoings = balanceSheet.PlayerWages + balanceSheet.StaffWages + balanceSheet.GroundMaintenance + balanceSheet.TrainingGround + balanceSheet.YouthAcademy + balanceSheet.TransfersOut + balanceSheet.Administration + balanceSheet.Overheads + balanceSheet.OtherOutgoings;
  }

  internal void AssignSeasonOutgoings()
  {
    this.SeasonOutgoings = this.PlayerWages + this.StaffWages + this.Grounds + this.Training + this.Youth + this.Transfers + this.Admin + this.Overhead + this.Other;
  }
}
