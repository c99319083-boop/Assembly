// Decompiled with JetBrains decompiler
// Type: AssistantManager_PlayerComparison
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class AssistantManager_PlayerComparison
{
  private const float goodShotAccuracy = 60f;
  private const float poorShotAccuracy = 20f;
  private const float poorPossessionFloor = 20f;
  private float TimeLimitForAttackAnalysis = 2400f;
  private float TimeLimitForDefenderAnalysis = 2400f;
  private int LastAttackerAnalysisScore;
  private int lastDefenceAnalysisScore;
  private int lastMidfieldAnalysisScore;
  public static string showMeKey = "assistantmanager-showme";

  public void PerformPreMatchAnalysis()
  {
    this.PerformSegmentCheck();
    this.PerformPositionComparison(SeController.instance.match.managedTeam);
  }

  public void PerformMatchAnalysis()
  {
    this.PerformAttackAnalysis(SeController.instance.match.managedTeam);
    this.PerformDefenceAnalysis(SeController.instance.match.managedTeam);
    this.PerformMidfieldAnalysis(SeController.instance.match.managedTeam);
  }

  private void PerformSegmentCheck()
  {
    SeController.instance.InitOppositionTactics();
    TacticsOpposition.Instance.CalculateIfPlayersOnLeft();
    int num1 = 0;
    float num2 = 0.0f;
    TeamID key = TeamID.HOME;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
      key = TeamID.AWAY;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[key].players)
    {
      if (this.IsOnFlank((int) player.Value.currentTacticalPos) && TacticsOpposition.Instance.IsPlayerOnLeftWing(player.Value.attributes.id))
      {
        ++num1;
        num2 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
      }
    }
    float num3 = num2 / (float) num1;
    int num4 = 0;
    float num5 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (TacticsController.Instance != null)
      {
        int currentTacticalPos = (int) player.Value.currentTacticalPos;
        if (player.Value != null && player.Value.attributes != null && !((UnityEngine.Object) TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id) == (UnityEngine.Object) null))
        {
          int getGridSection = (int) TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id).GetGridSection;
          if (this.IsOnFlank((int) player.Value.currentTacticalPos) && (UnityEngine.Object) TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id) != (UnityEngine.Object) null && TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id).GetGridSection == TacticsGridSpace.GridSection.Right)
          {
            ++num4;
            num5 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
          }
        }
      }
    }
    float num6 = num5 / (float) num4;
    int num7 = 0;
    float num8 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (TacticsController.Instance != null && player.Value != null && player.Value.attributes != null && !((UnityEngine.Object) TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id) == (UnityEngine.Object) null) && this.IsOnFlank((int) player.Value.currentTacticalPos) && TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id).GetGridSection == TacticsGridSpace.GridSection.Left)
      {
        ++num7;
        num8 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
      }
    }
    float num9 = num8 / (float) num7;
    int num10 = 0;
    float num11 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[key].players)
    {
      if (this.IsOnFlank((int) player.Value.currentTacticalPos) && !TacticsOpposition.Instance.IsPlayerOnLeftWing(player.Value.attributes.id))
      {
        ++num10;
        num11 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
      }
    }
    float num12 = num11 / (float) num10;
    int num13 = 0;
    float num14 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[key].players)
    {
      if (this.IsCenter((int) player.Value.currentTacticalPos))
      {
        ++num13;
        num14 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
      }
    }
    float num15 = num14 / (float) num13;
    int num16 = 0;
    float num17 = 0.0f;
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[SeController.instance.match.managedTeam].players)
    {
      if (TacticsController.Instance != null && player.Value != null && player.Value.attributes != null && !((UnityEngine.Object) TacticsController.Instance.GetTacticsPlayerByID(player.Value.attributes.id) == (UnityEngine.Object) null) && this.IsCenter((int) player.Value.currentTacticalPos))
      {
        ++num16;
        num17 += (float) Game.playerData(player.Value.attributes.id).DisplayRating;
      }
    }
    float num18 = num17 / (float) num16;
    bool flag1 = (double) num6 > (double) num3 && num4 >= num1;
    bool flag2 = (double) num6 < (double) num3 && num4 <= num1;
    bool flag3 = (double) num9 > (double) num12 && num7 >= num10;
    bool flag4 = (double) num9 < (double) num12 && num7 <= num10;
    bool flag5 = (double) num18 > (double) num15 && num16 >= num13;
    bool flag6 = (double) num18 < (double) num15 && num16 <= num13;
    if (flag3 & flag1)
    {
      if ((double) num9 > (double) num6)
        flag1 = false;
      else
        flag3 = false;
    }
    if (flag2 & flag2)
    {
      if ((double) num3 > (double) num12)
        flag2 = false;
      else
        flag4 = false;
    }
    if (flag5)
    {
      if (flag3)
      {
        if ((double) num18 > (double) num9)
          flag3 = false;
        else
          flag5 = false;
      }
      else if (flag1)
      {
        if ((double) num18 > (double) num6)
          flag1 = false;
        else
          flag5 = false;
      }
    }
    if (flag6)
    {
      if (flag4)
      {
        if ((double) num3 < (double) num15)
          flag4 = false;
        else
          flag6 = false;
      }
      else if (flag2)
      {
        if ((double) num12 < (double) num15)
          flag2 = false;
        else
          flag6 = false;
      }
    }
    if (flag1)
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(3, true), ShoutContent.Area, AssManTeam.Mood.Advice));
    if (flag3)
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(1, true), ShoutContent.Area, AssManTeam.Mood.Advice));
    if (flag4)
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(1, false), ShoutContent.Area, AssManTeam.Mood.Advice));
    if (flag2)
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(3, false), ShoutContent.Area, AssManTeam.Mood.Advice));
    if (flag5)
      AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(2, true), ShoutContent.Area, AssManTeam.Mood.Advice));
    if (!flag6)
      return;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(15, AssistantManager.Instance.GetTime(), AssistantManagerText.GetFlankComparisonText(2, false), ShoutContent.Area, AssManTeam.Mood.Advice));
  }

  private void PerformAttackAnalysis(TeamID attackersToAnalyse)
  {
    if (AssistantManager.Instance.WasShoutSameAsLast(ShoutContent.AttackerAnalysis))
      return;
    TeamID teamId = TeamID.HOME;
    if (attackersToAnalyse == TeamID.HOME)
      teamId = TeamID.AWAY;
    List<int> values = new List<int>();
    int attackerScore = 0;
    float[] possessionTime1 = MatchEventManager.Instance.GetPossessionTime(teamId);
    float[] possessionTime2 = MatchEventManager.Instance.GetPossessionTime(attackersToAnalyse);
    float num1;
    float num2;
    if (teamId == TeamID.HOME)
    {
      num1 = possessionTime1[0];
      num2 = possessionTime2[2];
    }
    else
    {
      num1 = possessionTime1[2];
      num2 = possessionTime2[0];
    }
    if ((double) num2 <= 20.0)
    {
      --attackerScore;
      values.Add(-1);
    }
    else if ((double) num1 < 50.0)
    {
      ++attackerScore;
      values.Add(1);
    }
    else
      values.Add(0);
    List<int> attackers = new List<int>();
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[attackersToAnalyse].players)
    {
      if (this.IsAttacker((int) player.Value.currentTacticalPos))
        attackers.Add(player.Key);
    }
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[teamId].players)
    {
      if (this.IsDefender((int) player.Value.currentTacticalPos))
        intList.Add(player.Key);
    }
    if (!MemoryOptions.GetMemoryOptionEnabled(MemoryOption.Type.DISABLE_STATS))
    {
      int num3 = 0;
      int num4 = 0;
      TeamEventData eventData = MatchEventManager.Instance.GetEventData(attackersToAnalyse);
      for (int index = 0; index < attackers.Count; ++index)
      {
        try
        {
          num3 += eventData.GetShotsOnTarget(attackers[index]) + eventData.GetGoalsScored(attackers[index]);
          num4 += eventData.GetShotsOnTarget(attackers[index]) + eventData.GetShotsOffTarget(attackers[index]) + eventData.GetShotsBlocked(attackers[index]) + eventData.GetGoalsScored(attackers[index]);
        }
        catch
        {
        }
      }
      int num5 = 0;
      int num6 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Shot)
        {
          ShotEvent allEvent = (ShotEvent) MatchEventManager.Instance.AllEvents[index];
          if (allEvent.Team == attackersToAnalyse && attackers.Contains(allEvent.PlayerOnBall))
          {
            if (allEvent.ShotOnTarget)
              ++num5;
            ++num6;
          }
        }
      }
      float num7 = (float) ((double) num3 / (double) num4 * 100.0);
      if (num4 > 5)
      {
        if ((double) num7 > 60.0)
        {
          ++attackerScore;
          values.Add(1);
        }
        else if ((double) num7 < 20.0)
        {
          --attackerScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
      int num8 = 0;
      int num9 = 0;
      int num10 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].Team == attackersToAnalyse)
        {
          if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Pass)
          {
            PassEvent allEvent = (PassEvent) MatchEventManager.Instance.AllEvents[index];
            if (this.IsTargetByGoal(teamId, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.PositionPassedFrom)) && this.IsTargetByGoal(teamId, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.BallPosition)) && attackers.Contains(allEvent.PassedBall))
            {
              ++num8;
              ++num9;
            }
          }
          else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Cross)
          {
            ++num8;
            ++num9;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Intercept)
        {
          InterceptedPassEvent allEvent = (InterceptedPassEvent) MatchEventManager.Instance.AllEvents[index];
          if (attackers.Contains(allEvent.PlayerIntercepted) && this.IsTargetByGoal(teamId, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.PositionPassedFrom)) && this.IsTargetByGoal(teamId, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.BallPosition)))
          {
            ++num10;
            ++num9;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Tackle)
        {
          TackleEvent allEvent = (TackleEvent) MatchEventManager.Instance.AllEvents[index];
          if (this.IsTargetByGoal(teamId, allEvent.GetCorrectPosition(allEvent.BallPosition)) && attackers.Contains(allEvent.GetPlayerTackled))
          {
            ++num10;
            ++num9;
          }
        }
      }
      if (num9 > 0)
      {
        float num11 = (float) ((double) num8 / (double) num9 * 100.0);
        if ((double) num11 > 90.0)
        {
          attackerScore += 2;
          values.Add(2);
        }
        else if ((double) num11 > 70.0)
        {
          ++attackerScore;
          values.Add(1);
        }
        else if ((double) num11 < 40.0)
        {
          --attackerScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
    }
    else
    {
      values.Add(0);
      values.Add(0);
    }
    int score1;
    int score2;
    if (teamId == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    if (score2 > score1)
    {
      ++attackerScore;
      values.Add(1);
    }
    else if (score2 < score1)
    {
      --attackerScore;
      values.Add(-1);
    }
    else
      values.Add(0);
    string str = "";
    for (int index = 0; index < values.Count; ++index)
      str = $"{str}{values[index].ToString()}|";
    if (attackerScore < 0 && AssistantManager.Instance.IsPlayerWinning())
      return;
    if (this.LastAttackerAnalysisScore < 0)
    {
      if (attackerScore < this.LastAttackerAnalysisScore || attackerScore > 0)
        AssistantManager.Instance.RemoveShoutBlock(ShoutContent.AttackerAnalysis);
    }
    else if (this.LastAttackerAnalysisScore > 0 && (attackerScore < 0 || attackerScore > this.LastAttackerAnalysisScore))
      AssistantManager.Instance.RemoveShoutBlock(ShoutContent.AttackerAnalysis);
    AssManTeam.Mood m = attackerScore >= 0 ? (attackerScore <= 0 ? AssManTeam.Mood.Neutral : AssManTeam.Mood.Happy) : AssManTeam.Mood.Angry;
    float time = SeController.instance.time;
    this.LastAttackerAnalysisScore = attackerScore;
    AssistantManagerAction_Warning toAdd = new AssistantManagerAction_Warning(111, time, AssistantManagerText.GetAttackText(values, score2, score1, attackerScore), ShoutContent.AttackerAnalysis, m);
    MatchEventManager.Instance.CachePossessionAtPoint(Mathf.RoundToInt(time));
    int poorPerformance = this.GetAreaDoingPoorly(values);
    if (attackerScore < 0 && poorPerformance >= 0 && poorPerformance < 2)
    {
      System.Action toPerform = (System.Action) (() => this.ShowAttackDisplayIssues(poorPerformance, attackers, attackersToAnalyse, time));
      toAdd.SetPrimaryAction(MatchdayData.instance.GetTranslation.Execute(AssistantManager_PlayerComparison.showMeKey), toPerform);
    }
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) toAdd);
  }

  private bool IsTargetByGoal(TeamID team, Vector3 position)
  {
    switch (team)
    {
      case TeamID.HOME:
        if ((double) position.x < 0.0)
          return true;
        break;
      case TeamID.AWAY:
        if ((double) position.x > 0.0)
          return true;
        break;
    }
    return false;
  }

  private void PerformDefenceAnalysis(TeamID defendersToAnalyse)
  {
    if (AssistantManager.Instance.WasShoutSameAsLast(ShoutContent.DefenderAnalysis))
      return;
    TeamID teamId = TeamID.HOME;
    if (defendersToAnalyse == TeamID.HOME)
      teamId = TeamID.AWAY;
    List<int> values = new List<int>();
    int defenceScore = 0;
    float[] possessionTime1 = MatchEventManager.Instance.GetPossessionTime(teamId);
    float[] possessionTime2 = MatchEventManager.Instance.GetPossessionTime(defendersToAnalyse);
    float num1;
    float num2;
    if (teamId == TeamID.HOME)
    {
      num1 = possessionTime1[2];
      num2 = possessionTime2[0];
    }
    else
    {
      num1 = possessionTime1[0];
      num2 = possessionTime2[2];
    }
    if ((double) num1 <= 20.0)
    {
      ++defenceScore;
      values.Add(1);
    }
    else if ((double) num2 <= 20.0)
    {
      --defenceScore;
      values.Add(-1);
    }
    else
      values.Add(0);
    List<int> attackers = new List<int>();
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[teamId].players)
    {
      if (this.IsAttacker((int) player.Value.currentTacticalPos) || this.IsMidfield((int) player.Value.currentTacticalPos))
        attackers.Add(player.Key);
    }
    List<int> intList = new List<int>();
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[defendersToAnalyse].players)
    {
      if (this.IsDefender((int) player.Value.currentTacticalPos))
        intList.Add(player.Key);
    }
    if (!MemoryOptions.GetMemoryOptionEnabled(MemoryOption.Type.DISABLE_STATS))
    {
      int num3 = 0;
      int num4 = 0;
      TeamEventData eventData = MatchEventManager.Instance.GetEventData(teamId);
      for (int index = 0; index < attackers.Count; ++index)
      {
        try
        {
          num3 += eventData.GetShotsOnTarget(attackers[index]) + eventData.GetGoalsScored(attackers[index]);
          num4 += eventData.GetShotsOnTarget(attackers[index]) + eventData.GetShotsOffTarget(attackers[index]) + eventData.GetShotsBlocked(attackers[index]) + eventData.GetGoalsScored(attackers[index]);
        }
        catch
        {
        }
      }
      int num5 = 0;
      int num6 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Shot)
        {
          ShotEvent allEvent = (ShotEvent) MatchEventManager.Instance.AllEvents[index];
          if (allEvent.Team == teamId && attackers.Contains(allEvent.PlayerOnBall))
          {
            if (allEvent.ShotOnTarget)
              ++num5;
            ++num6;
          }
        }
      }
      if (num4 > 5)
      {
        float num7 = (float) ((double) num3 / (double) num4 * 100.0);
        if ((double) num7 > 60.0)
        {
          --defenceScore;
          values.Add(-1);
        }
        else if ((double) num7 < 20.0)
        {
          ++defenceScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
      int num8 = 0;
      int num9 = 0;
      int num10 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].Team == teamId)
        {
          if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Pass)
          {
            PassEvent allEvent = (PassEvent) MatchEventManager.Instance.AllEvents[index];
            if (this.IsTargetByGoal(defendersToAnalyse, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.PositionPassedFrom)) && this.IsTargetByGoal(defendersToAnalyse, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.BallPosition)) && attackers.Contains(allEvent.PassedBall))
            {
              ++num10;
              ++num9;
            }
          }
          else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Cross)
          {
            ++num10;
            ++num9;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Intercept)
        {
          InterceptedPassEvent allEvent = (InterceptedPassEvent) MatchEventManager.Instance.AllEvents[index];
          if (attackers.Contains(allEvent.PlayerIntercepted) && intList.Contains(allEvent.PlayerOnBall) && this.IsTargetByGoal(defendersToAnalyse, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.PositionPassedFrom)) && this.IsTargetByGoal(defendersToAnalyse, MatchEventManager.Instance.AllEvents[index].GetCorrectPosition(allEvent.BallPosition)))
          {
            ++num8;
            ++num9;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Tackle)
        {
          TackleEvent allEvent = (TackleEvent) MatchEventManager.Instance.AllEvents[index];
          if (this.IsTargetByGoal(defendersToAnalyse, allEvent.GetCorrectPosition(allEvent.BallPosition)) && attackers.Contains(allEvent.GetPlayerTackled))
          {
            ++num8;
            ++num9;
          }
        }
      }
      if (num9 > 0)
      {
        float num11 = (float) ((double) num8 / (double) num9 * 100.0);
        if ((double) num11 > 70.0)
        {
          defenceScore += 2;
          values.Add(2);
        }
        else if ((double) num11 > 50.0)
        {
          ++defenceScore;
          values.Add(1);
        }
        else if ((double) num11 < 30.0)
        {
          --defenceScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
    }
    else
    {
      values.Add(0);
      values.Add(0);
    }
    int score1;
    int score2;
    if (teamId == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    if (score2 > score1)
    {
      ++defenceScore;
      values.Add(1);
    }
    else if (score2 < score1)
    {
      --defenceScore;
      values.Add(-1);
    }
    else
      values.Add(0);
    if (defenceScore <= 0 && AssistantManager.Instance.IsPlayerWinning() || score1 == 0)
      return;
    if (this.lastDefenceAnalysisScore < 0)
    {
      if (defenceScore < this.lastDefenceAnalysisScore || defenceScore > 0)
        AssistantManager.Instance.RemoveShoutBlock(ShoutContent.DefenderAnalysis);
    }
    else if (this.lastDefenceAnalysisScore > 0 && (defenceScore > this.lastDefenceAnalysisScore || defenceScore < 0))
      AssistantManager.Instance.RemoveShoutBlock(ShoutContent.DefenderAnalysis);
    int poorPerformance = this.GetAreaDoingPoorly(values);
    this.lastDefenceAnalysisScore = defenceScore;
    AssManTeam.Mood m = AssManTeam.Mood.Neutral;
    if (defenceScore < 0)
      m = AssManTeam.Mood.Angry;
    else if (defenceScore > 0)
      m = AssManTeam.Mood.Happy;
    float time = SeController.instance.time;
    AssistantManagerAction_Warning toAdd = new AssistantManagerAction_Warning(6, time, AssistantManagerText.GetDefenderText(values, score2, score1, defenceScore), ShoutContent.DefenderAnalysis, m);
    MatchEventManager.Instance.CachePossessionAtPoint(Mathf.RoundToInt(time));
    if (defenceScore < 0 && poorPerformance >= 0 && poorPerformance < 2)
    {
      System.Action toPerform = (System.Action) (() => this.ShowDefenceDisplayIssues(poorPerformance, attackers, defendersToAnalyse, time));
      toAdd.SetPrimaryAction(MatchdayData.instance.GetTranslation.Execute(AssistantManager_PlayerComparison.showMeKey), toPerform);
    }
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) toAdd);
  }

  private void PerformMidfieldAnalysis(TeamID midfieldToAnalyse)
  {
    if (AssistantManager.Instance.WasShoutSameAsLast(ShoutContent.MidfieldAnalysis))
      return;
    TeamID teamId = TeamID.HOME;
    if (midfieldToAnalyse == TeamID.HOME)
      teamId = TeamID.AWAY;
    List<int> values = new List<int>();
    int num1 = 0;
    int midfielderScore;
    if ((double) MatchEventManager.Instance.GetPossessionTime(teamId)[1] > (double) MatchEventManager.Instance.GetPossessionTime(midfieldToAnalyse)[1])
    {
      midfielderScore = num1 - 1;
      values.Add(-1);
    }
    else
    {
      midfielderScore = num1 + 1;
      values.Add(1);
    }
    List<int> intList1 = new List<int>();
    List<int> playerMidfield = new List<int>();
    List<int> intList2 = new List<int>();
    List<int> intList3 = new List<int>();
    List<int> intList4 = new List<int>();
    List<int> intList5 = new List<int>();
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[teamId].players)
    {
      if (this.IsMidfield((int) player.Value.currentTacticalPos))
        intList1.Add(player.Key);
      else if (this.IsDefender((int) player.Value.currentTacticalPos))
        intList5.Add(player.Key);
      else if (this.IsAttacker((int) player.Value.currentTacticalPos))
        intList4.Add(player.Key);
    }
    foreach (KeyValuePair<int, cPlayer> player in (SerializableDictionary<int, cPlayer>) SeController.instance.match.teams[midfieldToAnalyse].players)
    {
      if (this.IsDefender((int) player.Value.currentTacticalPos))
        intList3.Add(player.Key);
      else if (this.IsAttacker((int) player.Value.currentTacticalPos))
        intList2.Add(player.Key);
      else if (this.IsMidfield((int) player.Value.currentTacticalPos))
        playerMidfield.Add(player.Key);
    }
    if (!MemoryOptions.GetMemoryOptionEnabled(MemoryOption.Type.DISABLE_STATS))
    {
      int num2 = 0;
      int num3 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Shot)
        {
          ShotEvent allEvent = (ShotEvent) MatchEventManager.Instance.AllEvents[index];
          if (allEvent.Team == teamId && playerMidfield.Contains(allEvent.PlayerOnBall))
          {
            if (allEvent.ShotOnTarget)
              ++num2;
            ++num3;
          }
        }
      }
      int num4 = 0;
      int num5 = 0;
      int num6 = 0;
      int num7 = 0;
      for (int index = 0; index < MatchEventManager.Instance.AllEvents.Count; ++index)
      {
        if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Pass)
        {
          PassEvent allEvent = (PassEvent) MatchEventManager.Instance.AllEvents[index];
          if (allEvent.Team == teamId)
          {
            if (intList1.Contains(allEvent.PassedBall) && intList4.Contains(allEvent.PlayerOnBall) || intList1.Contains(allEvent.PassedBall) && intList1.Contains(allEvent.PlayerOnBall) || intList5.Contains(allEvent.PassedBall) && intList1.Contains(allEvent.PlayerOnBall))
              ++num5;
          }
          else if (playerMidfield.Contains(allEvent.PassedBall) && intList2.Contains(allEvent.PlayerOnBall) || playerMidfield.Contains(allEvent.PassedBall) && playerMidfield.Contains(allEvent.PlayerOnBall) || intList3.Contains(allEvent.PassedBall) && playerMidfield.Contains(allEvent.PlayerOnBall))
            ++num4;
        }
        else if (MatchEventManager.Instance.AllEvents[index].Team == teamId)
        {
          if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Intercept || MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Tackle)
          {
            if (this.IsPositionInMiddleOfPitch(MatchEventManager.Instance.AllEvents[index].BallPosition))
              ++num5;
          }
          else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Dribble)
          {
            DribbleEvent allEvent = (DribbleEvent) MatchEventManager.Instance.AllEvents[index];
            if (intList1.Contains(allEvent.PlayerOnBall) && this.HasMovedCloserToGoal(allEvent.GetCorrectPosition(allEvent.DribbleStartPosition), allEvent.GetCorrectPosition(allEvent.DribbleEndPosition), allEvent.Team))
              ++num5;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Intercept || MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Tackle)
        {
          if (this.IsPositionInMiddleOfPitch(MatchEventManager.Instance.AllEvents[index].BallPosition))
            ++num4;
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Dribble)
        {
          DribbleEvent allEvent = (DribbleEvent) MatchEventManager.Instance.AllEvents[index];
          if (playerMidfield.Contains(allEvent.PlayerOnBall) && this.HasMovedCloserToGoal(allEvent.GetCorrectPosition(allEvent.DribbleStartPosition), allEvent.GetCorrectPosition(allEvent.DribbleEndPosition), allEvent.Team))
            ++num4;
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Shot)
        {
          ShotEvent allEvent = (ShotEvent) MatchEventManager.Instance.AllEvents[index];
          if (playerMidfield.Contains(allEvent.PlayerOnBall))
          {
            if (allEvent.ShotOnTarget)
              ++num6;
            else
              ++num7;
          }
        }
        else if (MatchEventManager.Instance.AllEvents[index].EventType == MatchEventType.Goal && playerMidfield.Contains(MatchEventManager.Instance.AllEvents[index].PlayerOnBall))
          ++num6;
      }
      int num8 = num6 + num7;
      float num9 = (float) ((double) num6 / (double) num8 * 100.0);
      if (num8 > 3)
      {
        if ((double) num9 > 60.0)
        {
          ++midfielderScore;
          values.Add(1);
        }
        else if ((double) num9 < 20.0)
        {
          --midfielderScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
      float num10 = (float) (num4 + num5);
      if ((double) num10 > 0.0)
      {
        float num11 = (float) ((double) num4 / (double) num10 * 100.0);
        if ((double) num11 > 60.0)
        {
          ++midfielderScore;
          values.Add(1);
        }
        else if ((double) num11 < 40.0)
        {
          --midfielderScore;
          values.Add(-1);
        }
        else
          values.Add(0);
      }
      else
        values.Add(0);
    }
    else
    {
      values.Add(0);
      values.Add(0);
    }
    int score1;
    int score2;
    if (teamId == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    if (midfielderScore <= 0 && AssistantManager.Instance.IsPlayerWinning())
      return;
    if (this.lastMidfieldAnalysisScore < 0)
    {
      if (midfielderScore < this.lastMidfieldAnalysisScore || midfielderScore > 0)
        AssistantManager.Instance.RemoveShoutBlock(ShoutContent.MidfieldAnalysis);
    }
    else if (midfielderScore > this.lastMidfieldAnalysisScore || midfielderScore < 0)
      AssistantManager.Instance.RemoveShoutBlock(ShoutContent.MidfieldAnalysis);
    int areaDoingPoorly = this.GetAreaDoingPoorly(values);
    this.lastMidfieldAnalysisScore = midfielderScore;
    float time = SeController.instance.time;
    AssManTeam.Mood m = AssManTeam.Mood.Neutral;
    if (midfielderScore < 0)
      m = AssManTeam.Mood.Angry;
    else if (midfielderScore > 0)
      m = AssManTeam.Mood.Happy;
    AssistantManagerAction_Warning toAdd = new AssistantManagerAction_Warning(6, time, AssistantManagerText.GetMidfielderAnalysisText(values, score2, score1, midfielderScore), ShoutContent.MidfieldAnalysis, m);
    MatchEventManager.Instance.CachePossessionAtPoint(Mathf.RoundToInt(time));
    if (midfielderScore < 0 && areaDoingPoorly < 2)
    {
      System.Action toPerform = (System.Action) (() => this.ShowMidfieldDisplayIssues(areaDoingPoorly, playerMidfield, midfieldToAnalyse, time));
      toAdd.SetPrimaryAction(MatchdayData.instance.GetTranslation.Execute(AssistantManager_PlayerComparison.showMeKey), toPerform);
    }
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) toAdd);
  }

  public void ShowMidfieldDisplayIssues(
    int issue,
    List<int> midfieldPlayers,
    TeamID team,
    float time)
  {
    if (issue < 0 || issue == 2)
      return;
    AssistantManager_UI2.Instance.EnablePitchView();
    Vector2 bottomLeft = Vector2.zero;
    Vector2 topRight = Vector2.zero;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
    }
    else
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
    }
    MiniStatsType toRender = MiniStatsType.None;
    switch (issue)
    {
      case 0:
        toRender = MiniStatsType.Problem_Possession;
        break;
      case 1:
        toRender = MiniStatsType.Shot;
        break;
      case 2:
        toRender = MiniStatsType.Problem_Intercepted;
        break;
    }
    if (issue == 2 || issue == 1)
    {
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 1, SeController.instance.match.managedTeam, time, toRender);
      for (int index = 0; index < midfieldPlayers.Count; ++index)
        AssistantManager_UI2.Instance.GetMiniStatsView().RenderAdditionalPlayer(midfieldPlayers[index]);
    }
    else
    {
      if (issue != 0)
        return;
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 2, SeController.instance.match.managedTeam, time, toRender, true);
      AssistantManager_UI2.Instance.GetMiniStatsView().RenderSegmentPossession(false, true, false, true, Mathf.RoundToInt(time));
    }
  }

  public void ShowAttackDisplayIssues(int issue, List<int> attackers, TeamID team, float time)
  {
    if (issue < 0 || issue == 2)
      return;
    AssistantManager_UI2.Instance.EnablePitchView();
    Vector2 bottomLeft = Vector2.zero;
    Vector2 topRight = Vector2.zero;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
    }
    else
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
    }
    MiniStatsType toRender = MiniStatsType.None;
    switch (issue)
    {
      case 0:
        toRender = MiniStatsType.Problem_Possession;
        break;
      case 1:
        toRender = MiniStatsType.Shot;
        break;
      case 2:
        toRender = MiniStatsType.Problem_Intercepted;
        break;
    }
    if (issue == 2 || issue == 1)
    {
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 1, SeController.instance.match.managedTeam, time, toRender);
      for (int index = 0; index < attackers.Count; ++index)
        AssistantManager_UI2.Instance.GetMiniStatsView().RenderAdditionalPlayer(attackers[index]);
    }
    else
    {
      if (issue != 0)
        return;
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 2, SeController.instance.match.managedTeam, time, toRender, true);
      AssistantManager_UI2.Instance.GetMiniStatsView().RenderSegmentPossession(false, false, true, true, Mathf.RoundToInt(time));
    }
  }

  public void ShowDefenceDisplayIssues(
    int issue,
    List<int> opposingPlayers,
    TeamID team,
    float time)
  {
    if (issue < 0)
      return;
    AssistantManager_UI2.Instance.EnablePitchView();
    Vector2 bottomLeft = Vector2.zero;
    Vector2 topRight = Vector2.zero;
    TeamID team1 = TeamID.HOME;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
      team1 = TeamID.AWAY;
    }
    else
    {
      bottomLeft = new Vector2(0.0f, 0.0f);
      topRight = new Vector2(1f, 1f);
    }
    MiniStatsType toRender = MiniStatsType.None;
    if (issue == 0)
      toRender = MiniStatsType.Problem_Possession;
    else if (issue == 1)
      toRender = MiniStatsType.Shot;
    else if (issue == 2)
      toRender = MiniStatsType.Problem_Intercepted;
    if (issue == 2)
    {
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 1, SeController.instance.match.managedTeam, time, toRender);
      for (int index = 0; index < opposingPlayers.Count; ++index)
        AssistantManager_UI2.Instance.GetMiniStatsView().RenderAdditionalPlayer(opposingPlayers[index]);
    }
    else if (issue == 1)
    {
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 1, team1, time, toRender);
      for (int index = 0; index < opposingPlayers.Count; ++index)
        AssistantManager_UI2.Instance.GetMiniStatsView().RenderAdditionalPlayer(opposingPlayers[index]);
    }
    else
    {
      if (issue != 0)
        return;
      AssistantManager_UI2.Instance.GetMiniStatsView().Init(bottomLeft, topRight, 2, SeController.instance.match.managedTeam, time, toRender, true);
      AssistantManager_UI2.Instance.GetMiniStatsView().RenderSegmentPossession(true, false, false, true, Mathf.RoundToInt(time));
    }
  }

  private int GetAreaDoingPoorly(List<int> values)
  {
    int areaDoingPoorly = -1;
    int num = 0;
    for (int index = 0; index < values.Count; ++index)
    {
      if (values[index] != 0 && values[index] < num)
      {
        num = values[index];
        areaDoingPoorly = index;
      }
    }
    return areaDoingPoorly;
  }

  private bool HasMovedCloserToGoal(Vector3 startPos, Vector3 endPos, TeamID team)
  {
    if (team == TeamID.HOME)
    {
      if ((double) endPos.x > (double) startPos.x)
        return true;
    }
    else if ((double) endPos.x < (double) startPos.x)
      return true;
    return false;
  }

  private bool IsPositionInMiddleOfPitch(Vector3 position)
  {
    return (double) position.x < (double) PitchData.Dimensions.Pitch.HalfLength && (double) position.x > (double) PitchData.Dimensions.Pitch.HalfLength * -1.0;
  }

  private bool IsOnFlank(int position)
  {
    switch (position)
    {
      case 3:
        return true;
      case 5:
        return true;
      case 7:
        return true;
      case 9:
        return true;
      case 11:
        return true;
      default:
        return false;
    }
  }

  private bool IsCenter(int position)
  {
    switch (position)
    {
      case 2:
        return true;
      case 4:
        return true;
      case 6:
        return true;
      case 10:
        return true;
      default:
        return false;
    }
  }

  private bool IsAttacker(int position)
  {
    switch (position)
    {
      case 10:
        return true;
      case 11:
        return true;
      default:
        return false;
    }
  }

  private bool IsDefender(int position)
  {
    switch (position)
    {
      case 2:
        return true;
      case 3:
        return true;
      default:
        return false;
    }
  }

  private bool IsMidfield(int position)
  {
    switch (position)
    {
      case 4:
        return true;
      case 5:
        return true;
      case 6:
        return true;
      case 7:
        return true;
      case 8:
        return true;
      case 9:
        return true;
      default:
        return false;
    }
  }

  private void PerformPositionComparison(TeamID playerTeam)
  {
    int[] formationPositionCounts = TacticsController.Instance.GetPlayerFormationPositionCounts();
    int[] formationPositions = TacticsOpposition.Instance.GetOppositionFormationPositions();
    string formationWarningString = AssistantManagerText.GetFormationWarningString(formationPositionCounts[2] - formationPositions[0], formationPositionCounts[1] - formationPositions[1], formationPositionCounts[0] - formationPositions[2]);
    if (!(formationWarningString != "") || formationWarningString.Length <= 3)
      return;
    AssistantManager.Instance.AddAssistantManagerAction((AssistantManagerAction) new AssistantManagerAction_Warning(100, SeController.instance.match.time, formationWarningString, ShoutContent.FormationComparison, AssManTeam.Mood.Neutral));
  }
}
