// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MatchScreens.MatchReport.OverviewScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.MatchScreens.MatchReport;

public class OverviewScreen : MonoBehaviour
{
  [Header("Man of The Match")]
  [SerializeField]
  private TMP_Text manOfTheMatchName;
  [SerializeField]
  private TMP_Text manOfTheMatchClub;
  [Header("Goals")]
  [SerializeField]
  private GoalEventRow goalsHomeHelperRow;
  [SerializeField]
  private GoalEventRow goalsAwayHelperRow;
  [Header("Match Events")]
  [SerializeField]
  private MatchEventRow eventHelperRow;
  private List<MatchEventRow> matchEventRows = new List<MatchEventRow>();
  private Transform matchEventParent;
  [Header("Stat Panels")]
  [SerializeField]
  private MatchReportSpriteData spriteData;
  [SerializeField]
  private StatPanel possession;
  [SerializeField]
  private StatPanel shots;
  [SerializeField]
  private StatPanel shotsOnTarget;
  [SerializeField]
  private StatPanel corners;
  [SerializeField]
  private StatPanel yellows;
  [SerializeField]
  private StatPanel reds;
  private Fixture fixture;
  private FixtureKitHelper fixtureKitHelper;

  public void Populate(Fixture fixture)
  {
    this.fixture = fixture;
    this.fixtureKitHelper = new FixtureKitHelper(fixture);
    this.PopulateStatPanels();
    this.PopulateGoals();
    this.PopulateMatchEvents();
    PlayerData playerData = Game.playerData(fixture.manofmatch);
    this.manOfTheMatchName.SetText(playerData.ShortName);
    this.manOfTheMatchClub.SetText(playerData.ClubName);
  }

  private void PopulateStatPanels()
  {
    Color homeColour1 = this.fixtureKitHelper.homeColour1;
    Color awayColour1 = this.fixtureKitHelper.awayColour1;
    this.possession.Populate(this.fixture.homePosession, this.fixture.awayPosession, homeColour1, awayColour1);
    this.shots.Populate(this.fixture.fixtureClubs[0].shotsongoal, this.fixture.fixtureClubs[1].shotsongoal, homeColour1, awayColour1);
    this.shotsOnTarget.Populate(this.fixture.fixtureClubs[0].shotsontarget, this.fixture.fixtureClubs[1].shotsontarget, homeColour1, awayColour1);
    this.corners.Populate(this.fixture.fixtureClubs[0].corners, this.fixture.fixtureClubs[1].corners, homeColour1, awayColour1);
    this.PopulateCardStat(this.yellows, this.fixture.yellow);
    this.PopulateCardStat(this.reds, this.fixture.red);
  }

  private void PopulateCardStat(StatPanel statPanel, List<FixtureEvent> cardEvents)
  {
    byte homeValue = 0;
    byte awayValue = 0;
    for (int index = 0; index < cardEvents.Count; ++index)
    {
      if ((int) Game.playerData(cardEvents[index].playerid).ClubId == (int) this.fixture.HomeTeamID)
        ++homeValue;
      else
        ++awayValue;
    }
    statPanel.Populate(homeValue, awayValue, this.fixtureKitHelper.homeColour1, this.fixtureKitHelper.awayColour1);
  }

