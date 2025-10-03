// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Scouting.ScoutReportsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Scouting;

public class ScoutReportsModal : MonoBehaviour
{
  private const int ReportExpiryInMonths = 3;
  [SerializeField]
  private ReportsRow helperRow;
  [SerializeField]
  private GameObject noReportsCell;
  [SerializeField]
  private GameObject filtersContainer;
  [SerializeField]
  private TMP_Dropdown positionDropdown;
  [SerializeField]
  private TMP_Dropdown minValDropdown;
  [SerializeField]
  private TMP_Dropdown maxValDropdown;
  [SerializeField]
  private TMP_Dropdown interestedDropdown;
  [SerializeField]
  private Slider minAgeSlider;
  [SerializeField]
  private Slider maxAgeSlider;
  [SerializeField]
  private Slider ratingSlider;
  [SerializeField]
  private Slider potentialSlider;
  [SerializeField]
  private TMP_Text minAgeSliderText;
  [SerializeField]
  private TMP_Text maxAgeSliderText;
  [SerializeField]
  private TMP_Text ratingText;
  [SerializeField]
  private TMP_Text potentialText;
  private List<ReportsRow> drawnPlayers = new List<ReportsRow>();
  private List<int> scoutedPositions = new List<int>();
  private FilterSettings filterSettings = new FilterSettings();
  private double minVal;
  private double maxVal;
  private double[] valueBands = new double[6];

  private void Awake()
  {
    this.DrawAllReports();
    this.PopulateFilters();
    AnalyticsController.LogEvent("visitScoutReport");
  }

  private void DrawAllReports()
  {
    foreach (ScoutSearch scoutSearch in Game.instance.g_scoutManager.g_ScoutingSearch)
    {
      if (scoutSearch.dateend < Game.instance.CurrentDate.AddMonths(3))
        this.DrawReport(scoutSearch);
    }
    this.noReportsCell.SetActive(this.drawnPlayers.Count == 0);
    this.filtersContainer.SetActive(this.drawnPlayers.Count > 0);
    this.helperRow.gameObject.SetActive(false);
  }

  private void DrawReport(ScoutSearch scoutSearch)
  {
    foreach (ScoutSearchPlayer result in scoutSearch.results)
    {
      PlayerData playerData = Game.playerData(result.playerid);
      if (playerData.IsOwnedByManagedClub)
        result.deleted = true;
      else if (!playerData.IsOwnedByManagedClub && !result.deleted)
        this.DrawPlayer(result, scoutSearch.dateend);
    }
  }

  private void DrawPlayer(ScoutSearchPlayer player, DateTime endDate)
  {
    PlayerData playerData = Game.playerData(player.playerid);
    double num = (double) playerData.Value;
    ReportsRow reportsRow = UnityEngine.Object.Instantiate<ReportsRow>(this.helperRow, this.helperRow.transform.parent);
    reportsRow.Populate(player, endDate);
    reportsRow.OnDeleteRow = new Action<ReportsRow>(this.ReportDeleted);
    this.drawnPlayers.Add(reportsRow);
    if (!this.scoutedPositions.Contains(playerData.PreferredPosition))
      this.scoutedPositions.Add(playerData.PreferredPosition);
    if (num < this.minVal || this.minVal == 0.0)
      this.minVal = num;
    if (num <= this.maxVal)
      return;
    this.maxVal = num;
  }

