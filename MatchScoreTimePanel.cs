// Decompiled with JetBrains decompiler
// Type: MatchScoreTimePanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using ME.Data;
using ME.MatchdayEvent;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class MatchScoreTimePanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text matchTimeText;
  [SerializeField]
  private TMP_Text homeNameText;
  [SerializeField]
  private TMP_Text awayNameText;
  [SerializeField]
  private Image homeTeamColour;
  [SerializeField]
  private Image awayTeamColour;
  [SerializeField]
  private TMP_Text homeScoreText;
  [SerializeField]
  private TMP_Text awayScoreText;
  [SerializeField]
  private TMP_Text halfTimeString;
  [SerializeField]
  private TMP_Text fullTimeString;
  [SerializeField]
  private TMP_Text extraTimeString;
  [SerializeField]
  private TMP_Text extraHalfTimeString;

  private void Start()
  {
    this.DrawTeamNames();
    MatchdayData.instance.uiEvents.AddListener<LiveUpdateTime>(new MatchdayEventManager.EventDelegate<LiveUpdateTime>(this.OnLiveUpdateTime));
    MatchStateUIEventGenerator.events.AddListener<MatchdayScoreEvent>(new MatchdayEventManager.EventDelegate<MatchdayScoreEvent>(this.OnGoalEvent));
    MatchdayData.instance.events.AddListener<MatchPause>(new MatchdayEventManager.EventDelegate<MatchPause>(this.DisplayEndOfHalf));
    MatchdayData.instance.events.AddListener<MatchResume>(new MatchdayEventManager.EventDelegate<MatchResume>(this.ResumeMatch));
  }

  private void OnDestroy()
  {
    MatchdayData.instance.uiEvents.RemoveListener<LiveUpdateTime>(new MatchdayEventManager.EventDelegate<LiveUpdateTime>(this.OnLiveUpdateTime));
    MatchStateUIEventGenerator.events.RemoveListener<MatchdayScoreEvent>(new MatchdayEventManager.EventDelegate<MatchdayScoreEvent>(this.OnGoalEvent));
    MatchdayData.instance.events.RemoveListener<MatchPause>(new MatchdayEventManager.EventDelegate<MatchPause>(this.DisplayEndOfHalf));
    MatchdayData.instance.events.RemoveListener<MatchResume>(new MatchdayEventManager.EventDelegate<MatchResume>(this.ResumeMatch));
  }

  public void DisplayEndOfHalf(MatchPause pause)
  {
    bool flag = false;
    if (SeController.instance.halfTimeTacticsShown)
    {
      this.halfTimeString.gameObject.SetActive(true);
      flag = true;
    }
    else if (SeController.instance.extraTimeTacticsShown)
    {
      this.extraTimeString.gameObject.SetActive(true);
      flag = true;
    }
    else if (SeController.instance.extraHalfTimeTacticsShown)
    {
      this.extraHalfTimeString.gameObject.SetActive(true);
      flag = true;
    }
    if (!flag)
      return;
    this.matchTimeText.gameObject.SetActive(false);
  }

  public void ResumeMatch(MatchResume matchResume)
  {
    this.halfTimeString.gameObject.SetActive(false);
    this.extraTimeString.gameObject.SetActive(false);
    this.extraHalfTimeString.gameObject.SetActive(false);
    this.matchTimeText.gameObject.SetActive(true);
  }

  private void DrawTeamNames()
  {
    this.homeNameText.text = MatchdayData.matchFixture.homeTeam.ShortName;
    this.awayNameText.text = MatchdayData.matchFixture.awayTeam.ShortName;
    this.homeTeamColour.color = SeController.instance.kitHelper.homeColour1;
    this.awayTeamColour.color = SeController.instance.kitHelper.awayColour1;
  }

  private void OnLiveUpdateTime(LiveUpdateTime e)
  {
    TimeSpan timeSpan = TimeSpan.FromSeconds((double) e.playTime);
    this.matchTimeText.SetText("{0:00}:{1:00}", (float) (timeSpan.Hours * 60 + timeSpan.Minutes), (float) timeSpan.Seconds);
  }

  private void OnGoalEvent(MatchdayScoreEvent e)
  {
    if (e.WasHome)
      this.homeScoreText.SetText("{0}", (float) cMatch.instance.matchStats.teams[TeamID.HOME].score);
    else
      this.awayScoreText.SetText("{0}", (float) cMatch.instance.matchStats.teams[TeamID.AWAY].score);
  }
}
