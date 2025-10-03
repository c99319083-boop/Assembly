// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.CompetitionScreen.CompetitionScheduleScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen.Schedule;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI.CompetitionScreen;

public class CompetitionScheduleScreen : MonoBehaviour
{
  [SerializeField]
  private GameObject turnRow;
  [SerializeField]
  private GameObject fixtureRow;
  [SerializeField]
  private GameObject aggregateRow;
  [SerializeField]
  private GameObject noDataRow;
  [SerializeField]
  private TMP_Dropdown matchWeekDropdown;
  private CompetitionType competitionType;
  private Dictionary<string, List<Turn>> schedule;
  private Transform parent;
  private List<GameObject> rows = new List<GameObject>();

  public void OnEnable() => this.PopulateMatchweekDropdown();

  public void OnDisable() => this.matchWeekDropdown.onValueChanged.RemoveAllListeners();

  public void OnSelectToggleTab()
  {
    switch (this.competitionType)
    {
      case CompetitionType.Leagues:
        global::UI.GetInstance().SetScreenId(76);
        break;
      case CompetitionType.DomesticCups:
        global::UI.GetInstance().SetScreenId(79);
        break;
      case CompetitionType.Continental:
        global::UI.GetInstance().SetScreenId(82);
        break;
      case CompetitionType.International:
        global::UI.GetInstance().SetScreenId(203);
        break;
    }
  }

  public void Populate(CompetitionType compType, Dictionary<string, List<Turn>> schedule)
  {
    this.competitionType = compType;
    this.schedule = schedule;
    this.parent = this.fixtureRow.transform.parent;
    this.parent.DisableAllChildren();
    this.matchWeekDropdown.value = 0;
    this.OnMatchweekDropdownValueChanged(0);
  }

  public void Show()
  {
    this.gameObject.SetActive(true);
    this.PopulateMatchweekDropdown();
  }

  private void PopulateMatchweekDropdown()
  {
    bool dataToShow = this.schedule != null && this.schedule.Count > 0;
    this.ToggleNoDataToShow(dataToShow);
    if (!dataToShow)
      return;
    this.matchWeekDropdown.options.Clear();
    int num = 0;
    bool flag = false;
    foreach (string key in this.schedule.Keys)
    {
      if (!flag)
      {
        List<Turn> turnList = this.schedule[key];
        if (!turnList[turnList.Count - 1].AllFixturesPlayed)
        {
          flag = true;
          num = this.matchWeekDropdown.options.Count;
        }
      }
      this.matchWeekDropdown.options.Add(new TMP_Dropdown.OptionData(key));
    }
    int index = flag ? num : this.matchWeekDropdown.options.Count - 1;
    this.matchWeekDropdown.value = index;
    this.matchWeekDropdown.onValueChanged.RemoveAllListeners();
    this.matchWeekDropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnMatchweekDropdownValueChanged));
    this.OnMatchweekDropdownValueChanged(index);
    this.matchWeekDropdown.RefreshShownValue();
  }

  private void ToggleNoDataToShow(bool dataToShow)
  {
    this.noDataRow.SetActive(!dataToShow);
    this.matchWeekDropdown.gameObject.SetActive(dataToShow);
  }

  private void OnMatchweekDropdownValueChanged(int index)
  {
    if (this.schedule.Count <= 0)
      return;
    this.UpdateToShowMatchweek(index);
  }

  private void UpdateToShowMatchweek(int index)
  {
    this.DestroyDrawnRows();
    foreach (Turn turn in this.schedule.Values.ToList<List<Turn>>()[index])
    {
      if (turn.Date > DateTime.MinValue)
        this.DrawTurn(turn);
    }
  }

  private void DestroyDrawnRows()
  {
    foreach (UnityEngine.Object row in this.rows)
      UnityEngine.Object.Destroy(row);
    this.rows.Clear();
  }

  private void DrawTurn(Turn turn)
  {
    Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.turnRow, this.parent).transform;
    transform.GetComponent<CompetitionScheduleTurnRow>().Populate(turn);
    this.rows.Add(transform.gameObject);
    foreach (Fixture fixture in turn.Fixture)
      this.DrawScheduleRow(fixture);
  }

  private void DrawScheduleRow(Fixture fixture)
  {
    Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.fixtureRow, this.parent).transform;
    this.rows.Add(transform.gameObject);
    transform.GetComponent<CompetitionScheduleRow>().Populate(fixture);
    this.DrawAggregateRow(fixture);
  }

  private void DrawAggregateRow(Fixture fixture)
  {
    FixtureHelper fixtureHelper = FixtureHelperFactory.GetFixtureHelper(fixture);
    if ((!fixtureHelper.IsRound2Legs() || !fixtureHelper.IsSecondLeg) && !fixture.HadPenalties)
      return;
    Transform transform = UnityEngine.Object.Instantiate<GameObject>(this.aggregateRow, this.parent).transform;
    this.rows.Add(transform.gameObject);
    transform.GetComponent<CompetitionScheduleAggregateRow>().Populate(fixture);
  }
}
