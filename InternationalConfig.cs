// Decompiled with JetBrains decompiler
// Type: InternationalConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class InternationalConfig
{
  public const int NumDaysBeforeMatchSquadLock = 7;
  public const int NumDaysBeforeOnInternationalDuty = 1;
  public const int SuspensionMatches = 1;
  public const int NumYellowCardsForSuspension = 2;
  public const int SquadSelectionDeadlineHour = 9;
  public InternationalConfig.Root Data;

  public InternationalConfig(string source)
  {
    TextAsset textAsset = Resources.Load<TextAsset>("FixtureTemplates/International/" + source);
    if (!((Object) textAsset != (Object) null))
      return;
    this.Data = JsonConvert.DeserializeObject<InternationalConfig.Root>(textAsset.ToString());
  }

  public class Config
  {
    public int StartMonth { get; set; }

    public int TargetStartDay { get; set; }

    public string TargetStartDayOfWeek { get; set; }

    public List<int> ValidYears { get; set; }

    public List<CountryAssociationID> PossibleHostAssociations { get; set; }
  }

  public class GroupFixture
  {
    public int TeamOneOrdinal { get; set; }

    public int TeamTwoOrdinal { get; set; }

    public int Group { get; set; }
  }

  public class Host
  {
    public int Year { get; set; }

    public CountryAssociationID AssociationID { get; set; }
  }

  public class Root
  {
    public List<InternationalConfig.Host> Hosts { get; set; }

    public List<InternationalConfig.Turn> Turns { get; set; }

    public InternationalConfig.Config Config { get; set; }
  }

  public class Turn
  {
    public int TurnID { get; set; }

    public int DayOfTournament { get; set; }

    public string Stage { get; set; }

    public List<InternationalConfig.GroupFixture> GroupFixtures { get; set; }

    public int? Fixtures { get; set; }
  }
}
