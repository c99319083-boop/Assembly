// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionScreenAutoSelectData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionScreenAutoSelectData
{
  private CountryAssociationID CountryAssociationID { get; } = CountryAssociationID.NoAssociation;

  private eLeagueDataId LeagueDataID { get; } = eLeagueDataId.NoLeague;

  private CompetitionID ContinentalCompetitionID { get; } = CompetitionID.None;

  private CompetitionID InternationalCompetitionID { get; } = CompetitionID.None;

  public int DomesticCupID { get; set; }

  public CompetitionScreenAutoSelectData(
    CountryAssociationID countryAssociationID,
    eLeagueDataId leagueDataId)
  {
    this.CountryAssociationID = countryAssociationID;
    this.LeagueDataID = leagueDataId;
  }

  public CompetitionScreenAutoSelectData(
    CountryAssociationID countryAssociationID,
    int domesticCupID)
  {
    this.CountryAssociationID = countryAssociationID;
    this.DomesticCupID = domesticCupID;
  }

  public CompetitionScreenAutoSelectData(
    CompetitionID competitionID,
    bool isInternationalCompetition)
  {
    if (isInternationalCompetition)
      this.InternationalCompetitionID = competitionID;
    else
      this.ContinentalCompetitionID = competitionID;
  }

  public int GetCountryIndex()
  {
    for (int index = 0; index < Game.instance.ChosenCountries.Count; ++index)
    {
      if (Game.instance.ChosenCountries[index] == this.CountryAssociationID)
        return index;
    }
    return 0;
  }

  public int GetLeagueIndex(List<ChosenLeague> loadedLeagues)
  {
    for (int index = 0; index < loadedLeagues.Count; ++index)
    {
      if (loadedLeagues[index].LeagueDataID == this.LeagueDataID)
        return index;
    }
    return 0;
  }

  public int GetDomesticCupIndex(List<Cup> cupsLoaded)
  {
    for (int index = 0; index < cupsLoaded.Count; ++index)
    {
      if (cupsLoaded[index].CupDataID == this.DomesticCupID)
        return index;
    }
    return 0;
  }

  public int GetCompetitionIndex(List<Competition> competitionsLoaded, bool isInternational)
  {
    CompetitionID competitionId = isInternational ? this.InternationalCompetitionID : this.ContinentalCompetitionID;
    for (int index = 0; index < competitionsLoaded.Count; ++index)
    {
      if (competitionsLoaded[index].ID == competitionId)
        return index;
    }
    return 0;
  }
}
