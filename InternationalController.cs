// Decompiled with JetBrains decompiler
// Type: InternationalController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class InternationalController
{
  public static System.Action OnStartInternationalJob { get; set; }

  public static System.Action OnLeaveInternationalJob { get; set; }

  public static InternationalController Instance => Game.instance.InternationalController;

  public ManagedAssociation ManagedAssociation { get; set; } = new ManagedAssociation();

  public CountryAssociationID CurrentManagedAssociationId => this.ManagedAssociation.AssociationID;

  public InternationalManagerController ManagerController { get; } = new InternationalManagerController();

  public InternationalPlayerController PlayerController { get; } = new InternationalPlayerController();

  public static int AverageInternationalRating
  {
    get
    {
      return (int) Game.instance.g_InternationalTeam.Values.Select<InternationalTeam, int>((Func<InternationalTeam, int>) (x => x.Rating)).ToList<int>().Average();
    }
  }

  public List<InternationalTeam> GetUnmanagedTeams()
  {
    return Game.instance.g_InternationalTeam.Values.Where<InternationalTeam>((Func<InternationalTeam, bool>) (x => x.ManagerID < 0)).ToList<InternationalTeam>();
  }

  public void UserTakeInternationalJob(CountryAssociationID associationId)
  {
    if (Game.instance.ManagesInternationalTeam)
      this.ManagerController.InternationalManagers[Game.instance.ManagerController.UserManager.Id].LeaveTeam();
    this.ManagerController.HiringScheduler.RemoveCountryLookingForManager(associationId);
    this.ManagedAssociation.Init(associationId);
    this.ManagerController.StartJob(Game.instance.ManagerController.UserManager, Game.GetInternationalTeam(associationId));
    Game.instance.g_season.Schedule.UpdateUnplayedFixtureDateForDisplayAndCustomer(Game.instance.CurrentDate);
    Game.instance.ManagedInternationalTeamProfile.AddNewCareerEntry((short) associationId);
    this.TrackInternationalJobAccepted(associationId);
    System.Action internationalJob = InternationalController.OnStartInternationalJob;
    if (internationalJob == null)
      return;
    internationalJob();
  }

  private void TrackInternationalJobAccepted(CountryAssociationID associationId)
  {
    AnalyticsController.LogEvent("internationalAccepted", new Dictionary<string, string>()
    {
      {
        "team",
        Game.instance.g_InternationalTeam[associationId].Name
      },
      {
        "saveID",
        FirebaseEventParam.GetsaveUIDParamValue()
      }
    });
  }

  public void UserLeaveInternationalJob()
  {
    this.ManagedAssociation = new ManagedAssociation();
    Game.instance.ManagedInternationalTeamProfile = new ManagedInternationalTeamProfile();
    UI.SwitchMode(GameMode.Club);
    System.Action internationalJob = InternationalController.OnLeaveInternationalJob;
    if (internationalJob == null)
      return;
    internationalJob();
  }

  public void RetirePlayer(PlayerData playerData)
  {
    CountryAssociationID countryDataId = playerData.CountryDataId;
    InternationalTeam internationalTeam;
    if (!Game.instance.g_InternationalTeam.TryGetValue(countryDataId, out internationalTeam))
      return;
    this.PlayerController.RemovePlayer(playerData);
    if (!internationalTeam.Squad.Players.Contains(playerData))
      return;
    internationalTeam.Squad.RemovePlayer(playerData, eSquadAction.Retired);
  }

  public void RequestSquadConfirmation()
  {
    if (this.CurrentManagedAssociationId == CountryAssociationID.NoAssociation)
      return;
    if (App.instance.DEBUG_TOOLS_PROCESSING)
    {
      if (this.ManagedAssociation.IsValidSquadSelection())
        return;
      this.AutoPickSquad();
    }
    else
    {
      this.ManagedAssociation.RequiresSquadSelection = true;
      GameLoopController.Instance.PauseGameLoopForInternationalSquadConfirmation();
    }
  }

  public bool IsSquadSelectionLocked()
  {
    InternationalTeam internationalTeam = Game.GetInternationalTeam(this.CurrentManagedAssociationId);
    Fixture nextFixure = internationalTeam.NextFixure;
    return ((object) nextFixure == null || internationalTeam.HasEnoughPlayersAvailableForMatch(nextFixure)) && Game.instance.CurrentDate < internationalTeam.SquadSelectionLockedEnd && !this.ManagedAssociation.RequiresSquadSelection;
  }

  public void SquadHealthCheck()
  {
    InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
    if (internationalTeam.HasEnoughPlayersAvailableForMatch(internationalTeam.NextFixure))
      return;
    this.AutoPickSquad();
  }

  public void AutoPickSquad()
  {
    Game.instance.CurrentManagedInternationalTeam.BuildSquad();
    this.ManagedAssociation.RebuildPlayerStatusAfterAISquadBuild();
  }

  public SquadErrorCode TryAddPlayerToTeam(PlayerData playerData)
  {
    PlayerSquad squad = Game.instance.CurrentManagedInternationalTeam.Squad;
    if (this.IsSquadSelectionLocked())
      return SquadErrorCode.SquadSelectionLocked;
    if (squad.Count >= 25)
      return SquadErrorCode.TooManyPlayers;
    if (this.PlayerController.IsRetired(playerData.Id))
      return SquadErrorCode.InternationalRetired;
    AnalyticsController.LogEvent("internationalAddPlayer", "playerID", playerData.Id.ToString());
    this.AddPlayerToTeam(playerData);
    return SquadErrorCode.OK;
  }

  public void AddPlayerToTeam(PlayerData playerData)
  {
    PlayerSquad squad = Game.instance.CurrentManagedInternationalTeam.Squad;
    this.ManagedAssociation.AddPlayer(playerData);
    this.PlayerController.CreatePlayerIfNeeded(playerData.Id);
    PlayerData playerData1 = playerData;
    squad.AddPlayer(playerData1, eSquadAction.Ignore);
  }

  public SquadErrorCode TryRemovePlayerFromTeam(PlayerData playerData)
  {
    PlayerSquad squad = Game.instance.CurrentManagedInternationalTeam.Squad;
    if (this.IsSquadSelectionLocked())
      return SquadErrorCode.SquadSelectionLocked;
    if (squad.Count <= 18)
      return SquadErrorCode.NotEnoughPlayers;
    if (playerData.IsGoalKeeper && squad.Top25PositionCount(PlayerPosition.GK) <= 1)
      return SquadErrorCode.NotEnoughKeepers;
    AnalyticsController.LogEvent("internationalRemovePlayer", "playerID", playerData.Id.ToString());
    this.RemovePlayerFromTeam(playerData);
    return SquadErrorCode.OK;
  }

  public void RemovePlayerFromTeam(PlayerData playerData)
  {
    Game.instance.CurrentManagedInternationalTeam.Squad.RemovePlayer(playerData, eSquadAction.Ignore);
  }
}
