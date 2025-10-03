// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.TeamScreen.LineUp.LineUpScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.TeamScreen.LineUp;

public class LineUpScreen : MonoBehaviour
{
  [SerializeField]
  private PlayerCard topPlayer;
  [SerializeField]
  private TeamInfoPanel teamInfoPanel;
  [SerializeField]
  private TeamNewsPanel teamNewsPanel;
  [SerializeField]
  private FormationGrid formationGrid;
  [Header("Game Mode & Team")]
  [SerializeField]
  private bool displayUserClub;
  [SerializeField]
  private GameMode gameMode;

  private void OnEnable()
  {
    if (!this.displayUserClub)
      return;
    this.PopulateOpposition(Game.instance.GetManagedTeamIDForMode(this.gameMode));
  }

  private void PopulateOpposition(short managedTeamID)
  {
    this.PopulateTeam(FixtureListHelpers.GetNextFixtureForTeam(managedTeamID, this.gameMode).fixture.OpponentId(managedTeamID));
  }

  public void Populate(short teamID) => this.PopulateTeam(teamID);

  private void PopulateTeam(short teamID)
  {
    if (this.gameMode == GameMode.Club)
      this.PopulateClub(teamID);
    else
      this.PopulateInternational(teamID);
  }

  private void PopulateClub(short teamID)
  {
    Club club = Game.clubData(teamID);
    this.topPlayer.Populate(club.squad.BestPlayer());
    this.teamInfoPanel.Populate(club);
    this.PopulateFormation(club);
    SquadReportData squadReportData = club.SquadReportData;
    this.teamNewsPanel.Populate(squadReportData.InjuredPlayers, squadReportData.SuspendedPlayers);
  }

  private void PopulateInternational(short teamID)
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam((int) teamID);
    this.topPlayer.Populate(internationalTeam.Squad.BestPlayer());
    this.teamInfoPanel.Populate(internationalTeam);
    this.PopulateFormation(internationalTeam);
    this.teamNewsPanel.Populate(internationalTeam.Squad.GetInjuredPlayers(), internationalTeam.GetSuspendedPlayers());
  }

  private void PopulateFormation(Club club)
  {
    Team team = new Team()
    {
      teamID = club.ID,
      TeamType = 0
    };
    club.SquadHealthCheck();
    byte teamFormation = club.TeamFormation;
    team.PickClubTeam(club, (int) teamFormation, 0, eCompetitionType.League, (CompetitionID) club.LeagueID, false);
    this.formationGrid.Populate(FormationData.Formations[(int) teamFormation]);
    this.PopulatePlayerCards(this.formationGrid.Players, team.lineup);
  }

  private void PopulateFormation(InternationalTeam internationalTeam)
  {
    Team team = new Team()
    {
      teamID = (short) internationalTeam.AssociationID,
      TeamType = 1
    };
    int formationId = internationalTeam.FormationID;
    Team.PickInternationalTeam(team, formationId, 0, eCompetitionType.None, CompetitionID.None);
    this.formationGrid.Populate(FormationData.Formations[formationId]);
    this.PopulatePlayerCards(this.formationGrid.Players, team.lineup);
  }

  private void PopulatePlayerCards(List<Transform> players, int[] lineup)
  {
    for (int index = 0; index < players.Count; ++index)
      players[index].GetComponent<MatchPreviewPlayer>().Populate(lineup[index]);
  }
}
