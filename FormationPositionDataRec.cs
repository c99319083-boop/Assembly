// Decompiled with JetBrains decompiler
// Type: FormationPositionDataRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class FormationPositionDataRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int FormationId { get; set; }

  public int XCoord { get; set; }

  public int YCoord { get; set; }
}
