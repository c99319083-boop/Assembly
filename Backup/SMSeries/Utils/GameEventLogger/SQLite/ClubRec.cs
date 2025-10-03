// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.ClubRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class ClubRec
{
  public string SeasonId { get; set; }

  public int ClubId { get; set; }

  public string Name { get; set; }

  public string Country { get; set; }

  public int DivId { get; set; }

  public int ManagerId { get; set; }

  public int ManagerAge { get; set; }

  public string ManagerName { get; set; }

  public int SquadSize { get; set; }

  public int AverageAge { get; set; }

  public int U23Count { get; set; }

  public int PrimeCount { get; set; }

  public int O29Count { get; set; }

  public int Top15Rating { get; set; }

  public int Top15AverageAge { get; set; }

  public int AvailableFunds { get; set; }

  public int TransferTier { get; set; }
}
