// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.EndOfSeasonScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.ManagerScreen.Board;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class EndOfSeasonScreen : MonoBehaviour
{
  [SerializeField]
  private SquadOverviewPanel squadOverviewPanel;
  [SerializeField]
  private GameObject playerOfTheYearPanel;
  [SerializeField]
  private PlayerCard playerCard;
  [SerializeField]
  private SeasonStatsPanel seasonStatsPanel;
  [SerializeField]
  private BoardScreen boardScreen;
  [SerializeField]
  private Button continueButton;
  [Header("Team Of The Season")]
  [SerializeField]
  private CountryDropdown countryDropdown;
  [SerializeField]
  private LeagueDropdown leagueDropdown;
  [SerializeField]
  private TeamOfTheDurationModal teamOfTheYearScreen;
  private List<ChosenLeague> validLeagues = new List<ChosenLeague>();

  public static EndOfSeasonData Data { get; set; }

  private void Start()
  {
    this.continueButton.onClick.AddListener(new UnityAction(this.OnClickContinueButton));
    Club club = Game.clubData(Game.instance.CurrentManagedClubId);
    this.squadOverviewPanel.Populate(club.ID, GameMode.Club, club.squad);
    this.DrawPlayerOfTheYear(club);
    this.seasonStatsPanel.Populate(EndOfSeasonScreen.Data);
    this.PopulateTeamOfTheSeason(club);
    this.boardScreen.SetData(EndOfSeasonScreen.Data.Objectives, true);
  }

  private void DrawPlayerOfTheYear(Club club)
  {
    if (Game.instance.CurrentManagedClub.PlayerOfTheYearId != -1)
      this.playerCard.Populate(Game.playerData(Game.instance.CurrentManagedClub.PlayerOfTheYearId));
    else
      this.playerOfTheYearPanel.SetActive(false);
  }

  private void PopulateTeamOfTheSeason(Club club)
  {
    this.countryDropdown.Populate(Game.instance.ChosenCountries, club.AssociationId);
    this.countryDropdown.OnValueChanged += new Action<CountryAssociationID>(this.OnCountryDropdownValueChanged);
    this.UpdateLeagueOptions(club.AssociationId, club.LeagueID);
    this.leagueDropdown.OnValueChanged += new Action<ChosenLeague>(this.OnLeagueDropdownValueChanged);
  }

  private void OnClickContinueButton() => global::UI.GetInstance().ContinueButtonClick(this.continueButton);

  private void OnCountryDropdownValueChanged(CountryAssociationID countryAssociationID)
  {
    this.UpdateLeagueOptions(countryAssociationID);
  }

  private void UpdateLeagueOptions(
    CountryAssociationID countryAssociationID,
    eLeagueDataId defaultSelectedLeague = eLeagueDataId.NoLeague)
  {
    this.validLeagues.Clear();
    bool flag = false;
    if (countryAssociationID != CountryAssociationID.NoAssociation)
    {
      for (int index = 0; index < Game.instance.g_season.Leagues.Count; ++index)
      {
        ChosenLeague league = Game.instance.g_season.Leagues[index];
        if (league.AssocID == countryAssociationID)
        {
          this.validLeagues.Add(league);
          if (league.LeagueDataID == defaultSelectedLeague)
          {
            this.teamOfTheYearScreen.PopulateTeamOfTheYear(league.LeagueDataID);
            flag = true;
          }
          else if (!flag)
          {
            this.teamOfTheYearScreen.PopulateTeamOfTheYear(league.LeagueDataID);
            flag = true;
          }
        }
      }
    }
    this.leagueDropdown.Populate(this.validLeagues, defaultSelectedLeague);
  }

  private void OnLeagueDropdownValueChanged(ChosenLeague league)
  {
    this.teamOfTheYearScreen.PopulateTeamOfTheYear(league.LeagueDataID);
  }
}
