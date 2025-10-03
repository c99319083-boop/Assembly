// Decompiled with JetBrains decompiler
// Type: CountryData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class CountryData
{
  public static readonly List<CountryAssociationID> UkAndIreland = new List<CountryAssociationID>()
  {
    CountryAssociationID.England,
    CountryAssociationID.Ireland,
    CountryAssociationID.NorthernIreland,
    CountryAssociationID.Scotland,
    CountryAssociationID.Wales
  };
  public static readonly List<CountryAssociationID> TopEuropeanLeagueCountries = new List<CountryAssociationID>()
  {
    CountryAssociationID.England,
    CountryAssociationID.Spain,
    CountryAssociationID.Germany,
    CountryAssociationID.Italy,
    CountryAssociationID.France
  };
  public static readonly int[] MinimumPositionCounts = new int[4]
  {
    3,
    9,
    9,
    5
  };
  public int FlagID;

  public static List<CountryAssociationID> PlayableList { get; set; } = new List<CountryAssociationID>()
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
    CountryAssociationID.Romania,
    CountryAssociationID.Ukraine,
    CountryAssociationID.Croatia,
    CountryAssociationID.Poland,
    CountryAssociationID.CzechRepublic,
    CountryAssociationID.Serbia,
    CountryAssociationID.Denmark,
    CountryAssociationID.Sweden,
    CountryAssociationID.Norway,
    CountryAssociationID.Ireland,
    CountryAssociationID.USA,
    CountryAssociationID.Mexico,
    CountryAssociationID.Brazil,
    CountryAssociationID.Argentina,
    CountryAssociationID.Colombia,
    CountryAssociationID.Chile,
    CountryAssociationID.Uruguay,
    CountryAssociationID.China,
    CountryAssociationID.Japan,
    CountryAssociationID.KoreaRepublic,
    CountryAssociationID.Australia,
    CountryAssociationID.SaudiArabia
  };

  public CountryAssociationID ID { get; set; }

  public string Code { get; set; }

  public string Name { get; set; }

  public string Nationality { get; set; }

  public Continent ContinentId { get; set; }

  public int Economy { get; set; }

  public float Latitude { get; set; }

  public float Longitude { get; set; }

  public bool Popular { get; set; }

  public string HomeColour1 { get; set; }

  public List<CountryAssociationID> internationalTransferAssociationPartners { get; } = new List<CountryAssociationID>();

  public bool isTransferWindowOpen { get; set; }

  public int[] PositionCounts { get; } = new int[4];

  public void PlayerRetired(PlayerData playerData)
  {
    --this.PositionCounts[(int) playerData.PrimaryRole];
    if (!this.RequiresInternationalPlayer(playerData.PrimaryRole))
      return;
    TransfersController.instance.FreeAgentManager.Add(Game.playerData(PlayerRespawnController.RespawnPlayer(playerData.Id, 21, playerData.CountryDataId, RespawnReason.InternationalRetirement)));
  }

  public void PlayerRespawned(PlayerData playerData)
  {
    if (playerData.IsRetired)
      return;
    ++this.PositionCounts[(int) playerData.PrimaryRole];
  }

  public bool RequiresInternationalPlayer(ePlayerPosition role)
  {
    return this.IsInternational && (this.PositionCounts[(int) role] < CountryData.MinimumPositionCounts[(int) role] || this.TotalPlayerCount < 25 || this.OutfieldPlayerCount < 22);
  }

  public int TotalPlayerCount
  {
    get
    {
      return this.PositionCounts[0] + this.PositionCounts[1] + this.PositionCounts[2] + this.PositionCounts[3];
    }
  }

  public int OutfieldPlayerCount
  {
    get => this.PositionCounts[1] + this.PositionCounts[2] + this.PositionCounts[3];
  }

  public bool IsSquadAdequate
  {
    get => !this.IsInternational || this.PositionCounts[0] >= 3 && this.OutfieldPlayerCount >= 22;
  }

  public CountryData()
  {
    this.ID = CountryAssociationID.NoAssociation;
    this.Code = "";
    this.Name = "";
    this.Nationality = "";
    this.ContinentId = Continent.NoContinent;
    this.Economy = 0;
    this.Latitude = 0.0f;
    this.Longitude = 0.0f;
    this.HomeColour1 = "";
    this.Popular = false;
    this.FlagID = 0;
  }

  public bool IsInternational => Game.instance.g_InternationalTeam.ContainsKey(this.ID);

  internal bool WillBuyFromAssociation(CountryAssociationID partnerAssocId)
  {
    return this.internationalTransferAssociationPartners.Contains(partnerAssocId);
  }

  public string GetNationality()
  {
    switch (this.Nationality)
    {
      case "Afghanistan":
        return Translation.GetText("nat-Afghanistan");
      case "Albanian":
        return Translation.GetText("nat-Albanian");
      case "Algerian":
        return Translation.GetText("nat-Algerian");
      case "American":
        return Translation.GetText("nat-United-States");
      case "Angolan":
        return Translation.GetText("nat-Angolan");
      case "Antiguan":
        return Translation.GetText("nat-Antiguan");
      case "Argentinian":
        return Translation.GetText("nat-Argentina");
      case "Armenian":
        return Translation.GetText("nat-Armenian");
      case "Aruba":
        return Translation.GetText("nat-Aruba");
      case "Australian":
        return Translation.GetText("nat-Australia");
      case "Austrian":
        return Translation.GetText("nat-Austria");
      case "Azerbaijani":
        return Translation.GetText("nat-Azerbaijani");
      case "Bahraini":
        return Translation.GetText("nat-Bahraini");
      case "Barbadians":
        return Translation.GetText("nat-Barbadians");
      case "Belarusian":
        return Translation.GetText("nat-Belarusian");
      case "Belgian":
        return Translation.GetText("nat-Belgium");
      case "Belize":
        return Translation.GetText("nat-Belize");
      case "Beninese":
        return Translation.GetText("nat-Beninese");
      case "Bermudan":
        return Translation.GetText("nat-Bermudan");
      case "Bolivian":
        return Translation.GetText("nat-Bolivian");
      case "Bosnian":
        return Translation.GetText("nat-Bosnian");
      case "Brazilian":
        return Translation.GetText("nat-Brazil");
      case "British Virgin Islands":
        return Translation.GetText("cn-British-Virgin-Islands");
      case "Brunei Darussalam":
        return Translation.GetText("cn-Brunei-Darussalam");
      case "Bulgarian":
        return Translation.GetText("nat-Bulgarian");
      case "Burkinabe":
        return Translation.GetText("nat-Burkinabe");
      case "Burundian":
        return Translation.GetText("nat-Burundian");
      case "Cameroonian":
        return Translation.GetText("nat-Cameroonian");
      case "Canadian":
        return Translation.GetText("nat-Canadian");
      case "Cape Verdean":
        return Translation.GetText("nat-Cape Verdean");
      case "Central African":
        return Translation.GetText("nat-Central African");
      case "Chadian":
        return Translation.GetText("nat-Chadian");
      case "Chilean":
        return Translation.GetText("nat-Chile");
      case "Chinese":
        return Translation.GetText("nat-China");
      case "Colombian":
        return Translation.GetText("nat-Colombia");
      case "Comoros":
        return Translation.GetText("nat-Comoros");
      case "Congolese":
        return Translation.GetText("nat-Congolese");
      case "Costa Rican":
        return Translation.GetText("nat-Costa Rican");
      case "Croatian":
        return Translation.GetText("nat-Croatia");
      case "Cuban":
        return Translation.GetText("nat-Cuban");
      case "Curaçaoan":
        return Translation.GetText("nat-Curaçaoan");
      case "Cypriot":
        return Translation.GetText("nat-Cypriot");
      case "Czech":
        return Translation.GetText("nat-Czech-Republic");
      case "Danish":
        return Translation.GetText("nat-Denmark");
      case "Dominican":
        return Translation.GetText("nat-Dominican");
      case "Dutch":
        return Translation.GetText("nat-Netherlands");
      case "Ecuadorian":
        return Translation.GetText("nat-Ecuadorian");
      case "Egyptian":
        return Translation.GetText("nat-Egypt");
      case "Emirati":
        return Translation.GetText("nat-uae");
      case "English":
        return Translation.GetText("nat-England");
      case "Equatorial Guinean":
        return Translation.GetText("nat-Equatorial Guinean");
      case "Eritrea":
        return Translation.GetText("nat-Eritrea");
      case "Estonian":
        return Translation.GetText("nat-Estonian");
      case "Ethiopean":
        return Translation.GetText("nat-Ethiopean");
      case "Faroese":
        return Translation.GetText("nat-Faroese");
      case "Fiji":
        return Translation.GetText("nat-Fiji");
      case "Finnish":
        return Translation.GetText("nat-Finland");
      case "French":
        return Translation.GetText("nat-France");
      case "French Guiana":
        return Translation.GetText("nat-French Guiana");
      case "Gabonese":
        return Translation.GetText("nat-Gabonese");
      case "Gambian":
        return Translation.GetText("nat-Gambian");
      case "Georgian":
        return Translation.GetText("nat-Georgian");
      case "German":
        return Translation.GetText("nat-Germany");
      case "Ghanaian":
        return Translation.GetText("nat-Ghanaian");
      case "Gibraltar":
        return Translation.GetText("nat-Gibraltar");
      case "Greek":
        return Translation.GetText("nat-Greece");
      case "Grenadian":
        return Translation.GetText("nat-Grenadian");
      case "Guadeloupe":
        return Translation.GetText("nat-Guadeloupe");
      case "Guam":
        return Translation.GetText("cn-Guam");
      case "Guatemalan":
        return Translation.GetText("nat-Guatemalan");
      case "Guinea-Bissau":
        return Translation.GetText("nat-Guinea-Bissau");
      case "Guinean":
        return Translation.GetText("nat-Guinean");
      case "Guyanese":
        return Translation.GetText("nat-Guyanese");
      case "Haitian":
        return Translation.GetText("nat-Haitian");
      case "Honduran":
        return Translation.GetText("nat-Honduran");
      case "Hong Konger":
        return Translation.GetText("nat-Hong Konger");
      case "Hungarian":
        return Translation.GetText("nat-Hungarian");
      case "Icelandic":
        return Translation.GetText("nat-Icelandic");
      case "Indian":
        return Translation.GetText("nat-Indian");
      case "Indonesian":
        return Translation.GetText("nat-Indonesian");
      case "Iranian":
        return Translation.GetText("nat-Iranian");
      case "Iraqi":
        return Translation.GetText("nat-Iraqi");
      case "Irish":
        return Translation.GetText("nat-Ireland");
      case "Isle of Man":
        return Translation.GetText("cn-Isle-of-Man");
      case "Israeli":
        return Translation.GetText("nat-Israeli");
      case "Italian":
        return Translation.GetText("nat-Italy");
      case "Ivorian":
        return Translation.GetText("nat-Ivorian");
      case "Jamaican":
        return Translation.GetText("nat-Jamaican");
      case "Japanese":
        return Translation.GetText("nat-Japan");
      case "Jersey":
        return Translation.GetText("nat-Jersey");
      case "Jordanian ":
        return Translation.GetText("nat-Jordanian");
      case "Kazakhstani":
        return Translation.GetText("nat-Kazakhstani");
      case "Kenyan":
        return Translation.GetText("nat-Kenyan");
      case "Kittian":
        return Translation.GetText("nat-Kittian");
      case "Korean":
        return Translation.GetText("nat-Korea-Republic");
      case "Kosovan":
        return Translation.GetText("nat-Kosovan");
      case "Kyrgyzstan":
        return Translation.GetText("nat-Kyrgyzstan");
      case "Lao":
        return Translation.GetText("nat-Lao");
      case "Latvian":
        return Translation.GetText("nat-Latvian");
      case "Lebanese":
        return Translation.GetText("nat-Lebanese");
      case "Liberian":
        return Translation.GetText("nat-Liberian");
      case "Libyan":
        return Translation.GetText("nat-Libyan");
      case "Liechtensteiner":
        return Translation.GetText("nat-Liechtensteiner");
      case "Lithuanian":
        return Translation.GetText("nat-Lithuanian");
      case "Luxembourger":
        return Translation.GetText("nat-Luxembourger");
      case "Macao":
        return Translation.GetText("cn-Macao");
      case "Macedonian":
        return Translation.GetText("nat-Macedonian");
      case "Madagascan":
        return Translation.GetText("nat-Madagascan");
      case "Malaysian":
        return Translation.GetText("nat-Malaysia");
      case "Maldives":
        return Translation.GetText("nat-Maldives");
      case "Malian":
        return Translation.GetText("nat-Malian");
      case "Maltese":
        return Translation.GetText("nat-Maltese");
      case "Martinique":
        return Translation.GetText("nat-Martinique");
      case "Mauritania":
        return Translation.GetText("nat-Mauritania");
      case "Mauritian ":
        return Translation.GetText("nat-Mauritian");
      case "Mayotte":
        return Translation.GetText("nat-Mayotte");
      case "Mexican":
        return Translation.GetText("nat-Mexico");
      case "Moldovian":
        return Translation.GetText("nat-Moldovian");
      case "Montenegran":
        return Translation.GetText("nat-Montenegran");
      case "Montserratian":
        return Translation.GetText("nat-Montserratian");
      case "Moroccan":
        return Translation.GetText("nat-Moroccan");
      case "Mozambican":
        return Translation.GetText("nat-Mozambican");
      case "Namibian":
        return Translation.GetText("nat-Namibian");
      case "New Caledonia":
        return Translation.GetText("nat-New Caledonia");
      case "New Zealander":
        return Translation.GetText("nat-New Zealander");
      case "Nicaraguan":
        return Translation.GetText("nat-Nicaraguan");
      case "Nigerian":
        return Translation.GetText("nat-Nigerian");
      case "Nigerien":
        return Translation.GetText("nat-Nigerien");
      case "North Korean":
        return Translation.GetText("nat-North Korean");
      case "Northern Irish":
        return Translation.GetText("nat-Northern Irish");
      case "Norwegian":
        return Translation.GetText("nat-Norway");
      case "Omanian":
        return Translation.GetText("nat-oman");
      case "Palestinian Territory":
        return Translation.GetText("nat-Palestinian Territory");
      case "Panamanian":
        return Translation.GetText("nat-Panamanian");
      case "Papua New Guinea":
        return Translation.GetText("nat-Papua New Guinea");
      case "Paraguayan":
        return Translation.GetText("nat-Paraguayan");
      case "Peruvian":
        return Translation.GetText("nat-Peruvian");
      case "Philippines":
        return Translation.GetText("nat-Philippines");
      case "Polish":
        return Translation.GetText("nat-Poland");
      case "Portuguese":
        return Translation.GetText("nat-Portugal");
      case "Puerto Rican":
        return Translation.GetText("nat-Puerto Rican");
      case "Qatari":
        return Translation.GetText("nat-Qatar");
      case "Romanian":
        return Translation.GetText("nat-Romania");
      case "Russian":
        return Translation.GetText("nat-Russia");
      case "Rwandan":
        return Translation.GetText("nat-Rwandan");
      case "Réunion":
        return Translation.GetText("nat-Réunion");
      case "Saint Lucia":
        return Translation.GetText("nat-Saint Lucia");
      case "Saint Vincent and the Grenadines":
        return Translation.GetText("nat-Saint Vincent and the Grenadines");
      case "Salvadoran":
        return Translation.GetText("nat-Salvadoran");
      case "Sammarinese":
        return Translation.GetText("nat-Sammarinese");
      case "Samoa":
        return Translation.GetText("nat-Samoa");
      case "Sao Tome and Principe":
        return Translation.GetText("nat-Sao Tome and Principe");
      case "Saudi Arabian":
        return Translation.GetText("nat-Saudi Arabian");
      case "Scottish":
        return Translation.GetText("nat-Scotland");
      case "Senegal":
        return Translation.GetText("nat-Senegal");
      case "Senegalese":
        return Translation.GetText("nat-Senegalese");
      case "Serbian":
        return Translation.GetText("nat-Serbia");
      case "Sierra Leonean":
        return Translation.GetText("nat-Sierra Leonean");
      case "Slovak":
        return Translation.GetText("nat-Slovak");
      case "Slovenian":
        return Translation.GetText("nat-Slovenian");
      case "Solomon Islands":
        return Translation.GetText("cn-Solomon-Islands");
      case "South African":
        return Translation.GetText("nat-South African");
      case "Spanish":
        return Translation.GetText("nat-Spain");
      case "Surinamese":
        return Translation.GetText("nat-Surinamese");
      case "Swedish":
        return Translation.GetText("nat-Sweden");
      case "Swiss":
        return Translation.GetText("nat-Switzerland");
      case "Syrian":
        return Translation.GetText("nat-Syrian");
      case "Tajikistani":
        return Translation.GetText("nat-Tajikistan");
      case "Tanzania":
        return Translation.GetText("nat-Tanzania");
      case "Thai":
        return Translation.GetText("nat-Thai");
      case "Timor-Leste":
        return Translation.GetText("nat-Timor-Leste");
      case "Togolese":
        return Translation.GetText("nat-Togolese");
      case "Trinidadian":
        return Translation.GetText("nat-Trinidadian");
      case "Tunisian":
        return Translation.GetText("nat-Tunisian");
      case "Turkish":
        return Translation.GetText("nat-Turkey");
      case "Turkmen":
        return Translation.GetText("nat-Turkmen");
      case "Ugandan":
        return Translation.GetText("nat-Ugandan");
      case "Ukrainian":
        return Translation.GetText("nat-Ukraine");
      case "Uruguayan":
        return Translation.GetText("nat-Uruguay");
      case "Uzbekistani":
        return Translation.GetText("nat-Uzbekistani");
      case "Venezuelan":
        return Translation.GetText("nat-Venezuelan");
      case "Vietnam":
        return Translation.GetText("nat-Vietnam");
      case "Welsh":
        return Translation.GetText("nat-Welsh");
      case "Zambian":
        return Translation.GetText("nat-Zambian");
      case "Zimbabwean":
        return Translation.GetText("nat-Zimbabwean");
      default:
        return "UNKNOWN " + ((int) this.ID).ToString();
    }
  }

  public static string GetCupName(int id, string nationality)
  {
    string cupName;
    switch (id)
    {
      case 1:
        cupName = Translation.TemplateReplace(Translation.GetText("comp-leaguecup-name"), new Dictionary<string, string>()
        {
          {
            "Country Nationality",
            nationality
          }
        });
        break;
      case 2:
        cupName = $"{nationality} {Translation.GetText("shield")}";
        break;
      case 3:
        cupName = "Super Cup";
        break;
      default:
        cupName = Translation.TemplateReplace(Translation.GetText("comp-cup-name"), new Dictionary<string, string>()
        {
          {
            "Country Nationality",
            nationality
          }
        });
        break;
    }
    return cupName;
  }

  public static CountryAssociationID GetCountryIDFromCode(string country)
  {
    return CountryData.GetCountryDataFromCode(country).ID;
  }

  public static CountryData GetCountryDataFromCode(string code)
  {
    foreach (CountryData countryDataFromCode in Game.instance.g_CountryData.Values)
    {
      if (countryDataFromCode?.Code == code)
        return countryDataFromCode;
    }
    return (CountryData) null;
  }

  public static Continent GetContinent(CountryAssociationID ID)
  {
    return Game.instance.g_CountryData[(int) ID].ContinentId;
  }

  public static string GetName(CountryAssociationID ID)
  {
    string name = Game.instance.g_CountryData[(int) ID].Name;
    if (name != null)
    {
      name = name.Replace("&", "and").Replace("'", "").Replace("(", "[").Replace(")", "]").Replace(" ", "-");
      if (Translation.translationDictionary.ContainsKey("cn-" + name))
        name = Translation.GetText("cn-" + name);
    }
    return name;
  }

  public static string GetCode(CountryAssociationID ID)
  {
    return Game.instance.g_CountryData[(int) ID].Code;
  }

  internal string ContinentName
  {
    get
    {
      Continent continentId = this.ContinentId;
      string continentName;
      switch (continentId)
      {
        case Continent.Europe:
          continentName = "Europe";
          break;
        case Continent.SouthAmerica:
          continentName = "South America";
          break;
        case Continent.NorthAmerica:
          continentName = "North America";
          break;
        case Continent.Asia:
          continentName = "Asia";
          break;
        case Continent.Africa:
          continentName = "Africa";
          break;
        case Continent.Australia:
          continentName = "Australia";
          break;
        default:
          \u003CPrivateImplementationDetails\u003E.ThrowSwitchExpressionException((object) continentId);
          break;
      }
      return continentName;
    }
  }
}
