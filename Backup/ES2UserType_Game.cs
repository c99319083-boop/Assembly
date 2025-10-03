// Decompiled with JetBrains decompiler
// Type: ES2UserType_Game
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ManagerCreation;
using System;
using UnityEngine;

#nullable disable
public class ES2UserType_Game : ES2Type
{
  private int loadingCounter;
  private long streamPos;

  public override void WriteNonAlloc(ES2Writer writer)
  {
  }

  public override void Write(object obj, ES2Writer writer)
  {
    Game instance = Game.instance;
    writer.Write<App>(App.instance);
    writer.writer.Write(instance.g_currUser);
    writer.writer.Write(instance.Matchday.SaveSeed);
    writer.Write<int>(instance.g_tm_aim);
    writer.writer.Write(instance.g_bringUpToDate);
    writer.writer.Write((int) instance.Matchday.FlowPosition);
    writer.Write<CountryAssociationID, AssociationSeasonLogList>(instance.g_association_seasonlog);
    writer.Write<CompetitionID, Competition>(instance.g_competitions);
    writer.Write<ContinentalSeasonLogDictionary>(instance.g_continental_seasonlog);
    writer.Write<Season>(instance.g_season);
    writer.Write<CountryAssociationID, Association>(instance.g_association);
    writer.Write<CountryDataList>(instance.g_CountryData);
    writer.Write<int, CupData>(instance.g_CupData);
    writer.Write<PlayerData>(instance.g_PlayerData.Values);
    writer.Write<Club>(instance.g_ClubData.Values);
    writer.Write<CountryAssociationID, InternationalTeam>(instance.g_InternationalTeam);
    writer.Write<eLeagueDataId, LeagueData>(instance.g_LeagueData);
    writer.Write<eLeagueDataId, LeagueData>(instance.g_UnplayableLeagueData);
    writer.Write<int, StadiumData>(instance.g_StadiumData);
    writer.Write<int, int>(instance.g_StadiumDataIDLookup);
    writer.Write<ManagerController>(instance.ManagerController);
    writer.Write<FacilityManager>(instance.FacilityManager);
    writer.Write<ScoutManager>(instance.g_scoutManager);
    writer.Write<TrainingManager>(instance.g_trainingManager);
    writer.Write<YouthManager>(instance.g_youthManager);
    writer.Write<PlayerRespawnProfile>(instance.g_player_respawnprofile);
    writer.WriteDate(instance.g_fixtureTime);
    writer.Write<ManagedClub>(instance.managedClub);
    writer.Write<ManagedClubProfile>(instance.ManagedClubProfile);
    writer.writer.Write((int) instance.ManagedClubCountryId);
    writer.writer.Write(instance.g_startClubID);
    writer.writer.Write(instance.g_clubRating);
    writer.WriteDate(instance.CurrentDate);
    writer.WriteDate(instance.StartDate);
    writer.writer.Write(instance.Seed);
    writer.Write<int, ClubFacilitites>(instance.g_ClubFacilities);
    writer.WriteDate(instance.g_StadiumPieceConstructionFinish);
    writer.writer.Write(instance.g_StadiumUpgradeInProgress);
    writer.writer.Write(instance.g_BuildingSeats);
    writer.writer.Write(instance.g_PrevStandLevel);
    writer.Write<CountryAssociationID>(instance.ChosenCountries);
    writer.Write<TransfersController>(instance.transfersControllerInstance);
    writer.Write<JobApplicationManager>(instance.jobApplicationManager);
    writer.WriteDate(instance.BalanceSheetTime);
    writer.Write<CreateClubGameOverManager>(instance.CaCGameOverManager);
    if (instance.g_matchday_nextfix != (Fixture) null)
    {
      writer.writer.Write(false);
      writer.Write<Fixture>(instance.g_matchday_nextfix);
    }
    else
      writer.writer.Write(true);
    writer.Write<PlayerConcernsScheduler>(instance.playerConcernsScheduler);
    writer.writer.Write((int) instance.g_startLeagueID);
    writer.Write<string>(instance.photoFileManager.PhotoURLDictionary);
    writer.Write<EventSystemController>(instance.eventSystemController);
    writer.Write<ManagerCreationSaveData>(instance.managerCreationSaveData);
    writer.Write<UnlockedManagerTraitData>(instance.UserManagerTraits);
    writer.Write<InternationalController>(instance.InternationalController);
    writer.Write<MLSPlayoffs>(MLSPlayoffs.Instance);
    writer.Write<PreSeasonCompetition>(PreSeason.preSeasonCompetitionList);
    writer.writer.Write(PreSeason.isPreseasonModalShownThisSeason);
    bool tournamentActive = PreSeason.isPreseasonTournamentActive;
    writer.writer.Write(tournamentActive);
    if (tournamentActive)
      writer.Write<PreSeasonCompetition>(PreSeason.preSeasonSelectedEvent);
    writer.Write<ManagedInternationalTeamProfile>(instance.ManagedInternationalTeamProfile);
  }

