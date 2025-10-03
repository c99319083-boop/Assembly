// Decompiled with JetBrains decompiler
// Type: Continents
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class Continents
{
  public static readonly List<Continent> AllContinents = new List<Continent>()
  {
    Continent.Europe,
    Continent.SouthAmerica,
    Continent.NorthAmerica,
    Continent.Asia,
    Continent.Africa,
    Continent.Australia
  };

  public static List<short> UnplayableTopDivisionsClubList()
  {
    List<Continent> activeContinents = Continents.GetActiveContinents();
    List<short> shortList = new List<short>();
    foreach (LeagueData leagueData in Game.instance.g_LeagueData.Values)
    {
      if (activeContinents.Contains(leagueData.Country.ContinentId) && Game.instance.ChosenCountries.IndexOf(leagueData.AssociationID) == -1 && leagueData.Division == (byte) 1)
      {
        foreach (short clubId in leagueData.ClubIdList)
          shortList.Add(clubId);
      }
    }
    return shortList;
  }

  public static List<Continent> GetActiveContinents()
  {
    List<Continent> activeContinents = new List<Continent>();
    switch (Game.instance.SelectedContinent)
    {
      case Continent.SouthAmerica:
      case Continent.NorthAmerica:
        activeContinents.Add(Continent.NorthAmerica);
        activeContinents.Add(Continent.SouthAmerica);
        break;
      case Continent.Asia:
      case Continent.Australia:
        activeContinents.Add(Continent.Asia);
        activeContinents.Add(Continent.Australia);
        break;
      default:
        activeContinents.Add(Continent.Europe);
        break;
    }
    return activeContinents;
  }
}
