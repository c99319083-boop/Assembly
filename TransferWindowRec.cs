// Decompiled with JetBrains decompiler
// Type: TransferWindowRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class TransferWindowRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public int AssociationId { get; set; }

  public string Name { get; set; }

  public int StartDay { get; set; }

  public int StartMonth { get; set; }

  public int EndDay { get; set; }

  public int EndMonth { get; set; }

  public int IsPreSeason { get; set; }
}
