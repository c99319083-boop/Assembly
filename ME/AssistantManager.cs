// Decompiled with JetBrains decompiler
// Type: ME.AssistantManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace ME;

public class AssistantManager
{
  private static AssistantManager instance;
  private AssistantManager_PlayerFitness fitness;
  private AssistantManager_TeamAnalysis team;
  private AssistantManager_PlayerComparison comparison;
  private AssistantManager_PlayerStats stats;
  private AssistantManager_MiscPlayerWarnings warnings;
  private AssistantManagerAction toRenderNext;
  private ShoutContent lastShoutGiven;
  private HashSet<ShoutContent> AlreadySuggestedActions;
  private float UpdateRate = 300f;
  private float TimeBetweenAdvice = 300f;
  private float LastUpdate;
  private float LastAdviceGiven = -900f;
  private bool isFirstHalf = true;
  private bool setInitialAdvice;
  private List<AssistantManagerAction> actionsFromCheck;

  public static AssistantManager Instance
  {
    get
    {
      if (AssistantManager.instance == null)
        AssistantManager.instance = new AssistantManager();
      return AssistantManager.instance;
    }
  }

  public void Cleanup()
  {
    this.fitness = (AssistantManager_PlayerFitness) null;
    this.team = (AssistantManager_TeamAnalysis) null;
    this.comparison = (AssistantManager_PlayerComparison) null;
    this.stats = (AssistantManager_PlayerStats) null;
    this.warnings = (AssistantManager_MiscPlayerWarnings) null;
    this.toRenderNext = (AssistantManagerAction) null;
    if (this.AlreadySuggestedActions != null)
    {
      this.AlreadySuggestedActions.Clear();
      this.AlreadySuggestedActions = (HashSet<ShoutContent>) null;
    }
    if (this.actionsFromCheck != null)
    {
      this.actionsFromCheck.Clear();
      this.actionsFromCheck = (List<AssistantManagerAction>) null;
    }
    AssistantManagerText.Cleanup();
    AssistantManager.instance = (AssistantManager) null;
  }

  public void OnMatchStart()
  {
    this.AlreadySuggestedActions = new HashSet<ShoutContent>();
    this.actionsFromCheck = new List<AssistantManagerAction>();
    this.LastUpdate = 0.0f;
    this.LastAdviceGiven = -900f;
    this.fitness = new AssistantManager_PlayerFitness();
    this.fitness.OnMatchStart();
    this.team = new AssistantManager_TeamAnalysis();
    this.comparison = new AssistantManager_PlayerComparison();
    this.stats = new AssistantManager_PlayerStats();
    this.warnings = new AssistantManager_MiscPlayerWarnings();
    this.lastShoutGiven = ShoutContent.ScoreThreeQuarter;
    AssistantManagerText.InitTranslations();
  }

  public void Init()
  {
  }

  public bool IsFirstHalf => this.isFirstHalf;

  public bool WasShoutSameAsLast(ShoutContent sc) => sc == this.lastShoutGiven;

  public void AdviceCheck(float currentTime)
  {
    if (!TacticsController.Instance.SubsLeft() && !AssistantManagerText.HasRemovedReferencesToSubs)
      AssistantManagerText.RemoveAllReferencesToSubs();
    this.isFirstHalf = (double) currentTime < 2700.0;
    if (!this.setInitialAdvice)
    {
      this.warnings.PerformInitialCheck();
      if (this.actionsFromCheck.Count > 0)
      {
        this.actionsFromCheck = this.actionsFromCheck.OrderBy<AssistantManagerAction, int>((Func<AssistantManagerAction, int>) (x => x.ActionWeight)).ToList<AssistantManagerAction>();
        this.actionsFromCheck.Reverse();
        bool flag = false;
        while (!flag && this.actionsFromCheck.Count > 0)
        {
          if (!this.AlreadySuggestedActions.Contains(this.actionsFromCheck[0].warningContent) && !this.WasShoutSameAsLast(this.actionsFromCheck[0].warningContent))
          {
            this.toRenderNext = this.actionsFromCheck[0];
            this.AlreadySuggestedActions.Add(this.actionsFromCheck[0].warningContent);
            flag = true;
            this.LastAdviceGiven = currentTime;
            this.lastShoutGiven = this.actionsFromCheck[0].warningContent;
            this.setInitialAdvice = true;
          }
          else
            this.actionsFromCheck.RemoveAt(0);
        }
      }
    }
    this.CheckForActionToRender();
    if ((double) currentTime - (double) this.LastUpdate >= (double) this.UpdateRate && (double) this.LastAdviceGiven < (double) currentTime - (double) this.TimeBetweenAdvice && (double) currentTime <= 1500.0)
    {
      this.team.PerformPreMatchAnalysis();
      this.comparison.PerformPreMatchAnalysis();
      this.stats.PerformCheck();
      if (this.actionsFromCheck.Count <= 0)
        return;
      this.actionsFromCheck = this.actionsFromCheck.OrderBy<AssistantManagerAction, int>((Func<AssistantManagerAction, int>) (x => x.ActionWeight)).ToList<AssistantManagerAction>();
      this.actionsFromCheck.Reverse();
      bool flag = false;
      while (!flag && this.actionsFromCheck.Count > 0)
      {
        if (!this.AlreadySuggestedActions.Contains(this.actionsFromCheck[0].warningContent) && this.lastShoutGiven != this.actionsFromCheck[0].warningContent)
        {
          this.toRenderNext = this.actionsFromCheck[0];
          this.AlreadySuggestedActions.Add(this.actionsFromCheck[0].warningContent);
          flag = true;
          this.LastAdviceGiven = currentTime;
          this.lastShoutGiven = this.actionsFromCheck[0].warningContent;
        }
        else
          this.actionsFromCheck.RemoveAt(0);
      }
    }
    else
    {
      if ((double) currentTime - (double) this.LastUpdate < (double) this.UpdateRate || (double) this.LastAdviceGiven >= (double) currentTime - (double) this.TimeBetweenAdvice || (double) currentTime <= 1500.0)
        return;
      this.LastUpdate = currentTime;
      this.actionsFromCheck.Clear();
      this.team.PerformMatchAnalysis();
      this.fitness.PerformCheck();
      this.comparison.PerformMatchAnalysis();
      this.warnings.PerformMatchAnalysis();
      if (this.actionsFromCheck.Count <= 0)
        return;
      this.actionsFromCheck = this.actionsFromCheck.OrderBy<AssistantManagerAction, int>((Func<AssistantManagerAction, int>) (x => x.ActionWeight)).ToList<AssistantManagerAction>();
      this.actionsFromCheck.Reverse();
      bool flag = false;
      while (!flag && this.actionsFromCheck.Count > 0)
      {
        if (!this.AlreadySuggestedActions.Contains(this.actionsFromCheck[0].warningContent))
        {
          this.toRenderNext = this.actionsFromCheck[0];
          this.AlreadySuggestedActions.Add(this.actionsFromCheck[0].warningContent);
          flag = true;
          this.LastAdviceGiven = currentTime;
        }
        else
          this.actionsFromCheck.RemoveAt(0);
      }
    }
  }

