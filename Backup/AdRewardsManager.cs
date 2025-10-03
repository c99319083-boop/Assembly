// Decompiled with JetBrains decompiler
// Type: AdRewardsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.FacilitiesScreen;
using SMSeries.UI.FacilitiesScreen.Training;
using System;
using UnityEngine;

#nullable disable
public class AdRewardsManager : MonoBehaviour
{
  public int playerId = -1;

  public void GiveRewardForVideo(RewardVideoType type)
  {
    switch (type)
    {
      case RewardVideoType.FreePackRewardVideoCash:
      case RewardVideoType.FreePackRewardVideoBoosts:
      case RewardVideoType.FreePackRewardVideoCreditsOne:
      case RewardVideoType.FreePackRewardVideoCreditsTwo:
      case RewardVideoType.DoubleFreePackRewardVideoCash:
      case RewardVideoType.DoubleFreePackRewardVideoBoosts:
      case RewardVideoType.DoubleFreePackRewardVideoCreditsOne:
      case RewardVideoType.DoubleFreePackRewardVideoCreditsTwo:
        this.RewardVideoFreePackHandle(type);
        break;
      case RewardVideoType.PreMatchPlayerBoost:
        this.GivePreMatchPlayerBoostReward();
        break;
      case RewardVideoType.FacilityUpgradeReduce:
        this.GiveFacilityUpgradeReduceReward();
        break;
      case RewardVideoType.MoraleBoost:
        this.GiveMoraleBoostReward();
        break;
      case RewardVideoType.FitnessBoost:
        this.GiveFitnessBoostReward();
        break;
      case RewardVideoType.HealBoost:
        this.GiveHealBoostReward();
        break;
      case RewardVideoType.SuspensionBoost:
        this.GiveSuspensionBoostReward();
        break;
      case RewardVideoType.ChemistryBoost:
        this.GiveChemistryBoostReward();
        break;
      case RewardVideoType.TeamFitnessReward:
        this.GiveTeamFitnessReward();
        break;
      case RewardVideoType.ScoutReport:
        this.GiveScoutReportReward();
        break;
      case RewardVideoType.CashReward:
        this.GiveCashReward();
        break;
      case RewardVideoType.Training:
        this.GiveTrainingReward();
        break;
      case RewardVideoType.Stadium:
        this.GiveStadiumUpgradeReduceReward();
        AnalyticsController.LogEvent("stadiumBuildingRushedRewardAd");
        break;
      case RewardVideoType.RefreshPreSeasonOptions:
        System.Action refereshAdWatched = AdMobController.PreseasonRefereshAdWatched;
        if (refereshAdWatched != null)
          refereshAdWatched();
        AnalyticsController.LogEvent("refreshPreSeasonOptionsRewardAd");
        break;
      case RewardVideoType.ProfileScoutReport:
        this.GiveProfileScoutReportReward();
        break;
    }
  }

  private void RewardVideoFreePackHandle(RewardVideoType rewardType)
  {
    ModalController.Instance().ShowRewardedVideoPackModal(rewardType);
  }

  public void GiveCashReward()
  {
    double amount = 4000000.0 * Math.Pow((double) ((int) Game.CurrentUserClubData.AverageRating + 1) / 100.0, 15.0);
    Game.instance.CurrentManagedClub.Balance += amount;
    Game.instance.CurrentManagedClub.BalanceSheet[Game.instance.CurrentManagedClub.CurrentBalanceSheet].OtherIncome += amount;
    AnalyticsController.TrackCashInEvent("RewardVideo", amount);
  }

