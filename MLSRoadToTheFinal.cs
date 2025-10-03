// Decompiled with JetBrains decompiler
// Type: MLSRoadToTheFinal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[Serializable]
public class MLSRoadToTheFinal : MonoBehaviour
{
  public List<MLSRoadToTheFinal.NestedTransformList> MLSRoundParentTransforms = new List<MLSRoadToTheFinal.NestedTransformList>();

  private void OnEnable()
  {
    this.ResetRoadToTheFinal();
    this.ReverseUpdateTable();
  }

  private void ReverseUpdateTable()
  {
    for (int round = MLSPlayoffs.Instance.GetNumberOfRounds() - 1; round > 0; --round)
    {
      if (round < MLSPlayoffs.Instance.RoundTurnsDictionary.Count)
      {
        if (this.IsMLSFinalsStage(round))
          this.PopulateFinalsFixture(round);
        else
          this.PopulateTwoLegRoundFixtures(round);
      }
    }
  }

  private void PopulateFinalsFixture(int round)
  {
    Transform transformForRound = this.MLSRoundParentTransforms[round - 1].fixtureTransformForRoundList[0];
    Fixture fixture = MLSPlayoffs.Instance.RoundTurnsDictionary[(byte) round].turnList[0].Fixture[0];
    this.SetupMatchupClubImages(transformForRound, (int) fixture.HomeTeamID, (int) fixture.AwayTeamID);
    this.SetFixtureValues(1, transformForRound, fixture);
  }

  private bool IsMLSFinalsStage(int round) => round == MLSPlayoffs.Instance.GetNumberOfRounds() - 1;

  private void PopulateTwoLegRoundFixtures(int round)
  {
    int count1 = this.MLSRoundParentTransforms[round - 1].fixtureTransformForRoundList.Count;
    int count2 = MLSPlayoffs.Instance.RoundTurnsDictionary.Count;
    for (int index = 0; index < count1; ++index)
    {
      Transform transformForRound = this.MLSRoundParentTransforms[round - 1].fixtureTransformForRoundList[index];
      if (count2 >= round)
      {
        Fixture fixture1 = MLSPlayoffs.Instance.RoundTurnsDictionary[(byte) round].turnList[0].Fixture[index];
        Fixture fixture2 = MLSPlayoffs.Instance.RoundTurnsDictionary[(byte) round].turnList[1].Fixture[index];
        this.SetupMatchupClubImages(transformForRound, (int) fixture1.HomeTeamID, (int) fixture1.AwayTeamID);
        this.SetFixtureValues(1, transformForRound, fixture1);
        this.SetFixtureValues(2, transformForRound, fixture2);
        if (fixture1.IsForSpecificTeam(Game.instance.CurrentManagedClubId))
          transformForRound.Find("TeamHighlight").gameObject.SetActive(true);
      }
    }
  }

  private void SetFixtureValues(int gameIndex, Transform fixtureRow, Fixture fixture)
  {
    this.SetGameScoreDate(fixtureRow.Find($"ScorePanel/Game{gameIndex.ToString()}/ScoreDate").GetComponent<TextMeshProUGUI>(), fixture);
    this.SetAggregateValues(fixtureRow, fixture);
  }

  private void SetupMatchupClubImages(Transform fixtureRow, int homeClubID, int awayClubID)
  {
    string str1 = homeClubID == -1 ? Translation.GetText("tba") : Game.clubData((short) homeClubID).GetName();
    string str2 = awayClubID == -1 ? Translation.GetText("tba") : Game.clubData((short) awayClubID).GetName();
    fixtureRow.Find("Team1Name").GetComponent<TextMeshProUGUI>().text = str1;
    fixtureRow.Find("Team2Name").GetComponent<TextMeshProUGUI>().text = str2;
    Image component1 = fixtureRow.Find("Team1Image/Image").GetComponent<Image>();
    Image component2 = fixtureRow.Find("Team2Image/Image").GetComponent<Image>();
    ImageController.GetInstance().LoadImage(homeClubID, component1, ImageType.Club);
    ImageController.GetInstance().LoadImage(awayClubID, component2, ImageType.Club);
  }

  private void SetGameScoreDate(TextMeshProUGUI gameScoreDate, Fixture fixture)
  {
    if (fixture.isPlayed)
    {
      gameScoreDate.text = $"{fixture.homeScore.ToString()} - {fixture.awayScore.ToString()}";
    }
    else
    {
      TextMeshProUGUI textMeshProUgui = gameScoreDate;
      int num = fixture.Time.Day;
      string str1 = num.ToString();
      num = fixture.Time.Month;
      string str2 = num.ToString();
      string str3 = $"{str1}/{str2}";
      textMeshProUgui.text = str3;
    }
  }

