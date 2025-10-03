// Decompiled with JetBrains decompiler
// Type: TransferWindow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class TransferWindow
{
  public short startDay { get; set; }

  public short startMonth { get; set; }

  public short endDay { get; set; }

  public short endMonth { get; set; }

  public bool IsPreSeason { get; set; }

  public TransferWindow(TransferWindowRec transferWindowRec)
  {
    this.startDay = (short) transferWindowRec.StartDay;
    this.startMonth = (short) transferWindowRec.StartMonth;
    this.endDay = (short) transferWindowRec.EndDay;
    this.endMonth = (short) transferWindowRec.EndMonth;
    if (transferWindowRec.IsPreSeason != 1)
      return;
    this.IsPreSeason = true;
  }

  internal bool IsPreSeasonWindow
  {
    get
    {
      DateTime currentDate = Game.instance.CurrentDate;
      return (int) this.endMonth > (int) this.startMonth ? currentDate.Month >= (int) this.startMonth && currentDate.Month <= (int) this.endMonth : currentDate.Month >= (int) this.startMonth || currentDate.Month <= (int) this.endMonth;
    }
  }
}
