// Decompiled with JetBrains decompiler
// Type: ME.ClubMatchdayTeamFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;

#nullable disable
namespace ME;

public class ClubMatchdayTeamFactory : MatchdayTeamFactory
{
  private readonly Club club;
  private PlayerData currentPlayer;

  public ClubMatchdayTeamFactory(Club club) => this.club = club;

  protected override void SetTeamInfo(FixtureInformation.TeamData teamInfo)
  {
    int managerId = this.club.GetManagerId();
    teamInfo.clubDataID = this.club.ID;
    teamInfo.name = this.club.Name;
    teamInfo.nameShort = this.club.ShortName;
    teamInfo.manager = managerId > 0 ? ManagerList.GetName(managerId) : string.Empty;
    teamInfo.kitID = this.club.KitID.ToString();
    teamInfo.kitIDAway = this.club.AwayKitID.ToString();
    teamInfo.kitStyle = Club.GetKitStyle(this.club.KitID).ConvertToMatchdayKitStyle();
    teamInfo.kitStyleAway = Club.GetKitStyle(this.club.AwayKitID).ConvertToMatchdayKitStyle();
    teamInfo.colour = this.club.HomeColour1;
    teamInfo.numberColour = this.club.HomeColour2;
    teamInfo.colourAway = this.club.AwayColour1;
    teamInfo.numberColourAway = this.club.AwayColour2;
    teamInfo.isAI = !this.club.IsUserManaged;
    teamInfo.sponsorID = teamInfo.isAI ? 0 : Game.instance.managedClub[Game.instance.g_currUser].CurrentSponsor.ID;
    teamInfo.sponsorLogoFile = SponsorUIData.GetLogoFileName(teamInfo.sponsorID);
    teamInfo.logoFilename = this.club.LogoFilename;
  }

  protected override bool IsUserTeam()
  {
    return (int) this.club.ID == (int) Game.instance.CurrentManagedClubId;
  }

  protected override void SetPlayer(PlayerData player) => this.currentPlayer = player;

  protected override byte GetPlayerFitness() => this.currentPlayer.Fitness;

  protected override byte GetPlayerMorale() => this.currentPlayer.Morale;

  protected override PlayerTeamCohesion GetPlayerTeamCohesion()
  {
    return this.currentPlayer.StatusInfo == null ? (PlayerTeamCohesion) null : this.currentPlayer.TeamCohesion;
  }

  protected override byte GetPlayerSquadNumber() => this.currentPlayer.SquadNo;
}
