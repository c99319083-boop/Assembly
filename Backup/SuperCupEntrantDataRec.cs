// Decompiled with JetBrains decompiler
// Type: SuperCupEntrantDataRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class SuperCupEntrantDataRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public short competitionId { get; set; }

  public short clubId { get; set; }

  public short compStage { get; set; }
}
