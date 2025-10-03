// Decompiled with JetBrains decompiler
// Type: MLSMessages
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class MLSMessages
{
  private bool isManagedClubFirstSeed;
  private bool isManagedClubQualifiedForFinal;
  private List<int> topSevenEasternConferenceTeamsIDs;
  private List<int> topSevenWesternConferenceTeamsIDs;

  public MLSMessages()
  {
    this.isManagedClubFirstSeed = false;
    this.isManagedClubQualifiedForFinal = false;
    this.topSevenEasternConferenceTeamsIDs = new List<int>();
    this.topSevenWesternConferenceTeamsIDs = new List<int>();
  }

  private void SetSeedDataFromMLS()
  {
    this.topSevenEasternConferenceTeamsIDs = MLSPlayoffs.Instance.GetListOfTeamsFromConferenceRanking(LeagueConference.Eastern, 7);
    this.topSevenWesternConferenceTeamsIDs = MLSPlayoffs.Instance.GetListOfTeamsFromConferenceRanking(LeagueConference.Western, 7);
    if (this.topSevenEasternConferenceTeamsIDs[0] != (int) Game.instance.CurrentManagedClubId && this.topSevenWesternConferenceTeamsIDs[0] != (int) Game.instance.CurrentManagedClubId)
      return;
    this.isManagedClubFirstSeed = true;
  }

  public void MLSBeginsMessage()
  {
    this.isManagedClubFirstSeed = false;
    this.isManagedClubQualifiedForFinal = false;
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    if (MLSPlayoffs.Instance.clubsInPlayoffsList.Contains(currentManagedClubId))
      this.MLSQualifiedMessages(currentManagedClubId);
    else
      MessageManager.PlayoffsFailedToQualify();
  }

  private void MLSQualifiedMessages(int managedClubID)
  {
    if (this.topSevenEasternConferenceTeamsIDs.Count == 0 || this.topSevenWesternConferenceTeamsIDs.Count == 0)
      this.SetSeedDataFromMLS();
    int seedNumber = Game.clubData((short) managedClubID).Conference == LeagueConference.Eastern ? this.topSevenEasternConferenceTeamsIDs.IndexOf(managedClubID) + 1 : this.topSevenWesternConferenceTeamsIDs.IndexOf(managedClubID) + 1;
    if (seedNumber == 1)
    {
      this.isManagedClubFirstSeed = true;
      MessageManager.QualifiedForPlayoffAsFirstSeed(seedNumber);
    }
    else
      MessageManager.QualifiedForPlayoff(seedNumber);
  }

  public void MLSNextRoundMessage(Fixture fixture)
  {
    int currentManagedClubId = (int) Game.instance.CurrentManagedClubId;
    if (!fixture.IsForClub(currentManagedClubId))
      return;
    if (MLSPlayoffs.Instance.clubsInPlayoffsList.Contains(currentManagedClubId))
      this.RoundProgressedMessage(fixture);
    else
      this.DisqualifiedMessage((int) fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? fixture.AwayTeamID : fixture.HomeTeamID, fixture);
  }

  public void FirstRoundEndedMessage()
  {
    if (this.topSevenEasternConferenceTeamsIDs.Count == 0 || this.topSevenWesternConferenceTeamsIDs.Count == 0)
      this.SetSeedDataFromMLS();
    if (!this.isManagedClubFirstSeed)
      return;
    this.FirstSeedReEntersCompetition();
  }

  private void FirstSeedReEntersCompetition() => MessageManager.PlayoffsRoundCompleteBye();

  private void RoundProgressedMessage(Fixture fixture)
  {
    MessageManager.PlayoffsRoundCompleteWin(fixture);
  }

  private void DisqualifiedMessage(short opponentClubID, Fixture fixture)
  {
    MessageManager.PlayoffsRoundCompleteLost(opponentClubID, fixture);
  }

  public void FinalQualificationMessage(Fixture fixture, DateTime finalsDate, int prizeMoney)
  {
    if (!MLSPlayoffs.Instance.clubsInPlayoffsList.Contains((int) Game.instance.CurrentManagedClubId) || !fixture.IsForSpecificTeam(Game.instance.CurrentManagedClubId))
      return;
    this.isManagedClubQualifiedForFinal = true;
    MessageManager.PlayoffsRound3Won(fixture, finalsDate, prizeMoney);
  }

  public void FinalFinishedMessage(Fixture finalFixture, int finalRewardMoney)
  {
    if (this.isManagedClubQualifiedForFinal)
    {
      if (finalFixture.GetFixtureResultForTeam(Game.instance.CurrentManagedClubId) != Fixture.FixtureResult.Win)
        return;
      if ((int) finalFixture.HomeTeamID != (int) Game.instance.CurrentManagedClubId)
      {
        int homeTeamId = (int) finalFixture.HomeTeamID;
      }
      else
      {
        int awayTeamId = (int) finalFixture.AwayTeamID;
      }
      this.MLSWinnerMessage(finalFixture, finalRewardMoney);
    }
    else
    {
      int num = finalFixture.IsHomeAggregateScoreSecondLegWinner() ? 1 : 0;
      if (num == 0)
      {
        int awayTeamId1 = (int) finalFixture.AwayTeamID;
      }
      else
      {
        int homeTeamId1 = (int) finalFixture.HomeTeamID;
      }
      if (num == 0)
      {
        int homeTeamId2 = (int) finalFixture.HomeTeamID;
      }
      else
      {
        int awayTeamId2 = (int) finalFixture.AwayTeamID;
      }
      this.FinalResultNotPlayed(finalFixture);
    }
  }

  private void FinalResultNotPlayed(Fixture fixture)
  {
    MessageManager.PlayoffsFinalNotInvolved(fixture);
  }

  private void MLSWinnerMessage(Fixture fixture, int rewardMoney)
  {
    MessageManager.PlayoffsFinalWon(fixture, rewardMoney);
  }
}
