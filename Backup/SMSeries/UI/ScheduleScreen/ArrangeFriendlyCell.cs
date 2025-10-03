// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ScheduleScreen.ArrangeFriendlyCell
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.ScheduleScreen;

public class ArrangeFriendlyCell : FixtureCell
{
  [SerializeField]
  private Button button;
  private Continent clubContinentId;
  private short teamID;
  private List<short> omittedTeams = new List<short>();
  private string cellName;

  private void OnEnable()
  {
    EventManager.Instance.Subscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnUserArrangedFriendly));
  }

  private void OnDisable()
  {
    EventManager.Instance.Unsubscribe<OnFriendlyArrangedEvent>(new Action<OnFriendlyArrangedEvent>(this.OnUserArrangedFriendly));
  }

  private void OnUserArrangedFriendly(OnFriendlyArrangedEvent eventArgs)
  {
    if (!(eventArgs.Fixture.Time.ToString("dd-MM-yyyy") == this.cellName))
      return;
    UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  public void Populate(string cellName, short teamID, List<short> omittedTeams)
  {
    this.clubContinentId = Game.CurrentUserClubData.Country.ContinentId;
    this.teamID = teamID;
    this.cellName = cellName;
    this.omittedTeams = omittedTeams;
    this.button.onClick.RemoveAllListeners();
    this.button.onClick.AddListener(new UnityAction(this.OnClickArangeFriendly));
  }

  private void OnClickArangeFriendly()
  {
    ModalController.Instance().ShowClubPickerToSelectOpponent(this.clubContinentId, this.omittedTeams, new Action<short>(this.OnClubSelected));
  }

  private void OnClubSelected(short teamID)
  {
    ModalController.Instance().CloseAllModals();
    this.ArrangeFriendly(teamID, this.cellName);
  }

  private void ArrangeFriendly(short pickedClubId, string cellName)
  {
    bool flag = true;
    DateTime dateTime = DateTime.ParseExact(cellName, "dd-MM-yyyy", (IFormatProvider) CultureInfo.InvariantCulture);
    int num = dateTime.DayOfWeek == DayOfWeek.Wednesday ? 20 : 15;
    dateTime = dateTime.AddHours((double) num);
    if (!this.CanOverwriteFixture(Game.instance.g_season.Schedule.GetFixtureForClubOnDate(dateTime, pickedClubId)))
    {
      Helpers.ShowToast(Translation.GetText("opponent-unavailable-on-date"));
      flag = false;
    }
    if (!flag)
      return;
    EventManager.Instance.Trigger<OnFriendlyArrangedEvent>(new OnFriendlyArrangedEvent(PreSeason.CreateFixture(Game.CurrentUserClubAssociationID, this.teamID, pickedClubId, dateTime)));
    this.LogArrangeFriendlyTrackingEvent();
  }

  private bool CanOverwriteFixture(Fixture fixture)
  {
    if (fixture != (Fixture) null)
    {
      if (fixture.competitiontype == eCompetitionType.Friendly)
      {
        Game.instance.g_season.Schedule.RemoveFixture(fixture, fixture.Time);
      }
      else
      {
        Helpers.ShowToast(Translation.GetText("opponent-unavailable-on-date"));
        return false;
      }
    }
    return true;
  }

  private void LogArrangeFriendlyTrackingEvent()
  {
    AnalyticsController.LogEvent("arrangeFriendly", "saveID", FirebaseEventParam.GetsaveUIDParamValue());
  }
}
