// Decompiled with JetBrains decompiler
// Type: FormationSquadPositionDataRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class FormationSquadPositionDataRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int FormationId { get; set; }

  public int NumGK { get; set; }

  public int NumDL { get; set; }

  public int NumDC { get; set; }

  public int NumDR { get; set; }

  public int NumDML { get; set; }

  public int NumDMC { get; set; }

  public int NumDMR { get; set; }

  public int NumML { get; set; }

  public int NumMC { get; set; }

  public int NumMR { get; set; }

  public int NumAML { get; set; }

  public int NumAMC { get; set; }

  public int NumAMR { get; set; }

  public int NumFL { get; set; }

  public int NumFC { get; set; }

  public int NumFR { get; set; }
}
