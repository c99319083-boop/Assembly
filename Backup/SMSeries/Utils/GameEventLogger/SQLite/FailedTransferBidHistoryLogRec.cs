// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.FailedTransferBidHistoryLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable enable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class FailedTransferBidHistoryLogRec
{
  public string? Date { get; set; }

  public string? Reason { get; set; }

  public int Count { get; set; }

  public void Add(PlayerTransferSuitability reason, int failedBidCount)
  {
    this.Date = Game.instance.CurrentDate.ToString("yy-MM-dd");
    this.Count = failedBidCount;
    this.Reason = reason.ToString();
  }
}
