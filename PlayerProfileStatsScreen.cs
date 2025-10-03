// Decompiled with JetBrains decompiler
// Type: PlayerProfileStatsScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class PlayerProfileStatsScreen : MonoBehaviour
{
  public List<StatContainer> totalStatsList = new List<StatContainer>();
  private PlayerData playerData;
  private GameObject seasonRowHelper;
  private List<GameObject> SeasonRows;
  private TMP_Dropdown statsViewDropDown;
  private bool statsLoaded;

  private void OnEnable()
  {
    if (this.statsLoaded)
      return;
    UI.GetInstance().ShowGenericLoading();
    this.OpenTab();
  }

  private void OpenTab()
  {
    this.DrawSeasonRows();
    this.statsLoaded = true;
  }

  public void DrawStatsTab(PlayerData data)
  {
    this.playerData = data;
    this.InitialiseTab();
    this.SetupStatsDropdown();
  }

  private void InitialiseTab()
  {
    this.seasonRowHelper = this.transform.Find("List/StatsContainer/ScrollView/PlayerStatsPanel/SeasonHolder").gameObject;
    this.seasonRowHelper.SetActive(false);
    this.transform.Find("List/ContentHeader/Text").GetComponent<TextMeshProUGUI>().text = Translation.GetText("stats");
  }

  private void SetupStatsDropdown()
  {
    this.statsViewDropDown = this.transform.Find("DropDownButtonHolder/DropdownBtn_Image").gameObject.GetComponent<TMP_Dropdown>();
    if ((int) this.playerData.ClubId == (int) Game.instance.CurrentManagedClubId)
    {
      this.AddDropdownOptions();
      this.SetInitialDropDownValue();
      this.SetupDropdownChangeEvent();
    }
    this.statsViewDropDown.transform.parent.gameObject.SetActive(false);
  }

  private void AddDropdownOptions()
  {
    this.statsViewDropDown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("general")));
    this.statsViewDropDown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("attacking")));
    this.statsViewDropDown.options.Add(new TMP_Dropdown.OptionData(Translation.GetText("defending")));
  }

  private void SetInitialDropDownValue() => this.statsViewDropDown.SetValueWithoutNotify(0);

  private void SetupDropdownChangeEvent()
  {
    this.statsViewDropDown.onValueChanged.RemoveAllListeners();
    this.statsViewDropDown.onValueChanged.AddListener(new UnityAction<int>(this.ChooseStatType));
  }

  private void ChooseStatType(int value) => this.ChangeStatsView((StatsSeasonRow.StatsType) value);

  private void DrawSeasonRows()
  {
    this.SeasonRows = new List<GameObject>();
    List<string> seasonIdIndex = Game.instance.g_season.seasonIdStringManager.seasonIdIndex;
    this.totalStatsList.Clear();
    this.GetSeasonsData(seasonIdIndex);
  }

  private async void GetSeasonsData(List<string> seasonsPlayedList)
  {
    UI.GetInstance().backButtonEnabled = false;
    List<SeasonStatsCombined> seasonStats = new List<SeasonStatsCombined>();
    for (int i = seasonsPlayedList.Count - 1; i >= 0; --i)
    {
      List<SeasonStatsCombined> seasonStatsCombinedList = seasonStats;
      seasonStatsCombinedList.Add(await this.GetSeasonStats(seasonsPlayedList[i]));
      seasonStatsCombinedList = (List<SeasonStatsCombined>) null;
    }
    IEnumerable<Transfer> transfersAsync = await this.GetTransfersAsync();
    for (int index = 0; index < seasonStats.Count; ++index)
      this.DrawSeasonRow(seasonStats[index], transfersAsync);
    this.DrawCareerTotalRowStats();
    UI.GetInstance().backButtonEnabled = true;
    UI.GetInstance().HideGenericLoading();
    seasonStats = (List<SeasonStatsCombined>) null;
  }

  private async Task<SeasonStatsCombined> GetSeasonStats(string seasonsPlayedList)
  {
    return await Task.Run<SeasonStatsCombined>((Func<SeasonStatsCombined>) (() =>
    {
      int id = Game.instance.g_season.seasonIdStringManager.FindID(seasonsPlayedList);
      List<StatContainer> statContainerList = Game.instance.sqLiteService.internationalCareerTbl.SeasonCareerStatsForPlayerId(this.playerData.Id, id);
      PlayerSeasonStats playerStats = new PlayerSeasonStats(this.playerData, id);
      playerStats.AllStats.AddStatContainers(statContainerList);
      return new SeasonStatsCombined(playerStats, statContainerList);
    }));
  }

  private async Task<IEnumerable<Transfer>> GetTransfersAsync()
  {
    return (IEnumerable<Transfer>) await Task.Run<List<Transfer>>((Func<List<Transfer>>) (() => new TransferSearch().SearchByPlayer(this.playerData.Id)));
  }

  private void DrawSeasonRow(SeasonStatsCombined seasonStats, IEnumerable<Transfer> playerTransfers)
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.seasonRowHelper, this.seasonRowHelper.transform.parent);
    gameObject.GetComponent<StatsSeasonRow>().DrawSeasonRow(this.playerData, seasonStats, playerTransfers);
    this.SeasonRows.Add(gameObject);
    this.totalStatsList.Add(seasonStats.SeasonStats.AllStats);
  }

  private void ChangeStatsView(StatsSeasonRow.StatsType type)
  {
    this.totalStatsList.Clear();
    for (int index = 0; index < this.SeasonRows.Count; ++index)
    {
      StatsSeasonRow component = this.SeasonRows[index].GetComponent<StatsSeasonRow>();
      this.totalStatsList.Add(component.SeasonStats.AllStats);
      if (type != StatsSeasonRow.StatsType.General)
      {
        if (index == 0)
          component.ChangeStatsType(type);
        else
          this.SeasonRows[index].SetActive(false);
      }
      else
      {
        component.ChangeStatsType(type);
        this.SeasonRows[index].SetActive(true);
      }
    }
    this.ToggleCarreerTotalForGeneralTab(type);
  }

  private void ToggleCarreerTotalForGeneralTab(StatsSeasonRow.StatsType type)
  {
    GameObject gameObject = this.transform.Find("List/StatsContainer/CareerTotalStatsHelper").gameObject;
    if (type == StatsSeasonRow.StatsType.General)
      this.DrawCareerTotalRowStats();
    int num = type == StatsSeasonRow.StatsType.General ? 1 : 0;
    gameObject.SetActive(num != 0);
  }

  private void DrawCareerTotalRowStats()
  {
    GameObject gameObject1 = this.transform.Find("List/StatsContainer/CareerTotalStatsHelper").gameObject;
    StatsSeasonRow component = this.SeasonRows[0].GetComponent<StatsSeasonRow>();
    for (int index = 0; index < 10; ++index)
    {
      GameObject gameObject2 = gameObject1.transform.Find("Item" + (index + 1).ToString()).gameObject;
      if (index < component.CurrentSelectedStats.Length)
      {
        if (component.CurrentSelectedStats[index] != StatType.AveragePerformance)
          this.DrawStat(gameObject2, component, index);
        else
          this.DrawStatAverage(gameObject2);
      }
      else
        gameObject2.SetActive(false);
    }
  }

  private void DrawStat(GameObject statObject, StatsSeasonRow seasonRow, int index)
  {
    statObject.SetActive(true);
    int num = 0;
    for (int index1 = 0; index1 < this.totalStatsList.Count; ++index1)
      num += this.totalStatsList[index1].GetStat(seasonRow.CurrentSelectedStats[index]);
    statObject.GetComponent<TextMeshProUGUI>().text = num.ToString();
  }

  private void DrawStatAverage(GameObject statObject)
  {
    statObject.SetActive(true);
    float num1 = 0.0f;
    int num2 = 0;
    for (int index = 0; index < this.totalStatsList.Count; ++index)
    {
      float averagePerformance = this.totalStatsList[index].GetAveragePerformance();
      if ((double) averagePerformance != 0.0)
      {
        ++num2;
        num1 += averagePerformance;
      }
    }
    if ((double) num1 > 0.0 && num2 > 0)
      num1 /= (float) num2;
    statObject.GetComponent<TextMeshProUGUI>().text = num1.ToString("F2");
  }
}
