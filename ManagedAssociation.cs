// Decompiled with JetBrains decompiler
// Type: ManagedAssociation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ManagedAssociation
{
  private const int MaxSquadInjuries = 3;
  private const int MaxSquadSuspensions = 3;
  private const int LowDefendersWarningNum = 8;
  private const int LowMidfieldersWarningNum = 8;
  private const int LowForwardsWarningNum = 3;

  internal CountryAssociationID AssociationID { get; set; } = CountryAssociationID.NoAssociation;

  internal InternationalTeam Data => Game.instance.g_InternationalTeam[this.AssociationID];

  public Dictionary<int, InternationalPlayerStatusInfo> PlayerStatus { get; set; } = new Dictionary<int, InternationalPlayerStatusInfo>();

  public bool RequiresSquadSelection { get; set; }

  internal cTactics CurrentTactics { get; set; } = new cTactics(true);

  public bool AssignedInitialTactics { get; set; }

  internal void Init(CountryAssociationID teamID)
  {
    this.AssociationID = teamID;
    this.InitPlayerStatusInfo();
    this.CurrentTactics.inst.formationid = TacticsController.GetInstance().GetValidFormation((byte) this.Data.FormationID);
    Team team = Game.instance.g_tm[0];
    team.teamID = (short) teamID;
    team.TeamType = 1;
    team.aim = 1;
    Team.PickInternationalTeam(team, (int) this.CurrentTactics.inst.formationid, 0, eCompetitionType.None, CompetitionID.None);
    Team.PickInternationalTactics(team, 0, false, 0);
    for (int index = 0; index < 18; ++index)
      this.CurrentTactics.lineUp[index] = team.lineup[index];
    for (int index = 0; index < 11; ++index)
    {
      this.CurrentTactics.inst.plyrinst[index] = 0;
      this.CurrentTactics.inst.playerRoles[index] = new cTactics.TacticsRole(0);
    }
    cTactics currentTactics = this.CurrentTactics;
    currentTactics.inst.tacklingstyle.value = team.tacklingstyle;
    currentTactics.inst.mentality.value = team.mentality;
    currentTactics.inst.passingstyleid.value = team.passingstyleid;
    currentTactics.inst.attackingstyle.value = team.attackingstyle;
    currentTactics.inst.tempoid.value = team.tempoid;
    currentTactics.inst.pressingid.value = team.pressingid;
    currentTactics.inst.counterattack = team.counterattack;
    currentTactics.inst.menbehindball = team.menbehindball;
    currentTactics.inst.tightmarking = team.tightmarking;
    currentTactics.inst.playoffside = team.playoffside;
    currentTactics.inst.useplaymaker = team.useplaymaker;
    currentTactics.inst.usetargetman = team.usetargetman;
    currentTactics.inst.captain.value = team.captain;
    currentTactics.inst.penaltytaker.value = team.penaltytaker;
    currentTactics.inst.deadballtakerleft.value = team.deadballtakerleft;
    currentTactics.inst.deadballtakerright.value = team.deadballtakerleft;
    currentTactics.inst.cornertakerleft.value = team.cornertakerleft;
    currentTactics.inst.cornertakerright.value = team.cornertakerleft;
    currentTactics.inst.captainid = this.CurrentTactics.lineUp[(int) this.CurrentTactics.inst.captain.value];
    currentTactics.inst.penaltytakerid = currentTactics.lineUp[(int) currentTactics.inst.penaltytaker.value];
    currentTactics.inst.deadballtakerleftid = currentTactics.lineUp[(int) currentTactics.inst.deadballtakerleft.value];
    currentTactics.inst.deadballtakerrightid = currentTactics.lineUp[(int) currentTactics.inst.deadballtakerright.value];
    currentTactics.inst.cornertakerleftid = currentTactics.lineUp[(int) currentTactics.inst.cornertakerleft.value];
    currentTactics.inst.cornertakerrightid = currentTactics.lineUp[(int) currentTactics.inst.cornertakerright.value];
    currentTactics.inst.width.value = team.width;
    currentTactics.inst.creativity.value = team.creativity;
    currentTactics.inst.backline.value = team.backline;
    currentTactics.inst.attforwards.value = team.attforwards;
    currentTactics.inst.attmidfielders.value = team.attmidfielders;
    currentTactics.inst.attwingers.value = team.attwingers;
    currentTactics.inst.attbuildupplay.value = team.attbuildUpPlay;
    currentTactics.inst.workrateid.value = team.workrate;
    currentTactics.inst.timewasting.value = team.timeWasting;
    currentTactics.inst.sweeperKeeper = team.sweeperKeeper;
    currentTactics.inst.formationFluidityid.value = team.formationFluidity;
  }

  private void InitPlayerStatusInfo()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) this.Data.Squad.Players)
    {
      InternationalPlayerStatusInfo playerStatusInfo = new InternationalPlayerStatusInfo();
      playerStatusInfo.Init(player.Id);
      this.PlayerStatus.Add(player.Id, playerStatusInfo);
    }
  }

  internal void AddPlayer(PlayerData playerData)
  {
    if (this.PlayerStatus.ContainsKey(playerData.Id))
      return;
    InternationalPlayerStatusInfo playerStatusInfo = new InternationalPlayerStatusInfo();
    playerStatusInfo.Init(playerData.Id);
    this.PlayerStatus.Add(playerData.Id, playerStatusInfo);
  }

  internal void SetFitness(PlayerData playerData, float fitness)
  {
    this.PlayerStatus[playerData.Id].Fitness = (byte) fitness;
  }

  internal void Process()
  {
    this.Validate();
    foreach (KeyValuePair<int, InternationalPlayerStatusInfo> playerStatu in this.PlayerStatus)
    {
      InternationalPlayerStatusInfo playerStatusInfo = playerStatu.Value;
      playerStatusInfo.Cohesion.AlterBoostAmount(-0.14f);
      playerStatusInfo.ProcessFitness();
    }
  }

  internal bool ConfirmSquadSelection()
  {
    if (!this.IsValidSquadSelection())
      return false;
    this.RequiresSquadSelection = false;
    this.SendSquadConfirmedMessage();
    return true;
  }

  internal void SendSquadConfirmedMessage()
  {
    CompetitionID managedAssociation = Competition.GetNextOrCurrentCompetitionIDForManagedAssociation();
    if (managedAssociation == CompetitionID.None)
      return;
    string name = InternationalController.Instance.ManagedAssociation.Data.Name;
    MessageManager.InternationalSquadConfirmed(managedAssociation, name);
  }

  internal bool IsValidSquadSelection() => this.GetSquadSelectionErrors().Count == 0;

  internal List<SquadValidationError> GetSquadSelectionErrors()
  {
    List<SquadValidationError> squadSelectionErrors = new List<SquadValidationError>();
    InternationalTeam data = this.Data;
    Fixture nextFixure = data.NextFixure;
    int actual1 = 0;
    int actual2 = 0;
    int actual3 = 0;
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) data.Squad.Players)
    {
      if (player.IsGoalKeeper)
        ++actual1;
      if (player.IsInjured)
        ++actual2;
      if (nextFixure != (Fixture) null && player.IsSuspendedInternational(nextFixure.competitiontype, nextFixure.CompetitionID))
        ++actual3;
    }
    if (actual1 < 3)
      squadSelectionErrors.Add(new SquadValidationError(SquadErrorCode.NotEnoughKeepers, 3, actual1));
    if (data.Squad.Players.Count < 25)
      squadSelectionErrors.Add(new SquadValidationError(SquadErrorCode.NotEnoughPlayers, 25, data.Squad.Players.Count));
    if (actual2 > 3)
      squadSelectionErrors.Add(new SquadValidationError(SquadErrorCode.TooManyInjuredPlayers, 3, actual2));
    if (actual3 > 3)
      squadSelectionErrors.Add(new SquadValidationError(SquadErrorCode.TooManySuspendedPlayers, 3, actual3));
    return squadSelectionErrors;
  }

  public List<SquadValidationWarning> GetSquadSelectionWarnings()
  {
    List<SquadValidationWarning> selectionWarnings = new List<SquadValidationWarning>();
    InternationalTeam data = this.Data;
    int numDefenders = data.Squad.NumDefenders;
    if (numDefenders < 8)
      selectionWarnings.Add(new SquadValidationWarning(SquadWarningCode.LowOnDefenders, 8, numDefenders));
    int numMidfielders = data.Squad.NumMidfielders;
    if (numMidfielders < 8)
      selectionWarnings.Add(new SquadValidationWarning(SquadWarningCode.LowOnMidfielders, 8, numMidfielders));
    int numForwards = data.Squad.NumForwards;
    if (numForwards < 3)
      selectionWarnings.Add(new SquadValidationWarning(SquadWarningCode.LowOnForwards, 3, numForwards));
    return selectionWarnings;
  }

  internal void RebuildPlayerStatusAfterAISquadBuild()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.GetInternationalTeam(this.AssociationID).Squad.Players)
    {
      if (!this.PlayerStatus.ContainsKey(player.Id))
        this.AddPlayer(player);
    }
  }

  private void Validate()
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.instance.g_InternationalTeam[this.AssociationID].Squad.Players)
      ;
    this.RemoveInvalidPlayerStatuses();
  }

  private void RemoveInvalidPlayerStatuses()
  {
    PlayerSquad squad = Game.instance.g_InternationalTeam[this.AssociationID].Squad;
    List<int> intList = new List<int>();
    foreach (int key in this.PlayerStatus.Keys)
    {
      if (!squad.Players.Contains(Game.playerData(key)) && !((IEnumerable<int>) this.CurrentTactics.lineUp).Contains<int>(key))
        intList.Add(key);
    }
    foreach (int key in intList)
      this.PlayerStatus.Remove(key);
  }
}
