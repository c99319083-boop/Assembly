// Decompiled with JetBrains decompiler
// Type: AssistantManager_TeamAnalysis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AssistantManager_TeamAnalysis
{
  public const float advantageRatingsMin = 15f;
  public const float evenRatingsMax = 5f;
  public const float evenRatingsMin = -5f;
  public const float disadvantageMin = -15f;
  private bool gotMatchType;
  private MatchType type;
  private int myScore;
  private int opponentScore;
  private int avgRating;
  private int opponentAvgRating;
  private float averagePerformanceRating;
  private float averageOpponentPerformanceRating;
  private bool gotRatingsData;
  private bool givenEarlyGameMessage;
  private int lowShotsLimit = 10;

  public void PerformPreMatchAnalysis()
  {
    this.GetMatchType();
    this.GetRatingsData();
    this.CheckForEarlyGameTalk();
    this.CheckForCompoMessage();
  }

  public void PerformMatchAnalysis()
  {
    this.GetMatchScore();
    this.CheckForGoalsInfo();
    this.CheckForEnoughShots();
  }

  private void GetMatchType()
  {
    if (this.gotMatchType)
      return;
    this.type = MatchdayData.matchFixture.competitionType != 5 ? (!MatchdayData.matchFixture.finalCompetitionFixture ? MatchType.Cup : MatchType.Final) : MatchType.Freindly;
    this.gotMatchType = true;
  }

  private void GetMatchScore()
  {
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      this.myScore = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      this.opponentScore = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      this.myScore = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      this.opponentScore = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
  }

  private void GetRatingsData()
  {
    if (this.gotRatingsData)
      return;
    this.gotRatingsData = true;
    int num1 = 0;
    for (int index = 0; index < TacticsController.Instance.MatchPlayerStats.Length; ++index)
    {
      if (TacticsController.Instance.MatchPlayerStats[index] != null && (double) TacticsController.Instance.MatchPlayerStats[index].performance >= 0.0)
      {
        this.averagePerformanceRating += TacticsController.Instance.MatchPlayerStats[index].performance;
        ++num1;
      }
    }
    this.averagePerformanceRating /= (float) num1;
    int num2 = 0;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (player.Value != null)
      {
        this.avgRating += Game.playerData(player.Value.attributes.id).DisplayRating;
        ++num2;
      }
    }
    this.avgRating /= num2;
    int num3 = 0;
    TacticsScreen.Instance.gameObject.SetActive(true);
    OverviewTabSelection.Instance.FirstTacticsClick();
    SeController.instance.InitOppositionTactics();
    TacticsOpposition.Instance.CalculateIfPlayersOnLeft();
    TacticsScreen.Instance.gameObject.SetActive(false);
    for (int index = 0; index < TacticsOpposition.Instance.OppTeamStats.playerStats.Length; ++index)
    {
      if (TacticsOpposition.Instance.OppTeamStats.playerStats[index] != null && (double) TacticsOpposition.Instance.OppTeamStats.playerStats[index].performance >= 0.0)
      {
        this.averageOpponentPerformanceRating += TacticsOpposition.Instance.OppTeamStats.playerStats[index].performance;
        ++num3;
      }
    }
    this.averageOpponentPerformanceRating /= (float) num3;
    int num4 = 0;
    TeamID key = TeamID.AWAY;
    if (SeController.instance.match.managedTeam == TeamID.AWAY)
      key = TeamID.HOME;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[key].players)
    {
      if (player.Value != null)
      {
        this.opponentAvgRating += Game.playerData(player.Value.attributes.id).DisplayRating;
        ++num4;
      }
    }
    this.opponentAvgRating /= num4;
  }

  private void CheckForEarlyGameTalk()
  {
    if (this.givenEarlyGameMessage)
      return;
    this.givenEarlyGameMessage = true;
    AssManTeam.Mood m = AssManTeam.Mood.Neutral;
    int ratingsGap = this.avgRating - this.opponentAvgRating;
    if ((double) ratingsGap <= -5.0 || (double) ratingsGap >= 5.0)
    {
      if (ratingsGap > 0)
      {
        if ((double) ratingsGap >= 15.0)
          m = AssManTeam.Mood.Happy;
      }
      else if (ratingsGap < 0 && (double) ratingsGap <= -15.0)
        m = AssManTeam.Mood.Angry;
    }
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(200, AssistantManager.Instance.GetTime(), AssistantManagerText.GetStringForRatingsComparison(ratingsGap), ShoutContent.RatingComparison, m));
  }

  private void CheckForCompoMessage()
  {
    if (AssistantManager.Instance.HasShoutTypeBeenGiven(ShoutContent.FixtureInfo))
      return;
    MatchdayFixture matchFixture = MatchdayData.matchFixture;
    if (matchFixture.competitionName != "Friendly" && this.type != MatchType.Final)
      return;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(199, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFixtureText(matchFixture.competitionName == "Friendly", this.type == MatchType.Final, matchFixture.competitionName), ShoutContent.FixtureInfo, AssManTeam.Mood.Neutral));
  }

  private void CheckForGoalsInfo()
  {
    AssManTeam.Mood m = AssManTeam.Mood.Neutral;
    if (this.myScore > this.opponentScore)
      m = AssManTeam.Mood.Happy;
    else if (this.myScore < this.opponentScore)
      m = AssManTeam.Mood.Angry;
    if ((double) AssistantManager.Instance.GetTime() <= (double) this.halfTime())
      return;
    if ((double) AssistantManager.Instance.GetTime() > (double) this.lastQuarter())
    {
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(100, AssistantManager.Instance.GetTime(), AssistantManagerText.GetNearEndScoreText(this.myScore, this.opponentScore), ShoutContent.ScoreThreeQuarter, m));
    }
    else
    {
      if (!(AssistantManagerText.GetPerformanceReviewString((float) (this.avgRating - this.opponentAvgRating), this.myScore, this.opponentScore) != ""))
        return;
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(101, AssistantManager.Instance.GetTime(), AssistantManagerText.GetHalfTimeScoreText(this.myScore, this.opponentScore), ShoutContent.PerformanceCheck, m));
    }
  }

  private void CheckForEnoughShots()
  {
    if (TacticsController.Instance.MatchTactics.inst.attforwards.value != (byte) 3)
      return;
    int num = MatchEventManager.Instance.GetCombinedTotalForEvent(MatchEventType.Shot, SeController.instance.match.managedTeam) + MatchEventManager.Instance.GetCombinedTotalForEvent(MatchEventType.Shot, SeController.instance.match.managedTeam);
    if (AssistantManager.Instance.IsFirstHalf || num >= this.lowShotsLimit)
      return;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(19, SeController.instance.match.time, AssistantManagerText.GetLowShotsText(), ShoutContent.NumberOfShots, AssManTeam.Mood.Angry));
  }

  private int halfTime() => 2700;

  private int lastQuarter() => Mathf.RoundToInt(67.5f) * 60;
}
