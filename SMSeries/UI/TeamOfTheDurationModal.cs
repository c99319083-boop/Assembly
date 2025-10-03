// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamOfTheDurationModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

#nullable disable
namespace SMSeries.UI;

public class TeamOfTheDurationModal : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI title;
  [SerializeField]
  private List<TeamOfTheDurationPlayer> players;

  public void PopulateTeamOfTheMonth(int month, eLeagueDataId leagueId, string SeasonID = "")
  {
    if (SeasonID == "")
      SeasonID = Game.instance.g_season.SeasonID;
    PlayerForBestTeamList ofTheMonthAwards = LeagueList.FindCurrentLeague(leagueId).GetTeamOfTheMonthAwards(SeasonID, month);
    this.SetTitleMonth(month, leagueId);
    this.DrawPlayers(ofTheMonthAwards);
  }

  public void PopulateTeamOfTheYear(eLeagueDataId leagueId)
  {
    ChosenLeague currentLeague = LeagueList.FindCurrentLeague(leagueId);
    PlayerForBestTeamList teamOfTheYearAwards = currentLeague.GetTeamOfTheYearAwards(Game.instance.g_season.SeasonID);
    if (teamOfTheYearAwards.Count() == 0)
      teamOfTheYearAwards = currentLeague.GetTeamOfTheYearAwards(Season.GetPreviousSeasonID(Game.instance.g_season.SeasonID));
    this.SetTitleYear(leagueId);
    this.DrawPlayers(teamOfTheYearAwards);
  }

  public void PopulateContinentalTeamOfTheYear(CompetitionID competitionID)
  {
    PlayerForBestTeamList teamOfTheYearAwards = Competition.GetTeamOfTheYearAwards(Game.instance.g_season.SeasonID, competitionID);
    this.title.SetText(Translation.GetText("conti-team-year"));
    this.DrawPlayers(teamOfTheYearAwards);
  }

  private void DrawPlayers(PlayerForBestTeamList teamList)
  {
    for (int index = 0; index < this.players.Count; ++index)
    {
      if (index < teamList.Count())
        this.players[index].Populate(teamList[index]);
      this.players[index].gameObject.SetActive(index < teamList.Count());
    }
  }

  private void SetTitleMonth(int month, eLeagueDataId leagueId)
  {
    this.title.SetText($"{Translation.TemplateReplace(Translation.GetText("league-team-month"), new Dictionary<string, string>()
    {
      {
        "League Name",
        LeagueData.GetName(leagueId)
      }
    })} - {new DateTimeFormatInfo().GetMonthName(month)}");
  }

  private void SetTitleYear(eLeagueDataId leagueId)
  {
    this.title.SetText(Translation.TemplateReplace(Translation.GetText("league-team-year"), new Dictionary<string, string>()
    {
      {
        "League Name",
        LeagueData.GetName(leagueId)
      }
    }));
  }
}
