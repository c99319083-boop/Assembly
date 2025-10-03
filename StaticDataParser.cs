// Decompiled with JetBrains decompiler
// Type: StaticDataParser
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

#nullable disable
public class StaticDataParser
{
  private const string StaticDataBytesFile = "StaticData";
  private static BinaryReader reader;

  public static short MaxStaticDataClubWikiId { get; private set; }

  public static int MaxStaticDataPlayerWikiId { get; private set; }

  public static void PopulateStaticData()
  {
    using (StaticDataParser.reader = new BinaryReader((Stream) new MemoryStream((Resources.Load("StaticData") as TextAsset).bytes)))
    {
      StaticDataParser.PopulateCountryData();
      StaticDataParser.PopulateContinentalCompetitions();
      StaticDataParser.PopulateScottishLeagueCup();
      StaticDataParser.PopulateContinentalEntrants();
      StaticDataParser.PopulateContinentalCupStadiums();
      StaticDataParser.PopulateCupData();
      StaticDataParser.PopulateSuperCupEntrants();
      StaticDataParser.PopulateLeagueData();
      StaticDataParser.PopulateUnplayableLeagueData();
      StaticDataParser.PopulateClubData();
      StaticDataParser.PopulateStadiumData();
      StaticDataParser.PopulateManagerData();
      StaticDataParser.PopulatePlayerData();
      StaticDataParser.PopulatePlayerAttributesRank();
      StaticDataParser.PopulateClubRivals();
      StaticDataParser.PopulatePlayerClubData();
      StaticDataParser.PopulateInternationalTeamData();
      StaticDataParser.PopulateInternationalPlayersData();
      StaticDataParser.PopulateInternationalRetireesData();
      StaticDataParser.PopulateInternationalCupsData();
      StaticDataParser.PopulateInternationalCupHonours();
      StaticDataParser.PopulateInternationalCompetitions();
    }
    App.instance.HasParsedStaticData = true;
    App.instance.LoadedDataPackId = -1;
  }

  private static void PopulateCountryData()
  {
    int count = StaticDataParser.reader.ReadInt32();
    Game.instance.g_CountryData.SetSize(count);
    for (int index = 0; index < count; ++index)
    {
      CountryAssociationID key = (CountryAssociationID) StaticDataParser.reader.ReadInt32();
      CountryData countryData = new CountryData()
      {
        ID = key,
        Name = StaticDataParser.reader.ReadString(),
        FlagID = StaticDataParser.reader.ReadInt32(),
        Nationality = StaticDataParser.reader.ReadString(),
        ContinentId = (Continent) StaticDataParser.reader.ReadInt32(),
        Economy = StaticDataParser.reader.ReadInt32(),
        Latitude = StaticDataParser.reader.ReadSingle(),
        Longitude = StaticDataParser.reader.ReadSingle(),
        HomeColour1 = StaticDataParser.reader.ReadString(),
        Code = StaticDataParser.reader.ReadString(),
        Popular = CountryData.PlayableList.IndexOf(key) != -1
      };
      Game.instance.g_CountryData.Add(countryData);
      Game.instance.g_association[key] = new Association()
      {
        ID = key
      };
    }
  }

