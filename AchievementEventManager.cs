// Decompiled with JetBrains decompiler
// Type: AchievementEventManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.ManagerCreation;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AchievementEventManager : MonoBehaviour
{
  private int cancelledOpponentId;
  private DateTime cancelledFriendlyDate;

  private void Awake()
  {
    App.OnSaveGameEntered += new Action<string>(this.ValidateAchievements);
    ManagerCreationModal.OnConfirmManager += new System.Action(this.OnConfirmManager);
    EventManager.Instance.Subscribe<OnPreSeasonCompetitionWonEvent>(new Action<OnPreSeasonCompetitionWonEvent>(this.OnPreSeasonCompetitionWon));
    EventManager.Instance.Subscribe<OnPostMatchEvent>(new Action<OnPostMatchEvent>(this.OnPostMatch));
    EventManager.Instance.Subscribe<OnUserClubPromotedEvent>(new Action<OnUserClubPromotedEvent>(this.OnUserClubPromoted));
    EventManager.Instance.Subscribe<OnUserWonLeagueEvent>(new Action<OnUserWonLeagueEvent>(this.OnUserWonLeague));
    EventManager.Instance.Subscribe<OnFacilityUpgradedEvent>(new Action<OnFacilityUpgradedEvent>(this.OnFacilityUpgraded));
    EventManager.Instance.Subscribe<OnSignSponsorEvent>(new Action<OnSignSponsorEvent>(this.OnSignSponsor));
    EventManager.Instance.Subscribe<OnOutgoingLiveBidCompleteEvent>(new Action<OnOutgoingLiveBidCompleteEvent>(this.OnOutgoingTransferBidComplete));
    EventManager.Instance.Subscribe<OnTakeJobEvent>(new Action<OnTakeJobEvent>(this.OnTakeJob));
    EventManager.Instance.Subscribe<OnCreateScoutReportEvent>(new Action<OnCreateScoutReportEvent>(this.OnCreateScoutReport));
    EventManager.Instance.Subscribe<OnCustomFormationSavedEvent>(new Action<OnCustomFormationSavedEvent>(this.OnCustomFormationSaved));
    EventManager.Instance.Subscribe<OnUserManagerRankIncreasedEvent>(new Action<OnUserManagerRankIncreasedEvent>(this.OnUserManagerRankIncreased));
    EventManager.Instance.Subscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
    EventManager.Instance.Subscribe<OnUserSignedPlayerEvent>(new Action<OnUserSignedPlayerEvent>(this.OnUserSignedPlayer));
    EventManager.Instance.Subscribe<OnPlayerAddedToShortlistEvent>(new Action<OnPlayerAddedToShortlistEvent>(this.OnPlayerAddedToShortlist));
    EventManager.Instance.Subscribe<OnStadiumUpgradedEvent>(new Action<OnStadiumUpgradedEvent>(this.OnStadiumUpgraded));
    EventManager.Instance.Subscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnFriendlyArranged));
    EventManager.Instance.Subscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnFriendlyCancelled));
    EventManager.Instance.Subscribe<OnOutgoingLoanBidCompleteEvent>(new Action<OnOutgoingLoanBidCompleteEvent>(this.OnOutgoingLoanBidComplete));
    EventManager.Instance.Subscribe<OnCareerHistoryUpdatedEvent>(new Action<OnCareerHistoryUpdatedEvent>(this.OnCareerHistoryUpdated));
    EventManager.Instance.Subscribe<OnVisitLeagueTableScreenEvent>(new Action<OnVisitLeagueTableScreenEvent>(this.OnVisitLeagueTableScreen));
  }

  private void OnDestroy()
  {
    App.OnSaveGameEntered -= new Action<string>(this.ValidateAchievements);
    ManagerCreationModal.OnConfirmManager -= new System.Action(this.OnConfirmManager);
    EventManager.Instance.Unsubscribe<OnPreSeasonCompetitionWonEvent>(new Action<OnPreSeasonCompetitionWonEvent>(this.OnPreSeasonCompetitionWon));
    EventManager.Instance.Unsubscribe<OnPostMatchEvent>(new Action<OnPostMatchEvent>(this.OnPostMatch));
    EventManager.Instance.Unsubscribe<OnUserClubPromotedEvent>(new Action<OnUserClubPromotedEvent>(this.OnUserClubPromoted));
    EventManager.Instance.Unsubscribe<OnUserWonLeagueEvent>(new Action<OnUserWonLeagueEvent>(this.OnUserWonLeague));
    EventManager.Instance.Unsubscribe<OnFacilityUpgradedEvent>(new Action<OnFacilityUpgradedEvent>(this.OnFacilityUpgraded));
    EventManager.Instance.Unsubscribe<OnSignSponsorEvent>(new Action<OnSignSponsorEvent>(this.OnSignSponsor));
    EventManager.Instance.Unsubscribe<OnOutgoingLiveBidCompleteEvent>(new Action<OnOutgoingLiveBidCompleteEvent>(this.OnOutgoingTransferBidComplete));
    EventManager.Instance.Unsubscribe<OnTakeJobEvent>(new Action<OnTakeJobEvent>(this.OnTakeJob));
    EventManager.Instance.Unsubscribe<OnCreateScoutReportEvent>(new Action<OnCreateScoutReportEvent>(this.OnCreateScoutReport));
    EventManager.Instance.Unsubscribe<OnCustomFormationSavedEvent>(new Action<OnCustomFormationSavedEvent>(this.OnCustomFormationSaved));
    EventManager.Instance.Unsubscribe<OnUserManagerRankIncreasedEvent>(new Action<OnUserManagerRankIncreasedEvent>(this.OnUserManagerRankIncreased));
    EventManager.Instance.Unsubscribe<OnSignYouthPlayerEvent>(new Action<OnSignYouthPlayerEvent>(this.OnSignYouthPlayer));
    EventManager.Instance.Unsubscribe<OnUserSignedPlayerEvent>(new Action<OnUserSignedPlayerEvent>(this.OnUserSignedPlayer));
    EventManager.Instance.Unsubscribe<OnPlayerAddedToShortlistEvent>(new Action<OnPlayerAddedToShortlistEvent>(this.OnPlayerAddedToShortlist));
    EventManager.Instance.Unsubscribe<OnStadiumUpgradedEvent>(new Action<OnStadiumUpgradedEvent>(this.OnStadiumUpgraded));
    EventManager.Instance.Unsubscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnFriendlyArranged));
    EventManager.Instance.Unsubscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnFriendlyCancelled));
    EventManager.Instance.Unsubscribe<OnOutgoingLoanBidCompleteEvent>(new Action<OnOutgoingLoanBidCompleteEvent>(this.OnOutgoingLoanBidComplete));
    EventManager.Instance.Unsubscribe<OnCareerHistoryUpdatedEvent>(new Action<OnCareerHistoryUpdatedEvent>(this.OnCareerHistoryUpdated));
    EventManager.Instance.Unsubscribe<OnVisitLeagueTableScreenEvent>(new Action<OnVisitLeagueTableScreenEvent>(this.OnVisitLeagueTableScreen));
  }

  private void ValidateAchievements(string saveUID)
  {
    if (CustomerDataController.Instance.ManagerProfile.CurManagerBadge != ManagerBadge.Legend)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.AchieveLegendRank));
  }

  private void OnVisitLeagueTableScreen(OnVisitLeagueTableScreenEvent eventArgs)
  {
    ChosenLeague chosenLeague = eventArgs.LeagueData.GetChosenLeague();
    LeagueTableItem leagueTableItem1 = chosenLeague.LeagueTable.LeagueTableItems[0];
    LeagueTableItem leagueTableItem2 = chosenLeague.LeagueTable.LeagueTableItems[1];
    if ((int) leagueTableItem1.ClubId != (int) Game.instance.CurrentManagedClubId || leagueTableItem1.Points - leagueTableItem2.Points < 6)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.LeagueTable6PointLead));
  }

  private void OnCareerHistoryUpdated(OnCareerHistoryUpdatedEvent eventArgs)
  {
    if (eventArgs.CurrentSeasonHistory.GamesPlayed < (byte) 10 || (double) eventArgs.CurrentSeasonHistory.WinPercentage < 90.0)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinPercentage90));
  }

  private void OnOutgoingLoanBidComplete(OnOutgoingLoanBidCompleteEvent eventArgs)
  {
    if ((int) eventArgs.LoanBid.ClubBidToId != (int) Game.instance.CurrentManagedClubId)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.LoanOutPlayer));
  }

  private void OnFriendlyArranged(OnFriendlyArrangedEvent eventArgs)
  {
    if ((int) eventArgs.Fixture.OpponentId(Game.GetCurrentUserClubID()) == this.cancelledOpponentId || !(eventArgs.Fixture.Time.Date == this.cancelledFriendlyDate.Date))
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.CancelArrangeFriendly));
  }

  private void OnFriendlyCancelled(OnFriendlyCancelledEvent eventArgs)
  {
    this.cancelledOpponentId = (int) eventArgs.Fixture.OpponentId(Game.GetCurrentUserClubID());
    this.cancelledFriendlyDate = eventArgs.Fixture.Time.Date;
  }

  private void OnStadiumUpgraded(OnStadiumUpgradedEvent eventArgs)
  {
    for (int index = 0; index < Game.instance.CurrentFacilities.StadiumPieces.Length; ++index)
    {
      if (Game.instance.CurrentFacilities.StadiumPieces[index].pieceLevel < 6)
        return;
    }
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.StadiumPiecesLevel6));
  }

  private void OnPlayerAddedToShortlist(OnPlayerAddedToShortlistEvent eventArgs)
  {
    if (Game.instance.CurrentManagedClub.PlayerShortlist.Count < 10)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.TenPlayersShortList));
  }

  private void OnUserSignedPlayer(OnUserSignedPlayerEvent eventArgs)
  {
    if (Helpers.GetPercentageOf(Game.instance.CurrentManagedClub.Balance, (double) eventArgs.TransferPlayer.Amount) < 50.0)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.SignExpensivePlayer));
  }

  private void OnSignYouthPlayer(OnSignYouthPlayerEvent eventArgs)
  {
    if (Game.instance.g_youthManager.SignedYouthPlayers.Count < 3)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.Sign3YouthPlayers));
  }

  private void OnUserManagerRankIncreased(OnUserManagerRankIncreasedEvent eventArgs)
  {
    if (eventArgs.NewRank < ManagerBadge.Legend)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.AchieveLegendRank));
  }

  private void OnCustomFormationSaved(OnCustomFormationSavedEvent eventArgs)
  {
    if (Game.instance.ManagedClubProfile.CustomFormations.Count < 3)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.Save3Formations));
  }

  private void OnCreateScoutReport(OnCreateScoutReportEvent eventArgs)
  {
    List<CountryAssociationID> countryAssociationIdList = new List<CountryAssociationID>();
    List<ScoutSearch> gScoutingSearch = Game.instance.g_scoutManager.g_ScoutingSearch;
    for (int index1 = 0; index1 < gScoutingSearch.Count; ++index1)
    {
      ScoutSearch scoutSearch = gScoutingSearch[index1];
      for (int index2 = 0; index2 < scoutSearch.countries.Count; ++index2)
      {
        CountryAssociationID country = scoutSearch.countries[index2];
        if (!countryAssociationIdList.Contains(country))
          countryAssociationIdList.Add(country);
      }
    }
    if (countryAssociationIdList.Count < 3)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.ThreeActiveScouts));
  }

  private void OnTakeJob(OnTakeJobEvent eventArgs)
  {
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.TakeoverClub));
  }

  private void OnOutgoingTransferBidComplete(OnOutgoingLiveBidCompleteEvent eventArgs)
  {
    if (!eventArgs.UserWonBid || !eventArgs.WasLastRound)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinTransferLastRound));
  }

  private void OnFacilityUpgraded(OnFacilityUpgradedEvent eventArgs)
  {
    foreach (KeyValuePair<Facility, int> facilityLevel in Game.instance.CurrentFacilities.FacilityLevels)
    {
      if (facilityLevel.Value < 8)
        return;
    }
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.AllFacilitiesLevel8));
  }

  private void OnSignSponsor(OnSignSponsorEvent eventArgs)
  {
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.SignSponsor));
  }

  private void OnConfirmManager()
  {
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.ConfirmManagerCreation));
  }

  private void OnUserClubPromoted(OnUserClubPromotedEvent eventArgs)
  {
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.LeaguePromotion));
  }

  private void OnUserWonLeague(OnUserWonLeagueEvent eventArgs)
  {
    if (eventArgs.LeagueDataId != eLeagueDataId.USA_MLS)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinMLS));
  }

  private void OnPreSeasonCompetitionWon(OnPreSeasonCompetitionWonEvent eventArgs)
  {
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinPreSeasonComp));
  }

  private void OnPostMatch(OnPostMatchEvent eventArgs)
  {
    Fixture fixture = eventArgs.Fixture;
    short userTeamId = Game.instance.GetUserTeamId(fixture);
    Fixture.FixtureResult fixtureResultForTeam = fixture.GetFixtureResultForTeam(userTeamId);
    if (fixture.IsClubMode)
    {
      Club currentUserClubData = Game.CurrentUserClubData;
      Club club = Game.clubData(fixture.OpponentId(currentUserClubData.ID));
      if (fixtureResultForTeam == Fixture.FixtureResult.Win)
      {
        if (currentUserClubData.Top15AverageDisplayRating() + 10 <= club.Top15AverageDisplayRating())
          EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.BeatBetterTeam));
        int goalsForClub1 = fixture.GetGoalsForClub(currentUserClubData.ID);
        int goalsForClub2 = fixture.GetGoalsForClub(club.ID);
        int num1 = goalsForClub2;
        int num2 = goalsForClub1 - num1;
        if (goalsForClub2 == 0)
          EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.CleanSheet));
        if (fixture.IsCompetitiveFixture)
        {
          EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinFirstMatch));
          if (num2 >= 3)
            EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.Win3GoalDiff));
        }
      }
    }
    if (!fixture.IsInternationalMode || fixtureResultForTeam != Fixture.FixtureResult.Win || !fixture.IsCompetitiveFixture)
      return;
    EventManager.Instance.Trigger<OnUnlockAchievementEvent>(new OnUnlockAchievementEvent(AchievementId.WinIntMatch));
  }
}