  private void CheckForActionToRender()
  {
    if (this.toRenderNext == null || (double) this.toRenderNext.TimeSuggested > (double) SeController.instance.match.simTimeToMatchTime(SeController.instance.match.TimeOnClock + SeController.instance.match.aheadTime))
      return;
    AssistantManager_UI2.Instance.RenderAction(this.toRenderNext);
    this.toRenderNext = (AssistantManagerAction) null;
  }

  public void OnTacticsChange()
  {
    List<AssistantManagerAction> assistantManagerActionList = new List<AssistantManagerAction>();
    for (int index = 0; index < AssistantManager_UI2.Instance.GetDisplayedActions().Count; ++index)
    {
      if (this.ShouldEventTypeBeClearedOnTacticsChange(AssistantManager_UI2.Instance.GetDisplayedActions()[index].warningContent))
      {
        this.RemoveShoutBlock(AssistantManager_UI2.Instance.GetDisplayedActions()[index].warningContent);
        assistantManagerActionList.Add(AssistantManager_UI2.Instance.GetDisplayedActions()[index]);
      }
    }
    for (int index = 0; index < assistantManagerActionList.Count; ++index)
      AssistantManager_UI2.Instance.RemoveAction(assistantManagerActionList[index]);
  }

  private bool ShouldEventTypeBeClearedOnTacticsChange(ShoutContent toCheck)
  {
    switch (toCheck)
    {
      case ShoutContent.Fitness:
        return false;
      case ShoutContent.Card:
        return false;
      case ShoutContent.PassAccuracy:
        return true;
      case ShoutContent.ShotAccuracy:
        return true;
      case ShoutContent.Possession:
        return true;
      case ShoutContent.Rating:
        return false;
      case ShoutContent.Score:
        return false;
      case ShoutContent.PerformanceDifference:
        return false;
      case ShoutContent.Area:
        return true;
      case ShoutContent.ScoreHalfTime:
        return false;
      case ShoutContent.ScoreThreeQuarter:
        return false;
      case ShoutContent.TotalPossession:
        return true;
      case ShoutContent.AreaPossession:
        return true;
      case ShoutContent.AttackersDefenders:
        return true;
      case ShoutContent.RatingComparison:
        return false;
      case ShoutContent.FixtureInfo:
        return false;
      case ShoutContent.Injury:
        return false;
      case ShoutContent.AttackerAnalysis:
        return true;
      case ShoutContent.DefenderAnalysis:
        return true;
      case ShoutContent.MidfieldAnalysis:
        return true;
      case ShoutContent.FormationComparison:
        return true;
      case ShoutContent.FormationSuggestion:
        return true;
      default:
        return false;
    }
  }

  public void RemoveShoutBlock(ShoutContent shout)
  {
    if (!this.AlreadySuggestedActions.Contains(shout))
      return;
    this.AlreadySuggestedActions.Remove(shout);
  }

  public float GetTime()
  {
    return SeController.instance.match.simTimeToMatchTime(SeController.instance.match.TimeOnClock);
  }

  public void AddAssistantManagerAction(AssistantManagerAction toAdd)
  {
    this.actionsFromCheck.Add(toAdd);
  }

  public bool IsPlayerWinning()
  {
    int score1;
    int score2;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    return score1 - score2 > 0;
  }

  public bool IsPlayerWinningByLargeMargin()
  {
    int score1;
    int score2;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    return score1 - score2 >= 3;
  }

  public bool IsPlayerLosingByLargeMargin()
  {
    int score1;
    int score2;
    if (SeController.instance.match.managedTeam == TeamID.HOME)
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
    }
    else
    {
      score1 = (int) SeController.instance.match.matchStats.teams[TeamID.AWAY].score;
      score2 = (int) SeController.instance.match.matchStats.teams[TeamID.HOME].score;
    }
    return score1 - score2 <= -2;
  }

  public bool HasShoutTypeBeenGiven(ShoutContent sc)
  {
    return this.AlreadySuggestedActions != null && this.AlreadySuggestedActions.Contains(sc);
  }
}