  private void SetAggregateValues(Transform fixtureRow, Fixture lastFixtureOfRound)
  {
    Transform aggregateTransform = fixtureRow.Find("ScorePanel/FinalScore");
    if (lastFixtureOfRound.isPlayed)
    {
      this.SetAggregateScoreForFixture(aggregateTransform, lastFixtureOfRound);
      this.SetPenaltyTextValuesIfNeeded(aggregateTransform, lastFixtureOfRound);
    }
    else
      aggregateTransform.gameObject.SetActive(false);
  }

  private void SetAggregateScoreForFixture(Transform aggregateTransform, Fixture lastFixtureOfRound)
  {
    aggregateTransform.gameObject.SetActive(true);
    TextMeshProUGUI component = aggregateTransform.Find("AggScore").GetComponent<TextMeshProUGUI>();
    if (lastFixtureOfRound.leg1Score[0] < (sbyte) 0)
      component.text = $"{lastFixtureOfRound.homeActualScore.ToString()} - {lastFixtureOfRound.awayActualScore.ToString()}";
    else
      component.text = $"{((int) lastFixtureOfRound.awayScore + (int) lastFixtureOfRound.leg1Score[0]).ToString()} - {((int) lastFixtureOfRound.homeScore + (int) lastFixtureOfRound.leg1Score[1]).ToString()}";
  }

  private void SetPenaltyTextValuesIfNeeded(
    Transform aggregateTransform,
    Fixture lastFixtureOfRound)
  {
    TextMeshProUGUI component = aggregateTransform.Find("PenScore").GetComponent<TextMeshProUGUI>();
    if (lastFixtureOfRound.homePenalties > (short) 0 || lastFixtureOfRound.awayPenalties > (short) 0)
    {
      if (lastFixtureOfRound.leg1Score[0] < (sbyte) 0)
        component.text = $"{lastFixtureOfRound.penalty[0].ToString()} - {lastFixtureOfRound.penalty[1].ToString()}";
      else
        component.text = $"{lastFixtureOfRound.penalty[1].ToString()} - {lastFixtureOfRound.penalty[0].ToString()}";
    }
    else
      component.text = " - ";
  }

  private void ResetRoadToTheFinal()
  {
    for (int index1 = 0; index1 < this.MLSRoundParentTransforms.Count; ++index1)
    {
      for (int index2 = 0; index2 < this.MLSRoundParentTransforms[index1].fixtureTransformForRoundList.Count; ++index2)
        this.ResetMLSFixtureRowEntry(this.MLSRoundParentTransforms[index1].fixtureTransformForRoundList[index2], index1);
    }
  }

  private void ResetMLSFixtureRowEntry(Transform fixtureRow, int round)
  {
    Transform aggregateTransform = fixtureRow.Find("ScorePanel/FinalScore");
    this.SetupMatchupClubImages(fixtureRow, 0, 0);
    this.ResetScoreDateToDefault(round, fixtureRow);
    this.ResetFinalScoreValues(aggregateTransform);
    fixtureRow.Find("TeamHighlight").gameObject.SetActive(false);
    aggregateTransform.gameObject.SetActive(false);
  }

  private void ResetScoreDateToDefault(int round, Transform fixtureRow)
  {
    TextMeshProUGUI component = fixtureRow.Find("ScorePanel/Game1/ScoreDate").GetComponent<TextMeshProUGUI>();
    if (round != this.MLSRoundParentTransforms.Count - 1)
    {
      fixtureRow.Find("ScorePanel/Game2/ScoreDate").GetComponent<TextMeshProUGUI>().text = Translation.GetText("tba");
    }
    else
    {
      TextMeshProUGUI textMeshProUgui = component;
      DateTime mlsPlayoffsEndDate = MLSPlayoffs.Instance.MLSPlayoffsEndDate;
      string str1 = mlsPlayoffsEndDate.Day.ToString();
      mlsPlayoffsEndDate = MLSPlayoffs.Instance.MLSPlayoffsEndDate;
      string str2 = mlsPlayoffsEndDate.Month.ToString();
      string str3 = $"{str1}/{str2}";
      textMeshProUgui.text = str3;
    }
  }

  private void ResetFinalScoreValues(Transform aggregateTransform)
  {
    aggregateTransform.gameObject.SetActive(true);
    TextMeshProUGUI component1 = aggregateTransform.Find("AggScore").GetComponent<TextMeshProUGUI>();
    TextMeshProUGUI component2 = aggregateTransform.Find("PenScore").GetComponent<TextMeshProUGUI>();
    component1.text = " - ";
    component2.text = " - ";
    aggregateTransform.gameObject.SetActive(false);
  }

  [Serializable]
  public class NestedTransformList
  {
    public List<Transform> fixtureTransformForRoundList;
  }
}
