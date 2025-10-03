// Decompiled with JetBrains decompiler
// Type: ScoutingOptions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ScoutingOptions
{
  public List<int> positions { get; set; }

  public List<AttributeSearch> attributes { get; set; }

  public int roleID { get; set; }

  public bool[] scoutfor { get; set; }

  public int MinAge { get; set; }

  public int MaxAge { get; set; }

  public int MinValue { get; set; }

  public int MaxValue { get; set; }

  public int contractLength { get; set; }

  public int transferStatus { get; set; }

  public ChemistrySearchStatus chemistryStatus { get; set; }

  public eLeagueDataId league { get; set; }

  public List<CountryAssociationID> country { get; set; }

  public int club { get; set; }

  public CountryAssociationID nationality { get; set; }
}
