// Decompiled with JetBrains decompiler
// Type: PlayerAwardRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class PlayerAwardRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Date { get; set; }

  public string SeasonId { get; set; }

  public int AwardType { get; set; }

  public int Month { get; set; }

  public int CompetitionType { get; set; }

  public int CompetitionId { get; set; }

  public int PlayerId { get; set; }

  public short ClubId { get; set; }

  public float AverageRating { get; set; }

  public short Goals { get; set; }

  public short CleanSheets { get; set; }
}
