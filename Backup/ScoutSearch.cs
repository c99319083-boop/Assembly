// Decompiled with JetBrains decompiler
// Type: ScoutSearch
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ScoutSearch
{
  public string searchid;
  public int staffid;
  public DateTime datestart = DateTime.MinValue;
  public DateTime dateend = DateTime.MaxValue;
  public int type;
  public int[] id;
  public int positions;
  public int roleID;
  public bool[] scoutfor;
  public List<AttributeSearch> attributes;
  public int minAge;
  public int maxAge;
  public int maxValue;
  public int minValue;
  public int contractLength;
  public int transferStatus;
  public ChemistrySearchStatus chemistryStatus;
  public eLeagueDataId league;
  public CountryAssociationID country;
  public int club;
  public CountryAssociationID nationality;
  public List<CountryAssociationID> countries = new List<CountryAssociationID>();
  public List<ScoutSearchPlayer> results = new List<ScoutSearchPlayer>();
  public bool viewed;
  public bool deleted;

  public ScoutSearch()
  {
    this.searchid = "";
    this.staffid = 0;
    this.datestart = DateTime.MinValue;
    this.dateend = DateTime.MaxValue;
    this.type = 0;
    this.id = new int[3];
    this.positions = 0;
    this.roleID = 0;
    this.scoutfor = new bool[3];
    this.attributes = new List<AttributeSearch>();
    this.minAge = 0;
    this.maxAge = 0;
    this.minValue = 0;
    this.maxValue = 0;
    this.contractLength = 0;
    this.transferStatus = -1;
    this.league = ~eLeagueDataId.NoLeague;
    this.country = ~CountryAssociationID.Undefined;
    this.club = 0;
    this.nationality = ~CountryAssociationID.Undefined;
    this.countries = new List<CountryAssociationID>();
    this.results = new List<ScoutSearchPlayer>();
    this.viewed = false;
  }

  public void FillNewScoutSearch(string searchid, int staffid, int type, int[] id)
  {
    this.searchid = searchid;
    this.staffid = staffid;
    this.type = type;
    this.id = id;
    this.positions = 0;
    this.scoutfor = new bool[0];
    this.datestart = Game.instance.CurrentDate;
  }

  public void FillNewCountryScoutSearch(
    string searchid,
    int staffid,
    int type,
    ScoutingOptions options)
  {
    int num = 0;
    if (options.positions != null)
    {
      foreach (int position in options.positions)
        num |= position;
    }
    this.searchid = searchid;
    this.staffid = staffid;
    this.type = type;
    this.positions = num;
    this.roleID = options.roleID;
    this.minAge = options.MinAge;
    this.maxAge = options.MaxAge;
    this.club = options.club;
    this.contractLength = options.contractLength;
    this.league = options.league;
    if (options.country.Count >= 0)
      this.countries = options.country;
    this.nationality = options.nationality;
    this.transferStatus = options.transferStatus;
    this.chemistryStatus = options.chemistryStatus;
    this.minValue = options.MinValue;
    this.maxValue = options.MaxValue;
    this.datestart = Game.instance.CurrentDate;
    this.attributes = options.attributes;
  }

  public void SetComplete(List<ScoutSearchPlayer> FinalPlayers)
  {
    this.dateend = Game.instance.CurrentDate;
    this.results = FinalPlayers;
  }
}
