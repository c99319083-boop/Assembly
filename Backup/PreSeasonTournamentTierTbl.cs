// Decompiled with JetBrains decompiler
// Type: PreSeasonTournamentTierTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

#nullable disable
public class PreSeasonTournamentTierTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public IEnumerable<PreSeasonTournamentTierRec> ReadForCountriesInContinent(Continent continentID)
  {
    IEnumerable<PreSeasonTournamentTierRec> tournamentTierRecs1 = (IEnumerable<PreSeasonTournamentTierRec>) new List<PreSeasonTournamentTierRec>();
    IEnumerable<PreSeasonTournamentTierRec> tournamentTierRecs2;
    if (continentID == Continent.NorthAmerica || continentID == Continent.SouthAmerica)
      tournamentTierRecs2 = this.ReadAmericasContinentCountries();
    else if (continentID == Continent.Asia || continentID == Continent.Australia)
      tournamentTierRecs2 = this.ReadAustraliaAsiaContinentCountries();
    else
      tournamentTierRecs2 = (IEnumerable<PreSeasonTournamentTierRec>) this.dbConnection.Table<PreSeasonTournamentTierRec>().Where((Expression<Func<PreSeasonTournamentTierRec, bool>>) (x => (int) x.ContinentID == (int) continentID)).ToList<PreSeasonTournamentTierRec>();
    return tournamentTierRecs2;
  }

  private IEnumerable<PreSeasonTournamentTierRec> ReadAustraliaAsiaContinentCountries()
  {
    return (IEnumerable<PreSeasonTournamentTierRec>) this.dbConnection.Table<PreSeasonTournamentTierRec>().Where((Expression<Func<PreSeasonTournamentTierRec, bool>>) (x => (int) x.ContinentID == 4 || (int) x.ContinentID == 6)).ToList<PreSeasonTournamentTierRec>();
  }

  private IEnumerable<PreSeasonTournamentTierRec> ReadAmericasContinentCountries()
  {
    return (IEnumerable<PreSeasonTournamentTierRec>) this.dbConnection.Table<PreSeasonTournamentTierRec>().Where((Expression<Func<PreSeasonTournamentTierRec, bool>>) (x => (int) x.ContinentID == 3 || (int) x.ContinentID == 2)).ToList<PreSeasonTournamentTierRec>();
  }

  public IEnumerable<PreSeasonTournamentTierRec> ReadForCountriesInTier(int tierNumber)
  {
    return (IEnumerable<PreSeasonTournamentTierRec>) this.dbConnection.Table<PreSeasonTournamentTierRec>().Where((Expression<Func<PreSeasonTournamentTierRec, bool>>) (x => x.IsAlsoTierOne == tierNumber)).ToList<PreSeasonTournamentTierRec>();
  }

  public List<int> GetListOfAllAvailableStadiumsInCountry(CountryAssociationID countryID)
  {
    return this.CleanListFromNullEntries(this.AddAllStadiumFieldsToList((IEnumerable<PreSeasonTournamentTierRec>) this.dbConnection.Table<PreSeasonTournamentTierRec>().Where((Expression<Func<PreSeasonTournamentTierRec, bool>>) (x => x.CountryID == (int) countryID)).ToList<PreSeasonTournamentTierRec>()));
  }

  private List<int> AddAllStadiumFieldsToList(IEnumerable<PreSeasonTournamentTierRec> list)
  {
    PreSeasonTournamentTierRec tournamentTierRec = list.ElementAt<PreSeasonTournamentTierRec>(0);
    return new List<int>()
    {
      tournamentTierRec.StadiumID1,
      tournamentTierRec.StadiumID2,
      tournamentTierRec.StadiumID3,
      tournamentTierRec.StadiumID4,
      tournamentTierRec.StadiumID5
    };
  }

  private List<int> CleanListFromNullEntries(List<int> stadiumListIDs)
  {
    List<int> intList = new List<int>();
    foreach (int stadiumListId in stadiumListIDs)
    {
      if (stadiumListId != 0)
        intList.Add(stadiumListId);
    }
    return intList;
  }
}