  public void GiveTeamFitnessReward()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Club.GetPlayers(Game.GetCurrentUserClubID()).Players)
      player.ApplyFitnessBoost((int) ((double) player.Fitness * 0.05));
  }

  public void GiveSuspensionBoostReward()
  {
    if (global::UI.Mode == GameMode.Club)
      this.ClubSuspensionBoost();
    else
      this.InternationalSuspensionBoost();
    AnalyticsController.TrackBoostOutEvent(BoostType.Suspension, "RewardAd");
    Action<int> giveBoostCallback = AdMobController.OnGiveBoostCallback;
    if (giveBoostCallback == null)
      return;
    giveBoostCallback(this.playerId);
  }

  private void ClubSuspensionBoost()
  {
    ManagedClub currentUserClub = Game.CurrentUserClub;
    eCompetitionType eCompetitionType = eCompetitionType.None;
    CompetitionID key = CompetitionID.None;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.playerData(this.playerId).ClubId);
    if (nextFixtureForTeam != null)
    {
      CrashReportLogging.LogToConsole($"nextFix.competitiontype: {eCompetitionType} | nextFix.competitionid: {key}");
      eCompetitionType = nextFixtureForTeam.fixture.competitiontype;
      key = nextFixtureForTeam.fixture.CompetitionID;
    }
    CrashReportLogging.LogToConsole($"nextFixCompType: {eCompetitionType} | nextFixCompID: {key}");
    if (eCompetitionType == eCompetitionType.Continental)
    {
      CrashReportLogging.LogToConsole("nextFixCompType is CONTINENTAL");
      Competition competition;
      if (!Game.instance.g_competitions.TryGetValue(key, out competition))
        return;
      CrashReportLogging.LogToConsole($"Does comp.matchban contain playerID? {competition.MatchBan.ContainsKey(this.playerId)}");
      if (!competition.MatchBan.ContainsKey(this.playerId))
        return;
      competition.MatchBan[this.playerId]--;
      if (competition.MatchBan[this.playerId] > 0)
        return;
      competition.MatchBan.Remove(this.playerId);
    }
    else
    {
      CountryAssociationID clubAssociationId = Game.CurrentUserClubAssociationID;
      if (clubAssociationId == CountryAssociationID.NoAssociation)
        return;
      CrashReportLogging.LogToConsole("nextFixCompType is NOT CONTINENTAL");
      Association association;
      if (!Game.instance.g_association.TryGetValue(clubAssociationId, out association))
        return;
      CrashReportLogging.LogToConsole($"Does assoc.matchban contain playerID? {association.MatchBan.ContainsKey(this.playerId)}");
      if (!association.MatchBan.ContainsKey(this.playerId))
        return;
      association.MatchBan[this.playerId]--;
      if (association.MatchBan[this.playerId] > 0)
        return;
      association.MatchBan.Remove(this.playerId);
    }
  }

  private void InternationalSuspensionBoost()
  {
    Competition competition;
    if (!Game.instance.CurrentManagedInternationalTeam.TryGetCurrentOrNextCompetition(out competition))
      return;
    PlayerSuspensions suspensions = competition.Suspensions;
    if (!suspensions.IsPlayerSuspended(this.playerId))
      return;
    suspensions.ReduceMatchBans(this.playerId);
  }

  public void GiveChemistryBoostReward()
  {
    float amount = 10f;
    PlayerData playerData = Game.playerData(this.playerId);
    PlayerTeamCohesion playerTeamCohesion = new PlayerTeamCohesion();
    if (global::UI.Mode == GameMode.International)
    {
      if (Game.instance.CurrentManagedInternationalTeam.Squad.Players.Contains(playerData))
        InternationalController.Instance.PlayerController.Get(playerData).Cohesion.AlterBoostAmount(amount);
    }
    else
    {
      PlayerTeamCohesion teamCohesion = playerData.TeamCohesion;
      float trainingAmount = teamCohesion.TrainingAmount;
      if ((double) trainingAmount < (double) PlayerTeamCohesion.PercentageDistribution.Training)
      {
        teamCohesion.AlterTrainingCohesion(amount);
        if ((double) amount > (double) PlayerTeamCohesion.PercentageDistribution.Training - (double) trainingAmount)
          amount -= (float) PlayerTeamCohesion.PercentageDistribution.Training - trainingAmount;
        else
          amount = 0.0f;
      }
      if ((double) amount > 0.0 && (double) teamCohesion.MatchAmount < (double) PlayerTeamCohesion.PercentageDistribution.Match)
        teamCohesion.AlterTacticsCohesion(amount);
    }
    AnalyticsController.TrackBoostOutEvent(BoostType.Chemistry, "RewardAd");
    Action<int> giveBoostCallback = AdMobController.OnGiveBoostCallback;
    if (giveBoostCallback == null)
      return;
    giveBoostCallback(this.playerId);
  }

  public void GiveHealBoostReward()
  {
    if (!Game.playerData(this.playerId).IsInjured)
      return;
    Game.instance.g_injuredPlayers.ReduceInjuryLength(this.playerId, -7);
    AnalyticsController.TrackBoostOutEvent(BoostType.Injury, "RewardAd");
    Action<int> giveBoostCallback = AdMobController.OnGiveBoostCallback;
    if (giveBoostCallback == null)
      return;
    giveBoostCallback(this.playerId);
  }

  public void GiveFitnessBoostReward()
  {
    PlayerData playerData = Game.playerData(this.playerId);
    if (global::UI.Mode == GameMode.International)
    {
      if (Game.instance.CurrentManagedInternationalTeam.Squad.Players.Contains(playerData))
      {
        InternationalPlayer internationalPlayer = InternationalController.Instance.PlayerController.Get(playerData);
        internationalPlayer.Data.ApplyFitnessBoost(10, (PlayerStatusInfo) internationalPlayer.Status);
      }
    }
    else
      playerData.ApplyFitnessBoost(10);
    AnalyticsController.TrackBoostOutEvent(BoostType.Fitness, "RewardAd");
    Action<int> giveBoostCallback = AdMobController.OnGiveBoostCallback;
    if (giveBoostCallback == null)
      return;
    giveBoostCallback(this.playerId);
  }

  public void GiveMoraleBoostReward()
  {
    PlayerData playerData = Game.playerData(this.playerId);
    if (global::UI.Mode == GameMode.International)
    {
      if (Game.instance.CurrentManagedInternationalTeam.Squad.Players.Contains(playerData))
      {
        InternationalPlayer internationalPlayer = InternationalController.Instance.PlayerController.Get(playerData);
        internationalPlayer.Data.ApplyMoraleBoost(playerStatus: (PlayerStatusInfo) internationalPlayer.Status);
      }
    }
    else
      playerData.ApplyMoraleBoost();
    AnalyticsController.TrackBoostOutEvent(BoostType.Morale, "RewardAd");
    Action<int> giveBoostCallback = AdMobController.OnGiveBoostCallback;
    if (giveBoostCallback == null)
      return;
    giveBoostCallback(this.playerId);
  }

  public void GiveScoutReportReward()
  {
    System.Action scoutReportAdWatched = AdMobController.OnScoutReportAdWatched;
    if (scoutReportAdWatched == null)
      return;
    scoutReportAdWatched();
  }

  public void GiveProfileScoutReportReward()
  {
    System.Action scoutReportAdWatched = AdMobController.OnScoutReportAdWatched;
    if (scoutReportAdWatched == null)
      return;
    scoutReportAdWatched();
  }

  public void GiveTrainingReward()
  {
    TrainingReportsModal objectOfType1 = UnityEngine.Object.FindObjectOfType<TrainingReportsModal>();
    if ((UnityEngine.Object) objectOfType1 == (UnityEngine.Object) null)
    {
      TrainingScreen objectOfType2 = UnityEngine.Object.FindObjectOfType<TrainingScreen>();
      if ((UnityEngine.Object) objectOfType2 != (UnityEngine.Object) null)
      {
        objectOfType2.OnClickTrainingReports();
        objectOfType1 = UnityEngine.Object.FindObjectOfType<TrainingReportsModal>();
      }
    }
    if ((UnityEngine.Object) objectOfType1 != (UnityEngine.Object) null)
      objectOfType1.StartCoroutine(objectOfType1.ProcessTraining());
    else
      global::Training.Process();
    TrainingManager.SetUsedRewardAd(true);
  }

  public void GiveFacilityUpgradeReduceReward()
  {
    Game.instance.FacilityManager.RewardAdUnlock.UnlockDate = Game.instance.FacilityManager.RewardAdUnlock.UnlockDate.AddDays(-7.0);
    CrashReportLogging.LogToConsole("Giving facility reward ad, currently on screen " + global::UI.GetInstance().g_currentscreen.ToString());
    Action<Facility> facilityUpgradeTime = AdMobController.OnReduceFacilityUpgradeTime;
    if (facilityUpgradeTime == null)
      return;
    facilityUpgradeTime(Game.instance.FacilityManager.RewardAdUnlock.FacilityID);
  }

  public void GiveStadiumUpgradeReduceReward()
  {
    Stadium.ReduceStadiumUpgradeTime(-7);
    StadiumScreen stadiumScreen = global::UI.GetInstance().StadiumScreen;
    CrashReportLogging.NullCheck((object) stadiumScreen, "stadiumScreen", "SM25-2255");
    if (Stadium.StadiumUpgradeFinished)
    {
      CrashReportLogging.NullCheck((object) Game.instance.CurrentManagedClub, "CurrentManagedClub", "SM25-2255");
      Game.instance.CurrentManagedClub.SetUpgradedStadiumValues();
      MessageManager.StadiumExpansionCompletion();
      stadiumScreen.UpdateFinishedStand();
    }
    else
      stadiumScreen.DrawStadiumScreen(true);
    stadiumScreen.ToggleButtonsInteractable(true);
  }

  public void GivePreMatchPlayerBoostReward()
  {
    App.instance.matchdayBoost.AwardPreMatchBoost();
    System.Action matchBoostAdWatched = AdMobController.OnPreMatchBoostAdWatched;
    if (matchBoostAdWatched == null)
      return;
    matchBoostAdWatched();
  }
}
