// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SeasonEndRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable enable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SeasonEndRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string? Time { get; set; }

  public string? Date { get; set; }

  public int Players { get; set; }

  public int RetPlayers { get; set; }

  public int ActPlayers { get; set; }

  public int FreeAgents { get; set; }

  public int PlayerWithClub { get; set; }

  public int ActPrimePlayers { get; set; }

  public int ClubsWithoutManagers { get; set; }
}
