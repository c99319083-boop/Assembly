// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.ScheduleScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class ScheduleScreen : MonoBehaviour
{
  private const int NumDaysAfterSeasonStartForLastFriendlyFixtures = 28;
  [SerializeField]
  private List<FixturePanel> fixturePanels;
  [SerializeField]
  private TMP_Text toggleText;
  [Header("Game Mode & Team")]
  [SerializeField]
  private bool displayUserClub;
  [Header("Date Selection")]
  [SerializeField]
  private TextMeshProUGUI currentSelectedDate;
  [SerializeField]
  private Button monthPreviousButton;
  [SerializeField]
  private Button monthNextButton;
  private DateTime currentlySelectedDate;
  [Header("Screens")]
  [SerializeField]
  private Toggle toggleViewButton;
  [SerializeField]
  private ListScreen listScreen;
  [SerializeField]
  private CalendarScreen calendarScreen;
  private List<FixtureScheduleInfo> scheduleInfo;
  private bool listView;
  private short teamID;
  private CalendarData calendarData;
  [Header("Desktop")]
  [SerializeField]
  private bool displayBothViews;

  private void Awake()
  {
    this.toggleViewButton.onValueChanged.AddListener(new UnityAction<bool>(this.ToggleView));
    this.listView = this.listScreen.gameObject.activeInHierarchy;
    this.monthPreviousButton.onClick.AddListener(new UnityAction(this.OnClickPreviousMonth));
    this.monthNextButton.onClick.AddListener(new UnityAction(this.OnClickNextMonth));
  }

  private void OnEnable()
  {
    if (this.displayUserClub)
      this.Populate(Game.instance.GetManagedTeamIDForMode(global::UI.Mode));
    EventManager.Instance.Subscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnFriendlyArranged));
    EventManager.Instance.Subscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnFriendlyCancelled));
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnFriendlyArranged));
    EventManager.Instance.Unsubscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnFriendlyCancelled));
  }

  public void Populate(short teamID)
  {
    this.teamID = teamID;
    this.currentlySelectedDate = Game.instance.CurrentDate;
    this.LoadScheduleData();
    this.PopulateFixturePreviews();
    this.SetSelectedMonthText();
    this.calendarScreen.Populate(teamID, this.scheduleInfo, this.calendarData, this.displayUserClub);
    this.listScreen.Populate(teamID, this.scheduleInfo);
  }

  private void LoadScheduleData()
  {
    if (global::UI.IsClubMode)
      this.LoadClubScheduleData();
    else
      this.LoadInternationalScheduleData();
  }

  private void LoadClubScheduleData()
  {
    Association association = Game.clubData(this.teamID).Association;
    string currentSeasonId = association.GetCurrentSeasonID();
    this.scheduleInfo = CalendarScheduleSetup.LoadTeamScheduleWithPlaceholders(this.teamID, false);
    DateTime seasonStartDate1 = association.GetSeasonStartDate(currentSeasonId);
    DateTime dateTime;
    if (association.ID != CountryAssociationID.USA)
    {
      List<FixtureScheduleInfo> scheduleInfo = this.scheduleInfo;
      dateTime = scheduleInfo[scheduleInfo.Count - 1].Date;
    }
    else
      dateTime = MLSPlayoffs.Instance.MLSPlayoffsEndDate;
    DateTime lastFixture = dateTime;
    DateTime lastFriendlyAllowed = seasonStartDate1.AddDays(28.0);
    DateTime seasonStartDate2 = association.GetSeasonStartDate(currentSeasonId);
    this.calendarData = new CalendarData(seasonStartDate1, lastFixture, seasonStartDate2, lastFriendlyAllowed);
  }

  private void LoadInternationalScheduleData()
  {
    this.scheduleInfo = Game.instance.g_season.Schedule.GetInternationalScheduleInfo((CountryAssociationID) this.teamID, true);
    DateTime dateTime1 = new DateTime(Game.instance.CurrentDate.Year, 1, 1);
    DateTime lastFixture;
    ref DateTime local = ref lastFixture;
    DateTime dateTime2 = Game.instance.CurrentDate;
    dateTime2 = dateTime2.AddYears(1);
    int year = dateTime2.Year;
    local = new DateTime(year, 12, 31 /*0x1F*/);
    this.calendarData = new CalendarData(dateTime1, lastFixture, dateTime1, dateTime1);
  }

  private void OnFriendlyArranged(OnFriendlyArrangedEvent eventArgs)
  {
    this.OnFriendlyUpdated(eventArgs.Fixture);
  }

  private void OnFriendlyCancelled(OnFriendlyCancelledEvent eventArgs)
  {
    this.OnFriendlyUpdated(eventArgs.Fixture);
  }

  private void OnFriendlyUpdated(Fixture fixture)
  {
    this.LoadScheduleData();
    this.PopulateFixturePreviews();
    this.calendarScreen.UpdateScheduleInfo(this.scheduleInfo);
    this.listScreen.UpdateScheduleInfo(this.scheduleInfo);
  }

  private void PopulateFixturePreviews()
  {
    int index1 = 0;
    for (int index2 = 0; index2 < this.scheduleInfo.Count && index1 != this.fixturePanels.Count; ++index2)
    {
      FixtureScheduleInfo fixtureScheduleInfo = this.scheduleInfo[index2];
      if ((!(fixtureScheduleInfo.Fixture != (Fixture) null) ? 0 : (!fixtureScheduleInfo.Fixture.isPlayed ? 1 : 0)) != 0 && !fixtureScheduleInfo.isPlaceholder)
      {
        this.fixturePanels[index1].Populate(fixtureScheduleInfo.Fixture, this.teamID);
        ++index1;
      }
    }
    for (int index3 = index1; index3 < this.fixturePanels.Count; ++index3)
      this.fixturePanels[index3].gameObject.SetActive(false);
  }

  private void ToggleView(bool enable)
  {
    this.calendarScreen.gameObject.SetActive(!enable);
    this.listScreen.gameObject.SetActive(enable);
    this.listView = enable;
    this.PopulateActiveView();
    this.toggleText.SetText(enable ? Translation.GetText("calendar") : Translation.GetText("list"));
  }

  private void PopulateActiveView()
  {
    if (this.displayBothViews)
    {
      this.listScreen.DrawMonth(this.currentlySelectedDate);
      this.calendarScreen.DrawMonth(this.currentlySelectedDate);
    }
    else if (this.listView)
      this.listScreen.DrawMonth(this.currentlySelectedDate);
    else
      this.calendarScreen.DrawMonth(this.currentlySelectedDate);
  }

  private void OnClickPreviousMonth() => this.ChangeMonth(this.currentlySelectedDate.AddMonths(-1));

  private void OnClickNextMonth() => this.ChangeMonth(this.currentlySelectedDate.AddMonths(1));

  private void ChangeMonth(DateTime monthToDraw)
  {
    monthToDraw = this.GetValidMonth(TimeDateHelpers.GetEndOfMonth(monthToDraw), monthToDraw);
    this.currentlySelectedDate = monthToDraw;
    this.PopulateActiveView();
    this.SetSelectedMonthText();
  }

  private DateTime GetValidMonth(DateTime endOfSelectedMonth, DateTime monthToDraw)
  {
    if (endOfSelectedMonth > TimeDateHelpers.GetEndOfMonth(this.calendarData.LastFixture))
      return this.calendarData.FirstFixtureAllowed;
    return endOfSelectedMonth < TimeDateHelpers.GetEndOfMonth(this.calendarData.FirstFixtureAllowed) ? this.calendarData.LastFixture : monthToDraw;
  }

  private void SetSelectedMonthText()
  {
    this.currentSelectedDate.SetText(this.currentlySelectedDate.MonthAndYear());
  }
}