  private static void PopulateContinentalCompetitions()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index1 = 0; index1 < num1; ++index1)
    {
      CompetitionID key = (CompetitionID) StaticDataParser.reader.ReadInt32();
      Game.instance.g_competitions.Add(key, new Competition()
      {
        ID = key,
        Name = StaticDataParser.reader.ReadString(),
        NumClubs = StaticDataParser.reader.ReadInt32(),
        NumGroups = StaticDataParser.reader.ReadInt32(),
        LogoFilename = StaticDataParser.reader.ReadString()
      });
      switch (key)
      {
        case CompetitionID.UefaChampionsLeague:
        case CompetitionID.UefaEuropaLeague:
        case CompetitionID.UefaConferenceLeague:
          Game.instance.g_competitions[key].Continents.Add(Continent.Europe);
          break;
        case CompetitionID.CopaLibertadores:
          Game.instance.g_competitions[key].Continents.Add(Continent.SouthAmerica);
          Game.instance.g_competitions[key].Continents.Add(Continent.NorthAmerica);
          Game.instance.g_competitions[key].StartMonth = 2;
          break;
        case CompetitionID.AfcChampionsLeague:
          Game.instance.g_competitions[key].Continents.Add(Continent.Asia);
          Game.instance.g_competitions[key].Continents.Add(Continent.Australia);
          Game.instance.g_competitions[key].StartMonth = 4;
          break;
        case CompetitionID.CopaSudamerica:
          Game.instance.g_competitions[key].Continents.Add(Continent.SouthAmerica);
          Game.instance.g_competitions[key].Continents.Add(Continent.NorthAmerica);
          Game.instance.g_competitions[key].StartMonth = 6;
          break;
        case CompetitionID.UefaSuperCup:
          Game.instance.g_competitions[key].Continents.Add(Continent.Europe);
          break;
        case CompetitionID.NorthCentralAmerican:
          Game.instance.g_competitions[key].Continents.Add(Continent.SouthAmerica);
          Game.instance.g_competitions[key].Continents.Add(Continent.NorthAmerica);
          Game.instance.g_competitions[key].StartMonth = 2;
          break;
      }
      int num2 = StaticDataParser.reader.ReadInt32();
      for (int index2 = 0; index2 < num2; ++index2)
      {
        CountryAssociationID countryAssociationId = (CountryAssociationID) StaticDataParser.reader.ReadInt32();
        int num3 = StaticDataParser.reader.ReadInt32();
        ContinentalCompAssocInfo continentalCompAssocInfo = new ContinentalCompAssocInfo()
        {
          associd = countryAssociationId
        };
        continentalCompAssocInfo.minteams = key != CompetitionID.UefaEuropaLeague ? num3 : Math.Max(num3 - 1, 0);
        Game.instance.g_competitions[key].Associations.Add(continentalCompAssocInfo);
      }
      int num4 = StaticDataParser.reader.ReadInt32();
      List<short> honours = new List<short>();
      for (int index3 = 0; index3 < num4; ++index3)
        honours.Add((short) StaticDataParser.reader.ReadInt32());
      Game.instance.g_competitions[key].LoadCupHonors(honours);
      Game.instance.g_continental_seasonlog.Add(new ContinentalSeasonLogDictionary());
    }
  }

  private static void PopulateScottishLeagueCup()
  {
    ContinentalCompAssocInfo continentalCompAssocInfo = new ContinentalCompAssocInfo()
    {
      associd = CountryAssociationID.Scotland
    };
    Game.instance.AddToCompetitionsList(CompetitionID.ScottishLeagueCup);
    Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].ID = CompetitionID.ScottishLeagueCup;
    Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].NumClubs = 42;
    Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].NumGroups = 8;
    Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].Continents.Add(Continent.Europe);
    Game.instance.g_competitions[CompetitionID.ScottishLeagueCup].Associations.Add(continentalCompAssocInfo);
    Game.instance.g_continental_seasonlog.Add(new ContinentalSeasonLogDictionary());
  }

  private static void PopulateContinentalEntrants()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
    {
      CompetitionID key = (CompetitionID) StaticDataParser.reader.ReadInt32();
      short num2 = (short) StaticDataParser.reader.ReadInt32();
      switch (StaticDataParser.reader.ReadInt32())
      {
        case 0:
          Game.instance.g_competitions[key].Qualifiers.InCup.Add(num2);
          break;
        case 1:
          Game.instance.g_competitions[key].PlayoffAutoQualifyClubIDs.Add(num2);
          break;
        case 2:
        case 5:
          Game.instance.g_competitions[key].ClubIDs.Add(num2);
          break;
      }
    }
  }

  private static void PopulateContinentalCupStadiums()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
    {
      CompetitionID key = (CompetitionID) StaticDataParser.reader.ReadInt32();
      int num2 = StaticDataParser.reader.ReadInt32();
      Game.instance.g_competitions[key].StadiumIDs.Add(num2);
    }
  }

  private static void PopulateCupData()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index1 = 0; index1 < num1; ++index1)
    {
      string country = StaticDataParser.reader.ReadString();
      string str1 = StaticDataParser.reader.ReadString();
      string str2 = StaticDataParser.reader.ReadString();
      short key = StaticDataParser.reader.ReadInt16();
      int num2 = StaticDataParser.reader.ReadInt32();
      int num3 = StaticDataParser.reader.ReadInt32();
      if (!Game.instance.g_CupData.ContainsKey((int) key))
      {
        if (country == "URU")
        {
          key = (short) 0;
          Game.instance.g_CupData.Add((int) key, new CupData()
          {
            Name = $"{Game.instance.g_CountryData[232].Nationality} {Translation.GetText("cup")}",
            LogoFilename = "",
            SubType = CupTypeID.DomesticCup
          });
        }
        else
          Game.instance.g_CupData.Add((int) key, new CupData()
          {
            Name = str1,
            LogoFilename = str2,
            SubType = (CupTypeID) num2
          });
        Game.instance.g_CupData[(int) key].CupDataID = key;
        Game.instance.g_CupData[(int) key].stadiumID = new List<int>();
        Game.instance.g_CupData[(int) key].CountryID = CountryData.GetCountryIDFromCode(country);
        Game.instance.g_CupData[(int) key].CupOrderIndex = num3;
      }
      int num4 = StaticDataParser.reader.ReadInt32();
      List<short> honours = new List<short>();
      for (int index2 = 0; index2 < num4; ++index2)
      {
        short num5 = StaticDataParser.reader.ReadInt16();
        honours.Add(num5);
      }
      Game.instance.g_CupData[(int) key].LoadCupHonors(honours);
    }
  }

  private static void PopulateSuperCupEntrants()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
    {
      int key = StaticDataParser.reader.ReadInt32();
      short num2 = StaticDataParser.reader.ReadInt16();
      if (Game.instance.g_CupData.ContainsKey(key))
        Game.instance.g_CupData[key].Entrants.Add(num2);
    }
    foreach (CupData cupData in Game.instance.g_CupData.Values)
    {
      int subType = (int) cupData.SubType;
    }
  }

  private static void PopulateLeagueData()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index1 = 0; index1 < num1; ++index1)
    {
      LeagueData leagueData = new LeagueData(StaticDataParser.reader);
      int num2 = StaticDataParser.reader.ReadInt32();
      List<short> shortList = new List<short>();
      for (int index2 = 0; index2 < num2; ++index2)
        shortList.Add(StaticDataParser.reader.ReadInt16());
      leagueData.ClubIdList = shortList;
      int num3 = StaticDataParser.reader.ReadInt32();
      List<short> honours = new List<short>();
      for (int index3 = 0; index3 < num3; ++index3)
      {
        short num4 = StaticDataParser.reader.ReadInt16();
        honours.Add(num4);
      }
      leagueData.InitHonours(honours);
      Game.instance.g_LeagueData[leagueData.Id] = leagueData;
    }
  }

  private static void PopulateUnplayableLeagueData()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index1 = 0; index1 < num1; ++index1)
    {
      LeagueData leagueData = new LeagueData(StaticDataParser.reader);
      int num2 = StaticDataParser.reader.ReadInt32();
      List<short> shortList = new List<short>();
      for (int index2 = 0; index2 < num2; ++index2)
        shortList.Add(StaticDataParser.reader.ReadInt16());
      leagueData.ClubIdList = shortList;
      leagueData.InitHonours(new List<short>());
      Game.instance.g_UnplayableLeagueData[leagueData.Id] = leagueData;
    }
    TransfersController.GetInstance().TransferTierList.Initialise();
  }

  private static void PopulateClubData()
  {
    int capacity = StaticDataParser.reader.ReadInt32();
    StaticDataParser.MaxStaticDataClubWikiId = (short) 0;
    Game.instance.g_ClubData.SetSize(capacity);
    for (int index = 0; index < capacity; ++index)
    {
      Club club = new Club(StaticDataParser.reader);
      if ((int) club.WikiId > (int) StaticDataParser.MaxStaticDataClubWikiId)
        StaticDataParser.MaxStaticDataClubWikiId = club.WikiId;
      Game.instance.g_ClubData.Values[(int) club.ID] = club;
      Game.instance.g_ClubData[(int) club.ID].squad.ClubId = club.ID;
      Game.instance.WikiIDToClubID[club.WikiId] = club.ID;
    }
    Game.instance.g_ClubData.PostStaticLoad();
    LeagueList.PostStaticLoad();
  }

  private static void PopulateStadiumData()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      StadiumData stadiumData = new StadiumData()
      {
        StadiumID = StaticDataParser.reader.ReadInt32(),
        Size = StaticDataParser.reader.ReadInt32(),
        CountryDataID = (CountryAssociationID) StaticDataParser.reader.ReadInt32(),
        StadiumDataID = StaticDataParser.reader.ReadInt32()
      };
      Game.instance.g_StadiumData[stadiumData.StadiumID] = stadiumData;
      Game.instance.g_StadiumDataIDLookup[stadiumData.StadiumDataID] = stadiumData.StadiumID;
    }
  }

  private static void PopulateManagerData()
  {
    int num1 = 0;
    int num2 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num2; ++index)
    {
      ManagerData managerData1 = new ManagerData();
      managerData1.Id = StaticDataParser.reader.ReadInt32();
      managerData1.CountryDataId = (CountryAssociationID) StaticDataParser.reader.ReadInt32();
      managerData1.DateOfBirth = DateTime.FromBinary(StaticDataParser.reader.ReadInt64());
      managerData1.ClubId = StaticDataParser.reader.ReadInt16();
      managerData1.ManagerDataId = StaticDataParser.reader.ReadInt32();
      managerData1.Rating = StaticDataParser.reader.ReadByte();
      ManagerData managerData2 = managerData1;
      Game.instance.ManagerController.ManagerDataList[managerData2.Id] = managerData2;
      Game.instance.ManagerController.ManagerWikiIdLookup[managerData2.ManagerDataId] = managerData2.Id;
      if (managerData2.Id > num1)
        num1 = managerData2.Id;
      if (managerData2.ClubId != (short) -1)
        Game.instance.g_ClubData[(int) managerData2.ClubId].ManagerId = managerData2.Id;
    }
    Game.instance.ManagerController.NextManagerId = num1 + 1;
  }

  private static void PopulatePlayerData()
  {
    int capacity = StaticDataParser.reader.ReadInt32();
    StaticDataParser.MaxStaticDataPlayerWikiId = 0;
    Game.instance.g_PlayerData.SetSize(capacity);
    for (int index = 0; index < capacity; ++index)
    {
      PlayerData playerData = new PlayerData(StaticDataParser.reader);
      if (playerData.WikiId > StaticDataParser.MaxStaticDataPlayerWikiId)
        StaticDataParser.MaxStaticDataPlayerWikiId = playerData.WikiId;
      Game.instance.g_PlayerData.Values[playerData.Id] = playerData;
      Game.instance.WikiIDToPlayerID[playerData.WikiId] = playerData.Id;
    }
  }

  private static void PopulateInternationalPlayersData()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      InternationalPlayer internationalPlayer = new InternationalPlayer()
      {
        ID = StaticDataParser.reader.ReadInt32()
      };
      InternationalController.Instance.PlayerController.InternationalPlayers[internationalPlayer.ID] = internationalPlayer;
      CountryAssociationID countryDataId = internationalPlayer.CountryDataID;
      Game.instance.g_InternationalTeam[countryDataId].Squad.AddPlayer(internationalPlayer.Data, eSquadAction.Ignore);
    }
    foreach (InternationalTeam internationalTeam in Game.instance.g_InternationalTeam.Values)
      ;
  }

  private static void PopulateInternationalRetireesData()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
      InternationalController.Instance.PlayerController.InternationalRetiree.Add(StaticDataParser.reader.ReadInt32());
  }

  private static void PopulateInternationalCupsData()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      CupData cupData = new CupData()
      {
        CupDataID = StaticDataParser.reader.ReadInt16(),
        Name = StaticDataParser.reader.ReadString(),
        SubType = CupTypeID.International,
        Honours = new Dictionary<short, short>()
      };
      Game.instance.g_InternationalCupData.Add((int) cupData.CupDataID, cupData);
    }
  }

  private static void PopulateInternationalCupHonours()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
    {
      short key = StaticDataParser.reader.ReadInt16();
      short num2 = StaticDataParser.reader.ReadInt16();
      short num3 = StaticDataParser.reader.ReadInt16();
      if (!Game.instance.g_InternationalCupData[(int) key].Honours.TryAdd(num3, num2))
        DebugSM.LogError($"Duplicate honour imported for CupDataID: {key.ToString()}. This cup already has honours data for the year: {num3.ToString()}");
    }
  }

  private static void PopulatePlayerAttributesRank()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      int id = StaticDataParser.reader.ReadInt32();
      PlayerData playerData = Game.instance.g_PlayerData[id];
      playerData.AttributesRankVotes = StaticDataParser.reader.ReadByte();
      playerData.AttributesRank = StaticDataParser.reader.ReadString();
    }
  }

  private static void PopulateClubRivals()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      short id1 = StaticDataParser.reader.ReadInt16();
      short id2 = StaticDataParser.reader.ReadInt16();
      Game.instance.g_ClubData[(int) id1].Rivals.Add(id2);
      Game.instance.g_ClubData[(int) id2].Rivals.Add(id1);
    }
  }

  private static void PopulatePlayerClubData()
  {
    int num1 = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num1; ++index)
    {
      int id = StaticDataParser.reader.ReadInt32();
      short num2 = StaticDataParser.reader.ReadInt16();
      short num3 = StaticDataParser.reader.ReadInt16();
      PlayerData playerData = Game.instance.g_PlayerData[id];
      playerData.ClubId = num2;
      Game.instance.g_ClubData[(int) num2].squad.AddPlayer(playerData, eSquadAction.Ignore);
      Club.SetSquadNoAvailablity(num2, playerData.SquadNo, false);
      if (num3 != (short) -1)
      {
        LoanReturn loanReturn1 = new LoanReturn();
        loanReturn1.PlayerId = id;
        loanReturn1.ClubBidFromId = num3;
        loanReturn1.ClubBidToId = num2;
        loanReturn1.ReturnDate = DateTime.MinValue;
        LoanReturn loanReturn2 = loanReturn1;
        TransfersController.GetInstance().LoanManager.ReturnManager.AddReturnDate(loanReturn2);
        loanReturn2.ActionLoan();
      }
    }
    foreach (Club club in Game.instance.g_ClubData.Values)
      club.CalculateTransferTier();
  }

  private static void PopulateInternationalTeamData()
  {
    int num = StaticDataParser.reader.ReadInt32();
    for (int index = 0; index < num; ++index)
    {
      InternationalTeam internationalTeam = new InternationalTeam()
      {
        AssociationID = (CountryAssociationID) StaticDataParser.reader.ReadInt32(),
        FormationID = StaticDataParser.reader.ReadInt32(),
        TacklingStyle = StaticDataParser.reader.ReadByte(),
        Mentality = StaticDataParser.reader.ReadByte(),
        PassingStyleID = StaticDataParser.reader.ReadByte(),
        AttackingStyle = StaticDataParser.reader.ReadByte(),
        TempoID = StaticDataParser.reader.ReadByte(),
        PressingID = StaticDataParser.reader.ReadByte(),
        ManagerID = StaticDataParser.reader.ReadInt32(),
        HomeColour1 = StaticDataParser.reader.ReadString(),
        HomeColour2 = StaticDataParser.reader.ReadString(),
        AwayColour1 = StaticDataParser.reader.ReadString(),
        AwayColour2 = StaticDataParser.reader.ReadString(),
        KitID = (int) StaticDataParser.reader.ReadInt16(),
        AwayKitID = (int) StaticDataParser.reader.ReadInt16(),
        StadiumID = (int) StaticDataParser.reader.ReadInt16()
      };
      Game.instance.g_InternationalTeam[internationalTeam.AssociationID] = internationalTeam;
    }
  }

  private static void PopulateInternationalCompetitions()
  {
    StaticDataParser.PopulateInternationalCup(CompetitionID.FifaWorldCup, CupID.FifaWorldCup, 32 /*0x20*/, 8);
    StaticDataParser.PopulateInternationalCup(CompetitionID.Euros, CupID.Euros, 24, 6);
    StaticDataParser.PopulateInternationalCup(CompetitionID.AfcAsianCup, CupID.AfcAsianCup, 16 /*0x10*/, 4);
    StaticDataParser.PopulateInternationalCup(CompetitionID.CopaAmerica, CupID.CopaAmerica, 16 /*0x10*/, 4);
    StaticDataParser.PopulateInternationalCup(CompetitionID.AfricaCupOfNations, CupID.AfricaCupOfNations, 16 /*0x10*/, 4);
  }

  private static void PopulateInternationalCup(
    CompetitionID competitionId,
    CupID cupId,
    int numClubs,
    int numGroups)
  {
    Game.instance.AddToCompetitionsList(competitionId);
    Competition gCompetition = Game.instance.g_competitions[competitionId];
    gCompetition.Name = Game.instance.g_InternationalCupData[(int) cupId].Name;
    gCompetition.PackName = gCompetition.Name;
    gCompetition.LogoFilename = $"https://cdn.soccerwiki.org/images/logos/cups/{((int) cupId).ToString()}.jpg";
    gCompetition.Honours = Game.instance.g_InternationalCupData[(int) cupId].Honours;
    gCompetition.Mode = GameMode.International;
    gCompetition.ID = competitionId;
    gCompetition.NumClubs = numClubs;
    gCompetition.NumGroups = numGroups;
    gCompetition.Continents.Add(Continent.Europe);
    gCompetition.Continents.Add(Continent.Africa);
    gCompetition.Continents.Add(Continent.Asia);
    gCompetition.Continents.Add(Continent.NorthAmerica);
    gCompetition.Continents.Add(Continent.SouthAmerica);
    Game.instance.g_continental_seasonlog.Add(new ContinentalSeasonLogDictionary());
  }
}