  public override object Read(ES2Reader reader)
  {
    Game c = ES2Type.GetOrCreate<Game>();
    this.Read(reader, (Component) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Game instance = Game.instance;
    switch (this.loadingCounter)
    {
      case 1:
        ++this.loadingCounter;
        reader.reader.BaseStream.Position = this.streamPos;
        instance.g_continental_seasonlog = reader.ReadList<ContinentalSeasonLogDictionary>();
        instance.g_season = reader.Read<Season>();
        instance.g_association = reader.ReadDictionary<CountryAssociationID, Association>();
        instance.g_CountryData = reader.Read<CountryDataList>();
        instance.g_CupData = reader.ReadDictionary<int, CupData>();
        instance.g_PlayerData.Values = reader.ReadList<PlayerData>();
        instance.g_ClubData.Values = reader.ReadList<Club>();
        instance.g_InternationalTeam = reader.ReadDictionary<CountryAssociationID, InternationalTeam>();
        instance.g_LeagueData = reader.ReadDictionary<eLeagueDataId, LeagueData>();
        instance.g_UnplayableLeagueData = reader.ReadDictionary<eLeagueDataId, LeagueData>();
        instance.g_StadiumData = reader.ReadDictionary<int, StadiumData>();
        instance.g_StadiumDataIDLookup = reader.ReadDictionary<int, int>();
        this.streamPos = reader.reader.BaseStream.Position;
        reader.Dispose();
        Game.instance.StartCoroutine(App.instance.UnloadUnusedAssets());
        break;
      case 2:
        ++this.loadingCounter;
        reader.reader.BaseStream.Position = this.streamPos;
        instance.ManagerController = reader.Read<ManagerController>();
        instance.FacilityManager = reader.Read<FacilityManager>();
        instance.g_scoutManager = reader.Read<ScoutManager>();
        instance.g_trainingManager = reader.Read<TrainingManager>();
        this.streamPos = reader.reader.BaseStream.Position;
        reader.Dispose();
        Game.instance.StartCoroutine(App.instance.UnloadUnusedAssets());
        break;
      case 3:
        ++this.loadingCounter;
        reader.reader.BaseStream.Position = this.streamPos;
        instance.g_youthManager = reader.Read<YouthManager>();
        instance.g_player_respawnprofile = reader.Read<PlayerRespawnProfile>();
        instance.g_fixtureTime = reader.ReadDateTime();
        instance.managedClub = reader.ReadArray<ManagedClub>();
        instance.ManagedClubProfile = reader.Read<ManagedClubProfile>();
        instance.ManagedClubCountryId = (CountryAssociationID) reader.reader.ReadInt32();
        this.streamPos = reader.reader.BaseStream.Position;
        reader.Dispose();
        Game.instance.StartCoroutine(App.instance.UnloadUnusedAssets());
        break;
      case 4:
        ++this.loadingCounter;
        reader.reader.BaseStream.Position = this.streamPos;
        instance.g_startClubID = reader.reader.ReadInt16();
        instance.g_clubRating = reader.reader.ReadInt32();
        instance.CurrentDate = reader.ReadDateTime();
        instance.StartDate = reader.ReadDateTime();
        instance.Seed = reader.reader.ReadInt32();
        instance.g_ClubFacilities = reader.ReadDictionary<int, ClubFacilitites>();
        instance.g_StadiumPieceConstructionFinish = reader.ReadDateTime();
        instance.g_StadiumUpgradeInProgress = reader.reader.ReadBoolean();
        instance.g_BuildingSeats = reader.reader.ReadInt32();
        instance.g_PrevStandLevel = reader.reader.ReadInt32();
        Stadium.yourStadium = instance.CurrentFacilities.StadiumPieces;
        Stadium.yourStadiumGenerated = true;
        instance.ChosenCountries = reader.ReadList<CountryAssociationID>();
        instance.transfersControllerInstance = reader.Read<TransfersController>();
        instance.jobApplicationManager = reader.Read<JobApplicationManager>();
        instance.BalanceSheetTime = reader.ReadDateTime();
        instance.CaCGameOverManager = reader.Read<CreateClubGameOverManager>();
        try
        {
          instance.g_matchday_nextfix = !reader.reader.ReadBoolean() ? reader.Read<Fixture>() : (Fixture) null;
        }
        catch (Exception ex)
        {
        }
        instance.playerConcernsScheduler = reader.Read<PlayerConcernsScheduler>();
        instance.g_startLeagueID = (eLeagueDataId) reader.reader.ReadInt32();
        instance.photoFileManager.PhotoURLDictionary = reader.ReadList<string>();
        instance.eventSystemController = reader.Read<EventSystemController>();
        instance.managerCreationSaveData = reader.Read<ManagerCreationSaveData>();
        if (Save.SaveVersion >= Save.SaveVersions.ManagerTraits)
          instance.UserManagerTraits = reader.ReadList<UnlockedManagerTraitData>();
        instance.InternationalController = reader.Read<InternationalController>();
        MLSPlayoffs.Instance = reader.Read<MLSPlayoffs>();
        PreSeason.ResetPreseasonStaticValues();
        PreSeason.preSeasonCompetitionList = reader.ReadList<PreSeasonCompetition>();
        PreSeason.isPreseasonModalShownThisSeason = reader.reader.ReadBoolean();
        if (reader.reader.ReadBoolean())
        {
          PreSeason.isPreseasonTournamentActive = true;
          PreSeason.preSeasonSelectedEvent = reader.Read<PreSeasonCompetition>();
          PreSeason.preSeasonSelectedEvent = PreSeason.preSeasonCompetitionList[0];
          if (PreSeason.preSeasonSelectedEvent.isTournamentActive)
            PreSeason.preSeasonSelectedEvent.LoadTournamentFixtureReferences();
        }
        instance.ManagedInternationalTeamProfile = reader.Read<ManagedInternationalTeamProfile>();
        this.streamPos = reader.reader.BaseStream.Position;
        reader.Dispose();
        App.instance.StartCoroutine(App.instance.UnloadUnusedAssets());
        break;
      default:
        this.loadingCounter = 1;
        reader.Read<App>();
        instance.g_currUser = reader.reader.ReadInt32();
        instance.Matchday.SaveSeed = reader.reader.ReadInt32();
        if (Save.saveVersion < 6)
        {
          reader.ReadList<ScheduledMessage>();
          reader.ReadDateTime();
        }
        instance.g_tm_aim = reader.ReadArray<int>();
        instance.g_bringUpToDate = reader.reader.ReadBoolean();
        instance.Matchday.FlowPosition = (FlowPosition) reader.reader.ReadInt32();
        instance.g_association_seasonlog = reader.ReadDictionary<CountryAssociationID, AssociationSeasonLogList>();
        instance.g_competitions = reader.ReadDictionary<CompetitionID, Competition>();
        this.streamPos = reader.reader.BaseStream.Position;
        reader.Dispose();
        Game.instance.StartCoroutine(App.instance.UnloadUnusedAssets());
        break;
    }
  }

  public ES2UserType_Game()
    : base(typeof (Game))
  {
  }
}