  private void PopulateGoals()
  {
    List<Goal> goalList = new List<Goal>((IEnumerable<Goal>) this.fixture.goal);
    goalList.Sort((Comparison<Goal>) ((a, b) => a.time.CompareTo(b.time)));
    for (int index1 = 0; index1 < goalList.Count; ++index1)
    {
      Goal goal = goalList[index1];
      PlayerData playerData = Game.playerData(goal.playerid);
      int num = this.fixture.IsClubMode ? ((int) playerData.ClubId == (int) this.fixture.HomeTeamID ? 1 : 0) : (playerData.CountryDataId == (CountryAssociationID) this.fixture.HomeTeamID ? 1 : 0);
      Transform parent = num != 0 ? this.goalsHomeHelperRow.transform.parent : this.goalsAwayHelperRow.transform.parent;
      GoalEventRow original = num != 0 ? this.goalsHomeHelperRow : this.goalsAwayHelperRow;
      bool flag = false;
      for (int index2 = 0; index2 < parent.childCount; ++index2)
      {
        GoalEventRow component;
        if (parent.GetChild(index2).TryGetComponent<GoalEventRow>(out component) && component.PlayerId == playerData.Id)
        {
          component.AppendGoal(goal.time);
          flag = true;
        }
      }
      if (!flag)
        UnityEngine.Object.Instantiate<GoalEventRow>(original, parent).Populate(playerData, goal.time);
    }
    this.goalsHomeHelperRow.gameObject.SetActive(false);
    this.goalsAwayHelperRow.gameObject.SetActive(false);
  }

  private void PopulateMatchEvents()
  {
    this.matchEventParent = this.eventHelperRow.transform.parent;
    this.PopulateEventType<Assist>(this.fixture.assist, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.Assist));
    this.PopulateEventType<Goal>(this.fixture.goal, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.Goal));
    this.PopulateEventType<Injury>(this.fixture.injury, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.Injury));
    this.PopulateEventType<FixtureEvent>(this.fixture.yellow, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.Yellow));
    this.PopulateEventType<FixtureEvent>(this.fixture.red, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.Red));
    this.PopulateSubs();
    this.SortMatchEventRows();
    this.eventHelperRow.gameObject.SetActive(false);
  }

  private void SortMatchEventRows()
  {
    this.matchEventRows.Sort((Comparison<MatchEventRow>) ((a, b) => a.Time.CompareTo(b.Time)));
    for (int index = 0; index < this.matchEventRows.Count; ++index)
      this.matchEventRows[index].transform.SetSiblingIndex(index);
  }

  private void PopulateEventType<T>(List<T> events, Sprite sprite)
  {
    for (int index = 0; index < events.Count; ++index)
    {
      if (events[index] is FixtureEvent fixtureEvent)
      {
        MatchEventRow matchEventRow = UnityEngine.Object.Instantiate<MatchEventRow>(this.eventHelperRow, this.matchEventParent);
        PlayerData playerData = Game.playerData(fixtureEvent.playerid);
        bool homeEvent = this.fixture.IsClubMode ? (int) playerData.ClubId == (int) this.fixture.HomeTeamID : playerData.CountryDataId == (CountryAssociationID) this.fixture.HomeTeamID;
        matchEventRow.Populate(playerData, homeEvent, (float) fixtureEvent.time, sprite);
        this.matchEventRows.Add(matchEventRow);
      }
    }
  }

  private void PopulateSubs()
  {
    for (int index = 0; index < this.fixture.sub.Count; ++index)
    {
      Sub sub = this.fixture.sub[index];
      MatchEventRow matchEventRow1 = UnityEngine.Object.Instantiate<MatchEventRow>(this.eventHelperRow, this.matchEventParent);
      PlayerData playerData1 = Game.playerData(sub.playeroffid);
      bool homeEvent = this.fixture.IsClubMode ? (int) playerData1.ClubId == (int) this.fixture.HomeTeamID : playerData1.CountryDataId == (CountryAssociationID) this.fixture.HomeTeamID;
      matchEventRow1.Populate(playerData1, homeEvent, (float) sub.time, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.SubOff));
      this.matchEventRows.Add(matchEventRow1);
      MatchEventRow matchEventRow2 = UnityEngine.Object.Instantiate<MatchEventRow>(this.eventHelperRow, this.matchEventParent);
      PlayerData playerData2 = Game.playerData(sub.playeronid);
      matchEventRow2.Populate(playerData2, homeEvent, (float) sub.time + 0.01f, this.spriteData.GetSprite(MatchReportSpriteData.MatchReportSprite.SubOn));
      this.matchEventRows.Add(matchEventRow2);
    }
  }
}