  private void PopulateMinimumAgeFilter()
  {
    this.filterSettings.minAge = (int) this.minAgeSlider.value;
    this.minAgeSliderText.SetText("{0}", this.minAgeSlider.value);
    this.minAgeSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.MinAge, (int) this.minAgeSlider.value);
      this.minAgeSliderText.SetText("{0}", this.minAgeSlider.value);
      this.FilterResults();
    }));
  }

  private void PopulateMaximumAgeFilter()
  {
    this.filterSettings.maxAge = (int) this.maxAgeSlider.value;
    this.maxAgeSliderText.SetText("{0}", this.maxAgeSlider.value);
    this.maxAgeSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.MaxAge, (int) this.maxAgeSlider.value);
      this.maxAgeSliderText.SetText("{0}", this.maxAgeSlider.value);
      this.FilterResults();
    }));
  }

  private void PopulatePositionFilter()
  {
    this.positionDropdown.AddOptions(this.GetPositionData());
    this.positionDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.Position, this.positionDropdown.value);
      this.FilterResults();
    }));
  }

  private void PopulateValueFilter()
  {
    List<TMP_Dropdown.OptionData> valueData = this.GetValueData();
    this.minValDropdown.AddOptions(valueData);
    this.minValDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.MinValue, this.minValDropdown.value);
      this.FilterResults();
    }));
    this.maxValDropdown.AddOptions(valueData);
    this.maxValDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.MaxValue, this.maxValDropdown.value);
      this.FilterResults();
    }));
  }

  private void PopulateRatingFilter()
  {
    this.filterSettings.rating = (int) this.ratingSlider.value;
    this.ratingText.SetText("{0}", this.ratingSlider.value);
    this.ratingSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.Rating, (int) this.ratingSlider.value);
      this.ratingText.SetText("{0}", this.ratingSlider.value);
      this.FilterResults();
    }));
    this.filterSettings.potential = (int) this.potentialSlider.value;
    this.potentialText.SetText("{0}", this.potentialSlider.value);
    this.potentialSlider.onValueChanged.AddListener((UnityAction<float>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.Potential, (int) this.potentialSlider.value);
      this.potentialText.SetText("{0}", this.potentialSlider.value);
      this.FilterResults();
    }));
  }

  private void PopulatedInterestedFilter()
  {
    this.interestedDropdown.AddOptions(new List<TMP_Dropdown.OptionData>()
    {
      new TMP_Dropdown.OptionData(Translation.GetText("any")),
      new TMP_Dropdown.OptionData(Translation.GetText("interested")),
      new TMP_Dropdown.OptionData(Translation.GetText("not-interested"))
    });
    this.interestedDropdown.onValueChanged.AddListener((UnityAction<int>) (_param1 =>
    {
      this.SetFilterValue(ScoutReportsModal.FilterType.Interested, this.interestedDropdown.value);
      this.FilterResults();
    }));
  }

  private void PopulateFilters()
  {
    this.PopulateMinimumAgeFilter();
    this.PopulateMaximumAgeFilter();
    this.PopulatePositionFilter();
    this.PopulateValueFilter();
    this.PopulateRatingFilter();
    this.PopulatedInterestedFilter();
  }

  private List<TMP_Dropdown.OptionData> GetPositionData()
  {
    List<(int, int, string)> source1 = new List<(int, int, string)>()
    {
      (0, 0, Translation.GetText("any"))
    };
    foreach (int scoutedPosition in this.scoutedPositions)
    {
      if (scoutedPosition != 0)
      {
        int basicPositionMask = Helpers.GetPlayerBasicPositionMask(scoutedPosition);
        string playerPositionString = Helpers.GetPlayerPositionString(scoutedPosition);
        source1.Add((basicPositionMask, scoutedPosition, playerPositionString));
      }
    }
    IOrderedEnumerable<(int, int, string)> source2 = source1.OrderBy<(int, int, string), int>((Func<(int, int, string), int>) (x => x.BasicPosition)).ThenBy<(int, int, string), string>((Func<(int, int, string), string>) (x => x.PositionString));
    this.scoutedPositions = source2.Select<(int, int, string), int>((Func<(int, int, string), int>) (x => x.SpecificPosition)).ToList<int>();
    List<string> list = source2.Select<(int, int, string), string>((Func<(int, int, string), string>) (x => x.PositionString)).ToList<string>();
    List<TMP_Dropdown.OptionData> positionData = new List<TMP_Dropdown.OptionData>();
    foreach (string text in list)
      positionData.Add(new TMP_Dropdown.OptionData(text));
    return positionData;
  }

  private List<TMP_Dropdown.OptionData> GetValueData()
  {
    List<TMP_Dropdown.OptionData> valueData = new List<TMP_Dropdown.OptionData>()
    {
      new TMP_Dropdown.OptionData(Translation.GetText("any"))
    };
    if (this.drawnPlayers.Count > 0)
    {
      this.minVal = this.RoundDown(this.minVal);
      this.maxVal = this.RoundUp(this.maxVal);
      double num = (this.maxVal - this.minVal) / 5.0;
      this.valueBands = new double[6]
      {
        this.minVal,
        this.minVal + num,
        this.minVal + num * 2.0,
        this.minVal + num * 3.0,
        this.minVal + num * 4.0,
        this.maxVal
      };
      for (int index = 0; index < 6; ++index)
        valueData.Add(new TMP_Dropdown.OptionData(MonetaryHelpers.GetValueText(this.valueBands[index])));
    }
    return valueData;
  }

  private double RoundDown(double val)
  {
    if (val > 10000000.0)
      return Math.Floor(val / 10000000.0) * 10000000.0;
    if (val > 1000000.0)
      return Math.Floor(val / 1000000.0) * 1000000.0;
    return val > 100000.0 ? Math.Floor(val / 100000.0) * 100000.0 : val;
  }

  private double RoundUp(double val)
  {
    if (val > 10000000.0)
      return Math.Ceiling(val / 10000000.0) * 10000000.0;
    if (val > 1000000.0)
      return Math.Ceiling(val / 1000000.0) * 1000000.0;
    return val > 100000.0 ? Math.Ceiling(val / 100000.0) * 100000.0 : val;
  }

  private void SetFilterValue(ScoutReportsModal.FilterType filterType, int value)
  {
    switch (filterType)
    {
      case ScoutReportsModal.FilterType.MinAge:
        this.filterSettings.minAge = value;
        this.maxAgeSlider.value = this.filterSettings.maxAge < this.filterSettings.minAge ? (float) this.filterSettings.minAge : (float) this.filterSettings.maxAge;
        break;
      case ScoutReportsModal.FilterType.MaxAge:
        this.filterSettings.maxAge = value == 35 ? 99 : value;
        this.minAgeSlider.value = this.filterSettings.minAge > this.filterSettings.maxAge ? (float) this.filterSettings.maxAge : (float) this.filterSettings.minAge;
        break;
      case ScoutReportsModal.FilterType.Position:
        this.filterSettings.position = value == 0 ? 0 : this.scoutedPositions[value];
        break;
      case ScoutReportsModal.FilterType.MinValue:
        this.filterSettings.minValue = value == 0 ? 0.0 : this.valueBands[value - 1];
        break;
      case ScoutReportsModal.FilterType.MaxValue:
        this.filterSettings.maxValue = value == 0 ? 0.0 : this.valueBands[value - 1];
        break;
      case ScoutReportsModal.FilterType.Rating:
        this.filterSettings.rating = value;
        break;
      case ScoutReportsModal.FilterType.Potential:
        this.filterSettings.potential = value;
        break;
      case ScoutReportsModal.FilterType.Interested:
        this.filterSettings.interested = value;
        break;
    }
  }

  private void FilterResults()
  {
    for (int index = 0; index < this.drawnPlayers.Count; ++index)
    {
      if ((UnityEngine.Object) this.drawnPlayers[index] != (UnityEngine.Object) null)
        this.drawnPlayers[index].Filter(this.filterSettings);
    }
  }

  public void ReportDeleted(ReportsRow report)
  {
    this.drawnPlayers.Remove(report);
    this.noReportsCell.SetActive(this.drawnPlayers.Count == 0);
    this.filtersContainer.SetActive(this.drawnPlayers.Count > 0);
  }

  private enum FilterType
  {
    MinAge,
    MaxAge,
    Position,
    MinValue,
    MaxValue,
    Rating,
    Potential,
    Interested,
  }
}
