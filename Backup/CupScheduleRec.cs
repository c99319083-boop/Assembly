// Decompiled with JetBrains decompiler
// Type: CupScheduleRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class CupScheduleRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short cupdataid { get; set; }

  public int numteams { get; set; }

  public string weeknum { get; set; }

  public string weeknum2 { get; set; }

  public int legs { get; set; }

  public int roundnumber { get; set; }

  public int byenumteams { get; set; }

  public int midweek { get; set; }

  public string roundname { get; set; }

  public int newTeams { get; set; }

  public bool extratime { get; set; }

  public bool continental { get; set; }

  public string location { get; set; }
}
