// Decompiled with JetBrains decompiler
// Type: LeagueScheduleTools.GenericFixtureTemplate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace LeagueScheduleTools;

public class GenericFixtureTemplate
{
  public CountryAssociationID AssociationID { get; set; }

  public eLeagueDataId LeagueID { get; set; }

  public string OriginalStartFixtureDate { get; set; }

  public List<GenericFixture> Fixtures { get; set; }
}
