// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonTime
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable enable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonTime
{
  public string? DateSeason { get; set; }

  public 
  #nullable disable
  string HowLong { get; set; }

  public int Transfers { get; set; }

  public int FreeSigned { get; set; }

  public int FreeReleased { get; set; }

  public int TotalPlayers { get; set; }

  public int ClubPlayers { get; set; }

  public int FreePlayers { get; set; }

  public int RetiredPlayers { get; set; }

  public int LoanedPlayers { get; set; }
}
