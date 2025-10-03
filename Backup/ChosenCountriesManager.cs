// Decompiled with JetBrains decompiler
// Type: ChosenCountriesManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class ChosenCountriesManager
{
  public static List<CountryAssociationID> eu_countries_only = new List<CountryAssociationID>()
  {
    CountryAssociationID.England,
    CountryAssociationID.Spain,
    CountryAssociationID.Italy,
    CountryAssociationID.Germany,
    CountryAssociationID.France,
    CountryAssociationID.Netherlands,
    CountryAssociationID.Portugal,
    CountryAssociationID.Russia,
    CountryAssociationID.Scotland,
    CountryAssociationID.Turkey,
    CountryAssociationID.Greece,
    CountryAssociationID.Belgium,
    CountryAssociationID.Switzerland,
    CountryAssociationID.Austria,
    CountryAssociationID.Ukraine,
    CountryAssociationID.Croatia,
    CountryAssociationID.Poland,
    CountryAssociationID.CzechRepublic,
    CountryAssociationID.Serbia,
    CountryAssociationID.Denmark,
    CountryAssociationID.Sweden,
    CountryAssociationID.Norway,
    CountryAssociationID.Ireland,
    CountryAssociationID.Romania
  };
  public static List<CountryAssociationID> american_countries_only = new List<CountryAssociationID>()
  {
    CountryAssociationID.USA,
    CountryAssociationID.Mexico,
    CountryAssociationID.Brazil,
    CountryAssociationID.Argentina,
    CountryAssociationID.Colombia,
    CountryAssociationID.Chile,
    CountryAssociationID.Uruguay
  };
  public static List<CountryAssociationID> asia_countries_only = new List<CountryAssociationID>()
  {
    CountryAssociationID.China,
    CountryAssociationID.Japan,
    CountryAssociationID.KoreaRepublic,
    CountryAssociationID.Australia,
    CountryAssociationID.SaudiArabia
  };

  internal static void CreateAssociations()
  {
    foreach (CountryAssociationID chosenCountry in Game.instance.ChosenCountries)
      Game.instance.g_association[chosenCountry].CreateFirstSeason(chosenCountry);
  }

  internal static void Populate(Continent continent)
  {
    List<CountryAssociationID> countryAssociationIdList1;
    switch (continent)
    {
      case Continent.Europe:
        countryAssociationIdList1 = ChosenCountriesManager.eu_countries_only;
        break;
      case Continent.SouthAmerica:
        countryAssociationIdList1 = ChosenCountriesManager.american_countries_only;
        break;
      case Continent.NorthAmerica:
        countryAssociationIdList1 = ChosenCountriesManager.american_countries_only;
        break;
      case Continent.Asia:
        countryAssociationIdList1 = ChosenCountriesManager.asia_countries_only;
        break;
      case Continent.Australia:
        countryAssociationIdList1 = ChosenCountriesManager.asia_countries_only;
        break;
      default:
        countryAssociationIdList1 = ChosenCountriesManager.eu_countries_only;
        break;
    }
    List<CountryAssociationID> countryAssociationIdList2 = countryAssociationIdList1;
    Game.instance.ChosenCountries.Clear();
    for (int index = 0; index < countryAssociationIdList2.Count; ++index)
      Game.instance.ChosenCountries.Add(countryAssociationIdList2[index]);
  }
}
