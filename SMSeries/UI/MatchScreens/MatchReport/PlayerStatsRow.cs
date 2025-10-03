// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.PlayerStatsRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class PlayerStatsRow : MonoBehaviour
{
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private TMP_Text subbedOff;
  [SerializeField]
  private TMP_Text subbedOn;
  [SerializeField]
  private TMP_Text goals;
  [SerializeField]
  private TMP_Text ownGoals;
  [SerializeField]
  private TMP_Text assists;
  [SerializeField]
  private GameObject injured;
  [SerializeField]
  private GameObject yellowCard;
  [SerializeField]
  private GameObject redCard;
  [SerializeField]
  private RatingIcon ratingIcon;
  private int timeSubbedOff;
  private int timeSubbedOn;
  private int goalsScored;
  private int ownGoalsScored;
  private int assistsMade;
  private bool wasInjured;
  private bool gotYellowCard;
  private bool gotRedCard;

  public int PlayerID { get; private set; }

  public void PopulateBasicInfo(int playerID, int performance)
  {
    this.PlayerID = playerID;
    this.playerName.text = Game.playerData(playerID).ShortName;
    this.ratingIcon.PopulatePerformance(performance);
  }

  public void SetTimeSubbedOff(int time) => this.timeSubbedOff = time;

  public void SetTimeSubbedOn(int time) => this.timeSubbedOn = time;

  public void IncrementGoalsScored() => ++this.goalsScored;

  public void IncrementOwnGoalsScored() => ++this.ownGoalsScored;

  public void IncrementAssists() => ++this.assistsMade;

  public void SetWasInjured() => this.wasInjured = true;

  public void SetGotYellowCard() => this.gotYellowCard = true;

  public void SetGotRedCard() => this.gotRedCard = true;

  public void Populate()
  {
    this.subbedOff.SetText("{00}", (float) this.timeSubbedOff);
    this.subbedOff.transform.parent.gameObject.SetActive(this.timeSubbedOff > 0);
    this.subbedOn.SetText("{00}", (float) this.timeSubbedOn);
    this.subbedOn.transform.parent.gameObject.SetActive(this.timeSubbedOn > 0);
    this.goals.SetText("{0}", (float) this.goalsScored);
    this.goals.transform.parent.gameObject.SetActive(this.goalsScored > 0);
    this.ownGoals.SetText("{0}", (float) this.ownGoalsScored);
    this.ownGoals.transform.parent.gameObject.SetActive(this.ownGoalsScored > 0);
    this.assists.SetText("{0}", (float) this.assistsMade);
    this.assists.transform.parent.gameObject.SetActive(this.assistsMade > 0);
    this.injured.SetActive(this.wasInjured);
    this.yellowCard.SetActive(this.gotYellowCard);
    this.redCard.SetActive(this.gotRedCard);
    this.gameObject.SetActive(true);
  }
}
