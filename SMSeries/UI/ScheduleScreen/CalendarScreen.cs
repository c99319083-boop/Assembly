// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.CalendarScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class CalendarScreen : MonoBehaviour
{
  public const string DateFormat = "dd-MM-yyyy";
  private const int NumCells = 42;
  public System.Action OnChangeMonth;
  [Header("Components")]
  [SerializeField]
  private List<CalendarCell> cells = new List<CalendarCell>();
  [Header("Cell Prefabs")]
  [SerializeField]
  private ArrangeFriendlyCell prefabFriendlyCreate;
  [SerializeField]
  private CancelFriendlyCell prefabFriendlyCancel;
  [SerializeField]
  private MatchDayCell prefabMatchDay;
  private List<short> omittedTeams = new List<short>();
  private short teamID = -1;
  private CalendarData calendarData;
  private List<FixtureScheduleInfo> scheduleInfo;
  private DateTime currentlySelectedDate;
  private bool isUserClub;

  public void OnEnable()
  {
    EventManager.Instance.Subscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnUserArrangedFriendly));
    EventManager.Instance.Subscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnUserCancelFriendly));
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnUserArrangedFriendly));
    EventManager.Instance.Unsubscribe<OnFriendlyCancelledEvent>(new Action<OnFriendlyCancelledEvent>(this.OnUserCancelFriendly));
  }

  public void Populate(
    short teamID,
    List<FixtureScheduleInfo> scheduleInfo,
    CalendarData calendarData,
    bool isUserClub = false)
  {
    this.teamID = teamID;
    this.scheduleInfo = scheduleInfo;
    this.calendarData = calendarData;
    this.isUserClub = isUserClub;
    this.omittedTeams.Add(teamID);
    this.DrawMonth(Game.instance.CurrentDate);
  }

  public void UpdateScheduleInfo(List<FixtureScheduleInfo> scheduleInfo)
  {
    this.scheduleInfo = scheduleInfo;
  }

  private void OnUserArrangedFriendly(OnFriendlyArrangedEvent eventArgs)
  {
    short num = eventArgs.Fixture.OpponentId(this.teamID);
    if (!this.omittedTeams.Contains(num))
      this.omittedTeams.Add(num);
    CalendarCell cell = this.GetCell(eventArgs.Fixture.Time.ToString("dd-MM-yyyy"));
    CancelFriendlyCell cancelFriendlyCell = UnityEngine.Object.Instantiate<CancelFriendlyCell>(this.prefabFriendlyCancel, cell.transform);
    cancelFriendlyCell.Populate(cell.transform.name, this.teamID, eventArgs.Fixture);
    cancelFriendlyCell.AssignCalendarParent(this);
  }

  private void OnUserCancelFriendly(OnFriendlyCancelledEvent eventArgs)
  {
    this.omittedTeams.Remove(eventArgs.Fixture.OpponentId(this.teamID));
    CalendarCell cell = this.GetCell(eventArgs.Fixture.Time.ToString("dd-MM-yyyy"));
    ArrangeFriendlyCell arrangeFriendlyCell = UnityEngine.Object.Instantiate<ArrangeFriendlyCell>(this.prefabFriendlyCreate, cell.transform);
    arrangeFriendlyCell.Populate(cell.CellId, this.teamID, this.omittedTeams);
    arrangeFriendlyCell.AssignCalendarParent(this);
  }

  private DateTime GetFirstSeasonDateForMonth(DateTime startOfSelectedMonth)
  {
    return new DateTime(startOfSelectedMonth.Year > this.calendarData.SeasonStart.Year ? Game.GameStartDate.Year + 1 : Game.GameStartDate.Year, startOfSelectedMonth.Month, startOfSelectedMonth.Day);
  }

  public void DrawMonth(DateTime monthToDraw)
  {
    System.Action onChangeMonth = this.OnChangeMonth;
    if (onChangeMonth != null)
      onChangeMonth();
    DateTime startOfMonth = TimeDateHelpers.GetStartOfMonth(monthToDraw);
    DateTime endOfMonth = TimeDateHelpers.GetEndOfMonth(monthToDraw);
    this.currentlySelectedDate = monthToDraw;
    int cellIndex = this.GetCellIndex(this.GetFirstSeasonDateForMonth(startOfMonth).DayOfWeek);
    int num = 42 - cellIndex - TimeDateHelpers.GetDaysInMonth(monthToDraw);
    DateTime scheduleStartDateForView = startOfMonth.AddDays((double) -cellIndex);
    DateTime scheduleEndDateForView = endOfMonth.AddDays((double) num);
    this.DrawDays(scheduleStartDateForView);
    this.DrawFixtures(scheduleStartDateForView, scheduleEndDateForView);
    if (!this.isUserClub)
      return;
    this.PopulateEligibleFriendlyDates();
  }

  private void DrawDays(DateTime scheduleStartDateForView)
  {
    int num = 0;
    for (int index1 = 0; index1 < 42; ++index1)
    {
      int index2 = index1 % 7;
      if (index2 == 0)
        ++num;
      DateTime cellDate = scheduleStartDateForView.AddDays((double) index1);
      Transform child = this.transform.Find("CalendarHolder/Week" + num.ToString()).GetChild(index2);
      CalendarCell component = child.GetComponent<CalendarCell>();
      bool sameMonth = cellDate.Month == this.currentlySelectedDate.Month;
      component.PopulateDate(cellDate.Date == Game.instance.CurrentDate.Date, sameMonth, cellDate);
      component.AssignCalendarParent(this);
      child.name = cellDate.ToString("dd-MM-yyyy");
    }
  }

  private void PopulateEligibleFriendlyDates()
  {
    for (int index = 0; index < this.cells.Count; ++index)
    {
      CalendarCell cell = this.cells[index];
      if (!cell.HasChild && this.EligibleFriendlyDate(cell.CellDate))
      {
        ArrangeFriendlyCell arrangeFriendlyCell = UnityEngine.Object.Instantiate<ArrangeFriendlyCell>(this.prefabFriendlyCreate, cell.transform);
        arrangeFriendlyCell.Populate(cell.CellId, this.teamID, this.omittedTeams);
        arrangeFriendlyCell.AssignCalendarParent(this);
      }
    }
  }

  private bool EligibleFriendlyDate(DateTime dateTime)
  {
    if (!(dateTime.Date > Game.instance.CurrentDate.Date) || !(dateTime.Date >= this.calendarData.SeasonStart.Date) || !(dateTime.Date <= this.calendarData.LastFriendlyAllowed))
      return false;
    return dateTime.DayOfWeek == DayOfWeek.Wednesday || dateTime.DayOfWeek == DayOfWeek.Saturday;
  }

  private void DrawFixtures(DateTime scheduleStartDateForView, DateTime scheduleEndDateForView)
  {
    for (int index = 0; index < this.scheduleInfo.Count; ++index)
    {
      FixtureScheduleInfo scheduleInfo = this.scheduleInfo[index];
      if ((!(scheduleInfo.Date >= scheduleStartDateForView) ? 0 : (scheduleInfo.Date <= scheduleEndDateForView ? 1 : 0)) != 0)
        this.DrawFixture(scheduleInfo);
      else if (scheduleInfo.Date > scheduleEndDateForView)
        break;
    }
  }

  private void DrawFixture(FixtureScheduleInfo scheduleInfo)
  {
    CalendarCell cell = this.GetCell(scheduleInfo.Date.ToString("dd-MM-yyyy"));
    if ((scheduleInfo.isPlaceholder || scheduleInfo.CompetitionType != eCompetitionType.Friendly ? 0 : (scheduleInfo.Date.Date > Game.instance.CurrentDate.Date ? 1 : 0)) != 0 && this.isUserClub)
      this.CreateFriendlyFixtureCell(scheduleInfo, cell);
    else if (!scheduleInfo.isPlaceholder)
    {
      this.CreateMatchDayCell(scheduleInfo, cell);
    }
    else
    {
      if (cell.HasChild)
        return;
      this.CreateCompetitionPlaceholderCell(scheduleInfo, cell);
    }
  }

  private void CreateFriendlyFixtureCell(FixtureScheduleInfo fixtureInfo, CalendarCell cell)
  {
    CancelFriendlyCell cancelFriendlyCell = UnityEngine.Object.Instantiate<CancelFriendlyCell>(this.prefabFriendlyCancel, cell.transform);
    cancelFriendlyCell.Populate(cell.CellId, this.teamID, fixtureInfo.Fixture);
    cancelFriendlyCell.AssignCalendarParent(this);
    if (!this.omittedTeams.Contains(fixtureInfo.OpponentID))
      this.omittedTeams.Add(fixtureInfo.OpponentID);
    cell.HasChild = true;
  }

  private void CreateMatchDayCell(FixtureScheduleInfo fixtureInfo, CalendarCell cell)
  {
    MatchDayCell matchDayCell = UnityEngine.Object.Instantiate<MatchDayCell>(this.prefabMatchDay, cell.transform);
    matchDayCell.Populate(fixtureInfo, this.teamID);
    matchDayCell.AssignCalendarParent(this);
    cell.HasChild = true;
  }

  private void CreateCompetitionPlaceholderCell(FixtureScheduleInfo fixtureInfo, CalendarCell cell)
  {
    MatchDayCell matchDayCell = UnityEngine.Object.Instantiate<MatchDayCell>(this.prefabMatchDay, cell.transform);
    matchDayCell.PopulatePlaceholder(fixtureInfo);
    matchDayCell.AssignCalendarParent(this);
    cell.HasChild = true;
    List<Button> leagueButtons = new List<Button>()
    {
      matchDayCell.transform.GetComponent<Button>()
    };
    CalendarScheduleSetup.SetButtonListenersForCompetitionPormptScreens(fixtureInfo, leagueButtons);
  }

  private CalendarCell GetCell(string cellId)
  {
    for (int index = 0; index < this.cells.Count; ++index)
    {
      if (this.cells[index].CellId == cellId)
        return this.cells[index];
    }
    return (CalendarCell) null;
  }

  private int GetCellIndex(DayOfWeek dayOfWeek) => (int) (dayOfWeek + 6) % 7;
}
