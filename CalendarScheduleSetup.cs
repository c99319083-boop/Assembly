// Decompiled with JetBrains decompiler
// Type: CalendarScheduleSetup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.CompetitionScreen;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public static class CalendarScheduleSetup
{
  public static List<FixtureScheduleInfo> LoadTeamScheduleWithPlaceholders(
    short clubID,
    bool placeholdersForClubOnly)
  {
    List<FixtureScheduleInfo> schedule = Game.clubData(clubID).Schedule;
    if (Game.clubData(clubID).AssociationId == CountryAssociationID.USA)
    {
      if (placeholdersForClubOnly)
      {
        if (MLSPlayoffs.Instance.isMLSPlayoffsActive && MLSPlayoffs.Instance.clubsInPlayoffsList.Contains((int) clubID) || !MLSPlayoffs.Instance.isMLSPlayoffsActive && !MLSPlayoffs.Instance.isMLSPlayoffsFinished)
          schedule.AddRange((IEnumerable<FixtureScheduleInfo>) MLSPlayoffs.Instance.GetPlaceholderFixtures());
      }
      else
        schedule.AddRange((IEnumerable<FixtureScheduleInfo>) MLSPlayoffs.Instance.GetPlaceholderFixtures());
    }
    schedule.AddRange((IEnumerable<FixtureScheduleInfo>) CalendarScheduleSetup.ConvertRoundDataToScheduleObjects(placeholdersForClubOnly));
    return schedule.OrderBy<FixtureScheduleInfo, DateTime>((Func<FixtureScheduleInfo, DateTime>) (x => x.Date)).ToList<FixtureScheduleInfo>();
  }

  private static List<FixtureScheduleInfo> ConvertRoundDataToScheduleObjects(
    bool placeholdersForClubOnly)
  {
    List<FixtureScheduleInfo> scheduleObjects = new List<FixtureScheduleInfo>();
    foreach (RoundData roundData in Schedule.GetDomesticAndContinentalRoundsDataForManagedClub(placeholdersForClubOnly))
      scheduleObjects.AddRange((IEnumerable<FixtureScheduleInfo>) CalendarScheduleSetup.AssignPlaceHolderAsClubScheduleInfo(roundData));
    return scheduleObjects;
  }

  private static List<FixtureScheduleInfo> AssignPlaceHolderAsClubScheduleInfo(RoundData roundData)
  {
    List<FixtureScheduleInfo> fixtureScheduleInfoList = new List<FixtureScheduleInfo>();
    foreach (DateTime date in roundData.Dates)
    {
      FixtureScheduleInfo fixtureScheduleInfo = new FixtureScheduleInfo()
      {
        Date = date,
        Fixture = new Fixture()
        {
          competitiontype = roundData.CompetitionType
        },
        CompetitionID = roundData.CompetitionID,
        Played = false,
        isPlaceholder = true
      };
      string roundName = roundData.RoundName;
      fixtureScheduleInfo.CompetitionName = string.IsNullOrEmpty(roundData.RoundName) || roundData.CompetitionType == eCompetitionType.Cup ? roundData.RoundName.ToUpper() : Translation.GetText(roundName).ToUpper();
      fixtureScheduleInfoList.Add(fixtureScheduleInfo);
    }
    return fixtureScheduleInfoList;
  }

  public static Color SetRowColourBasedOnResult(Fixture fixture, int viewingClubId)
  {
    switch (fixture.GetFixtureResultForTeam((short) viewingClubId))
    {
      case Fixture.FixtureResult.Win:
        return Helpers.HexToColour("0ac550");
      case Fixture.FixtureResult.Lose:
        return Helpers.HexToColour("b24026");
      default:
        return Helpers.HexToColour("0085F7");
    }
  }

  public static void SetButtonListenersForCompetitionPormptScreens(
    FixtureScheduleInfo scheduleItem,
    List<Button> leagueButtons)
  {
    foreach (Button leagueButton in leagueButtons)
    {
      if (scheduleItem.CompetitionType == eCompetitionType.League)
        leagueButton.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(77)));
      else if (scheduleItem.CompetitionType == eCompetitionType.Continental)
        leagueButton.onClick.AddListener((UnityAction) (() => global::UI.GetInstance().ChangeScreen(82, (object) new CompetitionScreenAutoSelectData(scheduleItem.CompetitionID, false))));
      else if (scheduleItem.CompetitionType == eCompetitionType.Cup)
        leagueButton.onClick.AddListener((UnityAction) (() =>
        {
          Cup cupFromId = Game.instance.g_season.GetCupFromID(scheduleItem.CompetitionID);
          global::UI.GetInstance().ChangeScreen(79, (object) new CompetitionScreenAutoSelectData(cupFromId.AssocID, cupFromId.CupDataID));
        }));
    }
  }
}
