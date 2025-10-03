// Decompiled with JetBrains decompiler
// Type: SquadStatsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class SquadStatsController : MonoBehaviour
{
  private const int NumRows = 5;
  private Dictionary<int, StatContainer> allPlayerStats = new Dictionary<int, StatContainer>();
  private Transform container;
  private Transform statsContainer;
  private Transform goalsContainer;
  private Transform assistsContainer;
  private Transform avgContainer;
  private Transform manOfMatchContainer;
  private Transform yellowCardContainer;
  private Transform redCardContainer;

  private short clubID { get; set; } = -1;

  public short ClubID
  {
    set => this.clubID = value;
  }

  public void Awake()
  {
    this.container = this.transform.Find("ScreenContainer/Container");
    this.statsContainer = this.container.Find("ScrollView/Viewport/OptionsPanel");
    this.goalsContainer = this.statsContainer.Find("Top/Goals/StatPanel/OptionsPanel");
    this.assistsContainer = this.statsContainer.Find("Top/Assists/StatPanel/OptionsPanel");
    this.avgContainer = this.statsContainer.Find("Middle/AverageRating/StatPanel/OptionsPanel");
    this.manOfMatchContainer = this.statsContainer.Find("Middle/ManoftheMatch/StatPanel/OptionsPanel");
    this.yellowCardContainer = this.statsContainer.Find("Bottom/YellowCards/StatPanel/OptionsPanel");
    this.redCardContainer = this.statsContainer.Find("Bottom/RedCards/StatPanel/OptionsPanel");
    this.statsContainer.Find("Top/Goals/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("goals").ToUpper();
    this.statsContainer.Find("Top/Assists/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("assists").ToUpper();
    this.statsContainer.Find("Middle/AverageRating/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("top-players").ToUpper();
    this.statsContainer.Find("Middle/ManoftheMatch/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("playerinfo-manofmatch").ToUpper();
    this.statsContainer.Find("Bottom/YellowCards/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("yellow-cards").ToUpper();
    this.statsContainer.Find("Bottom/RedCards/ContentHeader/Text").GetComponent<Text>().text = Translation.GetText("red-cards").ToUpper();
  }

  public void OnEnable()
  {
    this.statsContainer.GetComponent<CanvasGroup>().alpha = 0.0f;
    this.PopulatePlayerStatsData();
    this.DrawStats();
    this.StartCoroutine(this.ShowStatsAfterDelay());
  }

  private IEnumerator ShowStatsAfterDelay()
  {
    yield return (object) new WaitForSeconds(0.2f);
    this.statsContainer.GetComponent<CanvasGroup>().alpha = 1f;
  }

  private void PopulatePlayerStatsData()
  {
    if (this.clubID == (short) -1)
      this.clubID = Game.GetCurrentUserClubID();
    this.allPlayerStats = new Dictionary<int, StatContainer>();
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.clubData(this.clubID).squad.Players)
    {
      if (!this.allPlayerStats.ContainsKey(player.Id))
      {
        StatContainer seasonStatsForClub = player.CareerStats.GetCurrentSeasonStatsForClub(this.clubID);
        if (seasonStatsForClub.TotalAppearances > 0)
          this.allPlayerStats.Add(player.Id, seasonStatsForClub);
      }
    }
  }

  private void DrawStats()
  {
    foreach (StatsViews statsViews in Enum.GetValues(typeof (StatsViews)))
      Helpers.PopulateStatsView(this.GetStatContainer(statsViews), this.GetTopFivePlayers(statsViews), statsViews, 5, Translation.GetText("no-data").ToUpper());
  }

  private Transform GetStatContainer(StatsViews statView)
  {
    switch (statView)
    {
      case StatsViews.Goals:
        return this.goalsContainer;
      case StatsViews.AvgPerform:
        return this.avgContainer;
      case StatsViews.Assists:
        return this.assistsContainer;
      case StatsViews.MoM:
        return this.manOfMatchContainer;
      case StatsViews.Yellows:
        return this.yellowCardContainer;
      case StatsViews.Reds:
        return this.redCardContainer;
      default:
        return (Transform) null;
    }
  }

  private Dictionary<int, StatContainer> GetTopFivePlayers(StatsViews statType)
  {
    switch (statType)
    {
      case StatsViews.Goals:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, int>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Value.GetStat(StatType.Goal))).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => x.Value.GetStat(StatType.Goal) > 0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      case StatsViews.AvgPerform:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, float>((Func<KeyValuePair<int, StatContainer>, float>) (x => x.Value.GetAveragePerformance())).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => (double) x.Value.GetAveragePerformance() > 0.0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      case StatsViews.Assists:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, int>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Value.GetStat(StatType.Assist))).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => x.Value.GetStat(StatType.Assist) > 0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      case StatsViews.MoM:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, int>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Value.GetStat(StatType.ManOfTheMatch))).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => x.Value.GetStat(StatType.ManOfTheMatch) > 0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      case StatsViews.Yellows:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, int>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Value.GetStat(StatType.Yellows))).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => x.Value.GetStat(StatType.Yellows) > 0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      case StatsViews.Reds:
        return this.allPlayerStats.OrderByDescending<KeyValuePair<int, StatContainer>, int>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Value.GetStat(StatType.Reds))).Where<KeyValuePair<int, StatContainer>>((Func<KeyValuePair<int, StatContainer>, bool>) (x => x.Value.GetStat(StatType.Reds) > 0)).Take<KeyValuePair<int, StatContainer>>(5).ToDictionary<KeyValuePair<int, StatContainer>, int, StatContainer>((Func<KeyValuePair<int, StatContainer>, int>) (x => x.Key), (Func<KeyValuePair<int, StatContainer>, StatContainer>) (y => y.Value));
      default:
        return (Dictionary<int, StatContainer>) null;
    }
  }
}
