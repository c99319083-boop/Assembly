// Decompiled with JetBrains decompiler
// Type: ObjectivesController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using SMSeries.UI;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class ObjectivesController : MonoBehaviour
{
  private const string ClaimedObjectivePrefKey = "ClaimedObjective";
  private const string DailyObjectivesSaveKey = "DailyObjectives";
  private const int MaxDailyClaims = 50;
  private int claimsToday;
  private bool beneathClaimsThreshold;

  public static ObjectivesController Instance { get; set; }

  public bool BeneathClaimThreshold => this.beneathClaimsThreshold;

  private bool IsBeneathClaimThreshold
  {
    get
    {
      long objectiveLastClaimDate = CustomerDataController.Instance.CustomerDataHolder.Userdata.ObjectiveLastClaimDate;
      return Constants.UnixEpochTime.AddMilliseconds((double) objectiveLastClaimDate).Date != CustomerDataController.Instance.ServerTime.Date || this.claimsToday < 50;
    }
  }

  private List<DailyObjective> DailyObjectives { get; set; }

  private void Awake()
  {
    if ((UnityEngine.Object) ObjectivesController.Instance == (UnityEngine.Object) null)
    {
      ObjectivesController.Instance = this;
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
      Matchday.OnProcessPostMatch += new Action<Fixture>(this.UpdateObjectivesPostMatch);
      ManagedClub.OnPlayerAddedToShortList += new System.Action(this.OnPlayerAddedToShortList);
      DailyObjective.ProgressUpdated += new System.Action(this.SaveDailyObjectives);
      App.OnSaveGameEntered += new Action<string>(this.OnSaveGameEntered);
      this.claimsToday = CustomerDataController.Instance.CustomerDataHolder.Userdata.ObjectivesClaimedCount;
      this.beneathClaimsThreshold = this.IsBeneathClaimThreshold;
    }
    else
    {
      if (!((UnityEngine.Object) ObjectivesController.Instance != (UnityEngine.Object) this))
        return;
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
    }
  }

  private void OnDestroy()
  {
    Matchday.OnProcessPostMatch -= new Action<Fixture>(this.UpdateObjectivesPostMatch);
    DailyObjective.ProgressUpdated -= new System.Action(this.SaveDailyObjectives);
    ManagedClub.OnPlayerAddedToShortList -= new System.Action(this.OnPlayerAddedToShortList);
    App.OnSaveGameEntered -= new Action<string>(this.OnSaveGameEntered);
  }

  private void OnSaveGameEntered(string _) => this.LoadDailyObjectives();

  private void SaveDailyObjectives()
  {
    PlayerPrefs.SetString("DailyObjectives", JsonConvert.SerializeObject((object) this.DailyObjectives, Formatting.Indented));
  }

  private void OnPlayerAddedToShortList()
  {
    this.UpdateDailyObjective(ClubObjectiveSubType.DailyShortlist);
  }

  public void SetClaimed(ClubObjectiveSubType objectiveType)
  {
    PlayerPrefs.SetInt(this.GetClaimedObjectivePlayerPrefKey(objectiveType.ToString()), 1);
    ClubObjectivesData clubObjective;
    if (this.TryGetActiveClubObjective(objectiveType, out clubObjective))
    {
      clubObjective.SetClaimed();
      this.SendClaimedTrackingEvent(clubObjective);
    }
    else
    {
      DailyObjective objective;
      if (!this.TryGetActiveDailyObjective(objectiveType, out objective))
        return;
      objective.SetClaimed();
      this.SendClaimedTrackingEvent((ClubObjectivesData) objective);
    }
  }

  private void SendClaimedTrackingEvent(ClubObjectivesData clubObjective)
  {
    AnalyticsController.LogEvent("objectiveClaimed", new Dictionary<string, string>()
    {
      {
        "objectiveType",
        this.GetObjectiveSection(clubObjective).ToString()
      },
      {
        "objectiveName",
        clubObjective.SubType.ToString()
      },
      {
        "gameMode",
        FirebaseEventParam.GetGameModeParamValue()
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      },
      {
        "gameDate",
        FirebaseEventParam.GetGameDateParamValue()
      }
    });
  }

  public void UpdateDailyObjective(ClubObjectiveSubType objectiveType)
  {
    DailyObjective objective;
    if (!this.TryGetActiveDailyObjective(objectiveType, out objective))
      return;
    objective.UpdateObjectiveProgressDynamically(1);
  }

  public void UpdateClubObjectiveDynamically(ClubObjectiveSubType objectiveType)
  {
    ClubObjectivesData clubObjective;
    if (!this.TryGetActiveClubObjective(objectiveType, out clubObjective))
      return;
    clubObjective.UpdateObjectiveProgressDynamically(1);
  }

  public void UpdateClubObjective(ClubObjectiveSubType objectiveType)
  {
    ClubObjectivesData clubObjective;
    if (!this.TryGetActiveClubObjective(objectiveType, out clubObjective))
      return;
    clubObjective.UpdateObjectiveProgress();
  }

  public void UpdateObjectivesPostScoutAssignment(List<CountryAssociationID> countries)
  {
    this.UpdateDailyObjective(ClubObjectiveSubType.DailyScoutAssignment);
    DailyObjective objective;
    if (countries == null || countries.Count <= 0 || !this.TryGetActiveDailyObjective(ClubObjectiveSubType.DailyScoutAssignmentContinent, out objective))
      return;
    CountryData countryData = Game.instance.g_CountryData.Values[(int) objective.AmountNeeded];
    if (!countries.Contains(countryData.ID))
      return;
    objective.Complete();
  }

  public void UpdateObjectivesPostYouthPromotion(PlayerData player)
  {
    if (player.Age > 22)
      return;
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.PromoteYouth);
  }

  private void ProcessFixtureObjectives(Fixture fixture, List<ClubObjectivesData> objectives)
  {
    foreach (ClubObjectivesData objective in objectives)
    {
      switch (objective.SubType)
      {
        case ClubObjectiveSubType.PlayMatches10:
        case ClubObjectiveSubType.PlayMatches25:
        case ClubObjectiveSubType.PlayMatches100:
        case ClubObjectiveSubType.PlayMatches250:
        case ClubObjectiveSubType.PlayMatches500:
        case ClubObjectiveSubType.PlayMatches1000:
        case ClubObjectiveSubType.DailyPlay5:
          objective.UpdateObjectiveProgressDynamically(1);
          continue;
        case ClubObjectiveSubType.WinMatches10:
        case ClubObjectiveSubType.WinMatches25:
        case ClubObjectiveSubType.WinMatches100:
        case ClubObjectiveSubType.WinMatches250:
        case ClubObjectiveSubType.WinMatches500:
        case ClubObjectiveSubType.WinMatches1000:
        case ClubObjectiveSubType.DailyWin2:
          if (fixture.GetManagedClubResult() == Fixture.FixtureResult.Win)
          {
            objective.UpdateObjectiveProgressDynamically(1);
            continue;
          }
          continue;
        case ClubObjectiveSubType.Score10:
        case ClubObjectiveSubType.Score50:
        case ClubObjectiveSubType.Score250:
        case ClubObjectiveSubType.Score750:
        case ClubObjectiveSubType.Score1500:
        case ClubObjectiveSubType.Score2500:
        case ClubObjectiveSubType.DailyScore5:
          objective.UpdateObjectiveProgressDynamically(fixture.GetManagedClubGoals());
          continue;
        case ClubObjectiveSubType.CleanSheets10:
        case ClubObjectiveSubType.CleanSheets25:
        case ClubObjectiveSubType.CleanSheets100:
        case ClubObjectiveSubType.CleanSheets250:
        case ClubObjectiveSubType.CleanSheets500:
        case ClubObjectiveSubType.CleanSheets1000:
        case ClubObjectiveSubType.DailyCleanSheet:
          if (fixture.GetOppositionClubGoals() == 0)
          {
            objective.UpdateObjectiveProgressDynamically(1);
            continue;
          }
          continue;
        case ClubObjectiveSubType.UndefeatedConsecutive5:
          this.UpdateUndefeatedConsecutiveObjective(objective, fixture);
          continue;
        case ClubObjectiveSubType.ScoreLeagueGoals:
          this.UpdateScoreLeagueGoalsObjective(objective, fixture);
          continue;
        case ClubObjectiveSubType.ConcedeLeagueGoals:
          this.UpdateConcedeLeagueGoalsObjective(objective, fixture);
          continue;
        case ClubObjectiveSubType.BeatRivals:
          this.UpdateBeatRivalsObjective(objective, fixture);
          continue;
        case ClubObjectiveSubType.DailySubs3:
          if (fixture.sub.Count > 0)
          {
            int managedClubSubs = fixture.GetManagedClubSubs();
            if ((double) managedClubSubs >= objective.GetRequiredAmount())
            {
              objective.UpdateObjectiveProgressDynamically(managedClubSubs);
              continue;
            }
            continue;
          }
          continue;
        case ClubObjectiveSubType.DailyScoreDefenders3:
          int goalsForPosition1 = fixture.GetManagedClubGoalsForPosition(BasicPosition.Defender);
          objective.UpdateObjectiveProgressDynamically(goalsForPosition1);
          continue;
        case ClubObjectiveSubType.DailyScoreMidfielders3:
          int goalsForPosition2 = fixture.GetManagedClubGoalsForPosition(BasicPosition.Midfielder);
          objective.UpdateObjectiveProgressDynamically(goalsForPosition2);
          continue;
        case ClubObjectiveSubType.DailyWinPossession60:
          if (fixture.GetManagedClubResult() == Fixture.FixtureResult.Win)
          {
            byte managedClubPossession = fixture.GetManagedClubPossession();
            if ((double) managedClubPossession >= objective.GetRequiredAmount() && !objective.Completed)
            {
              objective.UpdateObjectiveProgressDynamically((int) managedClubPossession);
              continue;
            }
            continue;
          }
          continue;
        case ClubObjectiveSubType.DailyWinShots8:
          if (fixture.GetManagedClubResult() == Fixture.FixtureResult.Win)
          {
            byte managedClubShots = fixture.GetManagedClubShots();
            if ((double) managedClubShots >= objective.GetRequiredAmount())
            {
              objective.UpdateObjectiveProgressDynamically((int) managedClubShots);
              continue;
            }
            continue;
          }
          continue;
        default:
          continue;
      }
    }
  }

  private void UpdateScoreLeagueGoalsObjective(ClubObjectivesData clubObjective, Fixture fixture)
  {
    if (fixture.competitiontype != eCompetitionType.League)
      return;
    clubObjective.UpdateObjectiveProgressDynamically(fixture.GetManagedClubGoals());
  }

  private void UpdateConcedeLeagueGoalsObjective(ClubObjectivesData clubObjective, Fixture fixture)
  {
    if (fixture.competitiontype != eCompetitionType.League)
      return;
    clubObjective.UpdateObjectiveProgressDynamically(fixture.GetOppositionClubGoals());
  }

  private void UpdateBeatRivalsObjective(ClubObjectivesData clubObjective, Fixture fixture)
  {
    if (fixture.competitiontype != eCompetitionType.League || (int) fixture.OpponentId(Game.GetCurrentUserClubID()) != (int) (short) clubObjective.GetRequiredAmount() || fixture.GetManagedClubResult() != Fixture.FixtureResult.Win)
      return;
    clubObjective.UpdateObjectiveProgressDynamically((int) clubObjective.GetRequiredAmount());
    clubObjective.CompleteObjective();
  }

  private void UpdateUndefeatedConsecutiveObjective(
    ClubObjectivesData clubObjective,
    Fixture fixture)
  {
    if (clubObjective.Completed)
      return;
    if (fixture.GetManagedClubResult() == Fixture.FixtureResult.Lose)
      clubObjective.ClearProgressIfIncomplete();
    else
      clubObjective.UpdateObjectiveProgressDynamically(1);
  }

  private void UpdateObjectivesPostMatch(Fixture fixture)
  {
    if (!fixture.IsClubMode)
      return;
    this.ProcessFixtureObjectives(fixture, Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives);
    List<ClubObjectivesData> objectives = new List<ClubObjectivesData>((IEnumerable<ClubObjectivesData>) this.DailyObjectives);
    this.ProcessFixtureObjectives(fixture, objectives);
  }

  public void UpdateObjectivesPostPlayerPurchase(eType transferType)
  {
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers10);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers25);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers100);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers250);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers500);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.RecruitPlayers1000);
    if (transferType != eType.FreeAgent)
      return;
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.SignFreeAgent);
  }

  public void UpdateObjectivesPostPlayerSold(PlayerData playerData, short managedClubID)
  {
    switch (playerData.IsHappyWithClubStatus(managedClubID))
    {
      case PlayerConcernSummary.Unhappy:
      case PlayerConcernSummary.VeryUnhappy:
        this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.LetGoUnhappyPlayer);
        break;
    }
  }

  public void UpdateObjectivesPostFacilityUpgrade(Facility facilityType)
  {
    switch (facilityType)
    {
      case Facility.ClubZone:
        this.UpdateClubObjective(ClubObjectiveSubType.ClubZoneUpgrade);
        this.UpdateClubObjective(ClubObjectiveSubType.ClubZoneUpgradeLong);
        this.UpdateClubObjective(ClubObjectiveSubType.MaxClubZoneLong);
        break;
      case Facility.YouthAcademy:
        this.UpdateClubObjective(ClubObjectiveSubType.YouthUpgrade);
        this.UpdateClubObjective(ClubObjectiveSubType.YouthUpgradeLong);
        this.UpdateClubObjective(ClubObjectiveSubType.MaxYouthLong);
        break;
      case Facility.Training:
        this.UpdateClubObjective(ClubObjectiveSubType.TrainingUpgrade);
        this.UpdateClubObjective(ClubObjectiveSubType.TrainingUpgradeLong);
        this.UpdateClubObjective(ClubObjectiveSubType.MaxTrainingLong);
        break;
      case Facility.Scouting:
        this.UpdateClubObjective(ClubObjectiveSubType.ScoutingUpgrade);
        this.UpdateClubObjective(ClubObjectiveSubType.ScoutingUpgradeLong);
        this.UpdateClubObjective(ClubObjectiveSubType.MaxScoutingLong);
        break;
    }
  }

  public void UpdateObjectivesPostTraining()
  {
    this.UpdateDailyObjective(ClubObjectiveSubType.DailyTraining);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions10);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions25);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions100);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions250);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions500);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.TrainingSessions1000);
  }

  public void UpdatePlayerOfMonthObjective(int playerOfMonth)
  {
    if ((int) Game.playerData(playerOfMonth).ClubId != (int) Game.GetCurrentUserClubID())
      return;
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.PlayerGetsTeamMonth);
  }

  public void UpdateContractExtensionObjective(PlayerData playerData)
  {
    if (playerData.SquadStatus != ePlayerSquadStatus.KeyPlayer)
      return;
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.ContractExtensionKeyPlayer);
  }

  public void UpdateObjectivesPostContinentalWin(CompetitionID competitionID)
  {
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.Treble);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.Quadruple);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.DominateTrophies);
  }

  public void UpdateObjectivesPostCupWin(Cup cup)
  {
    if ((int) CupData.GetFirstCupIDForCountry(Game.CurrentUserClubAssociationID) == cup.CupDataID)
      this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.Treble);
    this.UpdateCupWinnerObjective(cup);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.Quadruple);
    this.UpdateClubObjectiveDynamically(ClubObjectiveSubType.DominateTrophies);
  }

  private void UpdateCupWinnerObjective(Cup cup)
  {
    ClubObjectivesData clubObjective;
    if (!this.TryGetActiveClubObjective(ClubObjectiveSubType.CupWinner, out clubObjective) || (int) clubObjective.GetRequiredAmount() != cup.CupDataID)
      return;
    clubObjective.UpdateObjectiveProgressDynamically((int) clubObjective.GetRequiredAmount());
    clubObjective.CompleteObjective();
  }

  public void UpdateCupRunObjectivePostSemiFinalRoundWin(Cup cup)
  {
    ClubObjectivesData clubObjective;
    if (!this.TryGetActiveClubObjective(ClubObjectiveSubType.CupRun, out clubObjective) || (int) clubObjective.GetRequiredAmount() != cup.CupDataID || !(cup.GetRoundName() == "Semi Final"))
      return;
    clubObjective.UpdateObjectiveProgressDynamically((int) clubObjective.GetRequiredAmount());
    clubObjective.CompleteObjective();
  }

  private void LoadDailyObjectives()
  {
    if (PlayerPrefs.HasKey("DailyObjectives"))
    {
      this.DailyObjectives = JsonConvert.DeserializeObject<List<DailyObjective>>(PlayerPrefs.GetString("DailyObjectives"));
      if (this.DailyObjectives == null || this.DailyObjectives.Count <= 0)
        return;
      DateTime? day = this.DailyObjectives[0]?.day;
      DateTime date = CustomerDataController.Instance.ServerTime.Date;
      if ((day.HasValue ? (day.HasValue ? (day.GetValueOrDefault() != date ? 1 : 0) : 0) : 1) == 0)
        return;
      this.PopulateNewDailyObjectives();
    }
    else
      this.PopulateNewDailyObjectives();
  }

  public void PopulateNewDailyObjectives()
  {
    this.DailyObjectives = new List<DailyObjective>();
    List<ClubObjectiveSubType> objectiveSubTypeList = new List<ClubObjectiveSubType>()
    {
      ClubObjectiveSubType.DailyScore5,
      ClubObjectiveSubType.DailySubs3,
      ClubObjectiveSubType.DailyScoreDefenders3,
      ClubObjectiveSubType.DailyScoreMidfielders3,
      ClubObjectiveSubType.DailyPlay5,
      ClubObjectiveSubType.DailyCleanSheet,
      ClubObjectiveSubType.DailyWin2,
      ClubObjectiveSubType.DailyBoostFitness3,
      ClubObjectiveSubType.DailyBoostMorale3,
      ClubObjectiveSubType.DailyBoostChemistry3,
      ClubObjectiveSubType.DailyAssignSetPieceTaker,
      ClubObjectiveSubType.DailyScoutAssignment,
      ClubObjectiveSubType.DailyScoutAssignmentContinent,
      ClubObjectiveSubType.DailyTraining,
      ClubObjectiveSubType.DailyShortlist,
      ClubObjectiveSubType.DailyWinPossession60,
      ClubObjectiveSubType.DailyWinShots8
    };
    int num = (int) RemoteConfig.GetValue(RemoteKeys.NumDailyObjectives, 5L);
    System.Random random = new System.Random();
    for (int index1 = 0; index1 < num && objectiveSubTypeList.Count > 0; ++index1)
    {
      int index2 = random.Next(objectiveSubTypeList.Count);
      ClubObjectiveSubType objectiveType = objectiveSubTypeList[index2];
      objectiveSubTypeList.RemoveAt(index2);
      this.AddDailyObjective(objectiveType);
    }
    this.SaveDailyObjectives();
    TasklistManager.CreateObjectiveTask(TaskType.ObjectiveReminder);
  }

  private void AddDailyObjective(ClubObjectiveSubType objectiveType)
  {
    this.AddObjective(this.GetNewDailyObjective(objectiveType));
  }

  private void AddObjective(DailyObjective objective)
  {
    if (objective == null || this.TryGetActiveDailyObjective(objective.SubType, out DailyObjective _))
      return;
    this.DailyObjectives.Add(objective);
  }

  private DailyObjective GetNewDailyObjective(ClubObjectiveSubType objectiveType)
  {
    DailyObjective newDailyObjective = (DailyObjective) null;
    switch (objectiveType)
    {
      case ClubObjectiveSubType.DailyScore5:
      case ClubObjectiveSubType.DailyPlay5:
        newDailyObjective = new DailyObjective(objectiveType, 5.0);
        break;
      case ClubObjectiveSubType.DailySubs3:
      case ClubObjectiveSubType.DailyScoreDefenders3:
      case ClubObjectiveSubType.DailyScoreMidfielders3:
      case ClubObjectiveSubType.DailyBoostFitness3:
      case ClubObjectiveSubType.DailyBoostMorale3:
      case ClubObjectiveSubType.DailyBoostChemistry3:
        newDailyObjective = new DailyObjective(objectiveType, 3.0);
        break;
      case ClubObjectiveSubType.DailyCleanSheet:
      case ClubObjectiveSubType.DailyAssignSetPieceTaker:
      case ClubObjectiveSubType.DailyScoutAssignment:
      case ClubObjectiveSubType.DailyTraining:
      case ClubObjectiveSubType.DailyShortlist:
        newDailyObjective = new DailyObjective(objectiveType);
        break;
      case ClubObjectiveSubType.DailyWin2:
        newDailyObjective = new DailyObjective(objectiveType, 2.0);
        break;
      case ClubObjectiveSubType.DailyScoutAssignmentContinent:
        List<Continent> continentList = Scouting.SelectableContinents(Game.instance.ManagedClubCountry.ContinentId);
        System.Random random = new System.Random();
        for (int index = 0; index < 20; ++index)
        {
          int amountNeeded = random.Next(Game.instance.g_CountryData.Values.Length);
          CountryData countryData = Game.instance.g_CountryData.Values[amountNeeded];
          if (countryData != null && continentList.Contains(countryData.ContinentId) && countryData.Popular)
          {
            newDailyObjective = new DailyObjective(objectiveType, (double) amountNeeded);
            break;
          }
        }
        break;
      case ClubObjectiveSubType.DailyWinPossession60:
        newDailyObjective = new DailyObjective(objectiveType, 60.0);
        break;
      case ClubObjectiveSubType.DailyWinShots8:
        newDailyObjective = new DailyObjective(objectiveType, 8.0);
        break;
      default:
        throw new ArgumentOutOfRangeException(nameof (objectiveType), (object) objectiveType, "Unsupported daily objective type");
    }
    newDailyObjective?.SetUp();
    return newDailyObjective;
  }

  private bool TryGetActiveDailyObjective(
    ClubObjectiveSubType objectiveType,
    out DailyObjective objective)
  {
    foreach (DailyObjective dailyObjective in this.DailyObjectives)
    {
      if (dailyObjective.SubType == objectiveType)
      {
        objective = dailyObjective;
        return true;
      }
    }
    objective = (DailyObjective) null;
    return false;
  }

  private bool TryGetActiveClubObjective(
    ClubObjectiveSubType objectiveType,
    out ClubObjectivesData clubObjective)
  {
    ManagedClubProfile managedClubProfile = Game.instance.ManagedClubProfile;
    if (managedClubProfile != null)
    {
      foreach (ClubObjectivesData clubObjective1 in managedClubProfile?.ObjectivesList.ClubObjectives)
      {
        if (clubObjective1.SubType == objectiveType)
        {
          clubObjective = clubObjective1;
          return true;
        }
      }
    }
    clubObjective = (ClubObjectivesData) null;
    return false;
  }

  public ClubObjectivesData GetActiveClubObjective(ClubObjectiveSubType objectiveType)
  {
    foreach (ClubObjectivesData clubObjective in Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives)
    {
      if (clubObjective.SubType == objectiveType)
        return clubObjective;
    }
    return (ClubObjectivesData) null;
  }

  public List<ClubObjectivesData> GetObjectivesForSection(ObjectiveSection section)
  {
    List<ClubObjectivesData> objectivesForSection = new List<ClubObjectivesData>();
    foreach (ClubObjectivesData clubObjective in Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives)
    {
      if (this.GetObjectiveSection(clubObjective) == section)
        objectivesForSection.Add(clubObjective);
    }
    return objectivesForSection;
  }

  public void UpdateObjectivesAfterContinentals()
  {
    if (Game.instance.g_season.CountriesLeaguesComplete.Count <= 0)
      return;
    foreach (Competition competition in Game.instance.g_competitions.Values)
    {
      if (competition.IsClubMode && competition.Cup.InCup.Count > 1)
        return;
    }
    this.CheckEndOfSeasonObjectives();
  }

  public void CheckEndOfSeasonObjectives()
  {
    List<ClubObjectiveSubType> leagueOnlyChecks = this.GetObjectiveTypesForPostLeagueOnlyChecks();
    foreach (ClubObjectivesData clubObjective in Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives)
    {
      if (!leagueOnlyChecks.Contains(clubObjective.SubType))
        this.UpdateObjectiveEndOfSeason(clubObjective);
    }
  }

  private void UpdateObjectiveEndOfSeason(ClubObjectivesData objective)
  {
    if (objective == null || objective.CompletedOrFailed)
      return;
    objective.CheckObjectiveEndSeason();
    if (objective.CompletedOrFailed || !objective.IsExpired())
      return;
    objective.FailObjective();
  }

  private List<ClubObjectiveSubType> GetObjectiveTypesForPostLeagueOnlyChecks()
  {
    return new List<ClubObjectiveSubType>()
    {
      ClubObjectiveSubType.WinLeagueShort,
      ClubObjectiveSubType.WinLeagueLong,
      ClubObjectiveSubType.FinishTopPercent,
      ClubObjectiveSubType.PromotedShort,
      ClubObjectiveSubType.PromotedLong,
      ClubObjectiveSubType.AvoidRelegation,
      ClubObjectiveSubType.MaintainLeagueStatus,
      ClubObjectiveSubType.PlayOffsLong,
      ClubObjectiveSubType.PlayOffsShort,
      ClubObjectiveSubType.ThreeConsecutiveLeagues,
      ClubObjectiveSubType.RetainLeague
    };
  }

  public void UpdateObjectivesPostLeague()
  {
    foreach (ClubObjectiveSubType postLeagueOnlyCheck in this.GetObjectiveTypesForPostLeagueOnlyChecks())
      this.UpdateObjectiveEndOfSeason(this.GetActiveClubObjective(postLeagueOnlyCheck));
    ClubObjectiveSubType[] objectiveSubTypeArray = new ClubObjectiveSubType[3]
    {
      ClubObjectiveSubType.DominateTrophies,
      ClubObjectiveSubType.Treble,
      ClubObjectiveSubType.Quadruple
    };
    foreach (ClubObjectiveSubType objectiveType in objectiveSubTypeArray)
    {
      if (this.GetActiveClubObjective(objectiveType) is GrowthObjective activeClubObjective)
        activeClubObjective.UpdateLeagueWinCountEndSeason();
    }
  }

  public void SaveObjectivesWhenClaimed(List<string> objectiveTypes)
  {
    if (Game.instance.ManagedClubProfile == null)
    {
      Helpers.ShowSaveToastFailed();
    }
    else
    {
      foreach (string objectiveType in objectiveTypes)
      {
        PlayerPrefs.DeleteKey(this.GetClaimedObjectivePlayerPrefKey(objectiveType));
        ClubObjectiveSubType result;
        if (Enum.TryParse<ClubObjectiveSubType>(objectiveType, out result))
        {
          ClubObjectivesData activeClubObjective = this.GetActiveClubObjective(result);
          if (activeClubObjective != null && ClubObjectives.GetNextMilestoneForClaimedObjective(activeClubObjective.SubType) != null)
            ClubObjectives.RemoveObjective(activeClubObjective);
        }
      }
      Save.SaveData();
    }
  }

  public ObjectiveSection GetObjectiveSection(ClubObjectivesData datum)
  {
    if (datum.GetType() == typeof (DailyObjective))
      return ObjectiveSection.Daily;
    ClubObjectiveSubType subType = datum.SubType;
    if (subType <= ClubObjectiveSubType.SignYoungPlayersShort)
    {
      switch (subType)
      {
        case ClubObjectiveSubType.WinLeagueShort:
        case ClubObjectiveSubType.WinLeagueLong:
        case ClubObjectiveSubType.FinishTopPercent:
        case ClubObjectiveSubType.PlayOffsShort:
        case ClubObjectiveSubType.PlayOffsLong:
        case ClubObjectiveSubType.PromotedShort:
        case ClubObjectiveSubType.PromotedLong:
        case ClubObjectiveSubType.WinContComp:
        case ClubObjectiveSubType.AvoidRelegation:
        case ClubObjectiveSubType.MaintainLeagueStatus:
        case ClubObjectiveSubType.Profit:
          break;
        case ClubObjectiveSubType.QualifyCont:
        case ClubObjectiveSubType.ReduceWage:
        case ClubObjectiveSubType.MaintainWage:
          goto label_7;
        default:
          if (subType == ClubObjectiveSubType.SignYoungPlayersShort)
            break;
          goto label_7;
      }
    }
    else if (subType != ClubObjectiveSubType.ManagerOfSeason && (uint) (subType - 85) > 18U)
      goto label_7;
    return ObjectiveSection.Season;
label_7:
    return ObjectiveSection.Club;
  }

  public bool IsAnyObjectiveClaimable()
  {
    foreach (ClubObjectivesData dailyObjective in this.DailyObjectives)
    {
      if (dailyObjective.Claimable)
        return true;
    }
    foreach (ClubObjectivesData clubObjective in Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives)
    {
      if (clubObjective.Claimable)
        return true;
    }
    return false;
  }

  public List<DailyObjective> GetDailyObjectives()
  {
    this.LoadDailyObjectives();
    return this.DailyObjectives;
  }

  public void CheckClaimThreshold(int claimedToday)
  {
    this.claimsToday = claimedToday;
    this.beneathClaimsThreshold = this.IsBeneathClaimThreshold;
    if (this.beneathClaimsThreshold)
      return;
    EventManager.Instance.Trigger<OnDailyClaimedThresholdReached>(new OnDailyClaimedThresholdReached());
    Helpers.ShowToast(Translation.GetText("toast-max-objectives-claimed"));
  }

  public string GetClaimedObjectivePlayerPrefKey(string objectiveType)
  {
    return "ClaimedObjective" + objectiveType;
  }
}
