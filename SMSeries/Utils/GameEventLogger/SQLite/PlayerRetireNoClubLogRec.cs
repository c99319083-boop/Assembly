// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRetireNoClubLogRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRetireNoClubLogRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string Date { get; set; }

  public int NationalityId { get; set; }

  public string Nationality { get; set; }

  public int PlayerId { get; set; }

  public string PlayerName { get; set; }

  public int Age { get; set; }

  public string DateOfBirth { get; set; }

  public int Position { get; set; }

  public int Skill { get; set; }

  public int Potential { get; set; }

  public int Category { get; set; }

  public int Clubs { get; set; }

  public int Appearances { get; set; }
}
