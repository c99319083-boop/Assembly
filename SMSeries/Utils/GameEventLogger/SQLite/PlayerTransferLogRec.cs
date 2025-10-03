// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerTransferLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerTransferLogRec
{
  public string Date { get; set; }

  public int Fee { get; set; }

  public int FromCompetitionId { get; set; }

  public int FromClubId { get; set; }

  public string FromClubName { get; set; }

  public int ToCompetitionId { get; set; }

  public int ToClubId { get; set; }

  public string ToClubName { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int Age { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int PotentialSkill { get; set; }

  public int Potential { get; set; }
}
