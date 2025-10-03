// Decompiled with JetBrains decompiler
// Type: ME.InternationalMatchdayTeamFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;

#nullable disable
namespace ME;

public class InternationalMatchdayTeamFactory : MatchdayTeamFactory
{
  private readonly InternationalTeam internationalTeam;
  private readonly Team team;
  private InternationalPlayer currentPlayer;

  public InternationalMatchdayTeamFactory(InternationalTeam internationalTeam, Team team)
  {
    this.internationalTeam = internationalTeam;
    this.team = team;
  }

  protected override void SetTeamInfo(FixtureInformation.TeamData teamInfo)
  {
    int managerId = this.internationalTeam.GetManagerId();
    teamInfo.clubDataID = (short) this.internationalTeam.AssociationID;
    teamInfo.name = this.internationalTeam.Name;
    teamInfo.nameShort = this.internationalTeam.ShortName;
    teamInfo.manager = managerId > 0 ? ManagerList.GetName(managerId) : string.Empty;
    teamInfo.kitID = this.internationalTeam.KitID.ToString();
    teamInfo.kitIDAway = this.internationalTeam.AwayKitID.ToString();
    teamInfo.kitStyle = Club.GetKitStyle((short) this.internationalTeam.KitID).ConvertToMatchdayKitStyle();
    teamInfo.kitStyleAway = Club.GetKitStyle((short) this.internationalTeam.AwayKitID).ConvertToMatchdayKitStyle();
    teamInfo.colour = this.internationalTeam.HomeColour1;
    teamInfo.numberColour = this.internationalTeam.HomeColour2;
    teamInfo.colourAway = this.internationalTeam.AwayColour1;
    teamInfo.numberColourAway = this.internationalTeam.AwayColour2;
    teamInfo.isAI = this.internationalTeam.AssociationID != Game.instance.CurrentManagedAssociationId;
    teamInfo.sponsorID = 0;
    teamInfo.sponsorLogoFile = SponsorUIData.GetLogoFileName(teamInfo.sponsorID);
    teamInfo.logoFilename = this.internationalTeam.LogoFilename;
  }

  protected override bool IsUserTeam()
  {
    return this.internationalTeam.AssociationID == Game.instance.CurrentManagedAssociationId;
  }

  protected override void SetPlayer(PlayerData player)
  {
    this.currentPlayer = InternationalController.Instance.PlayerController.CreateOrGetPlayer(player);
  }

  protected override byte GetPlayerFitness() => this.currentPlayer.Fitness;

  protected override byte GetPlayerMorale() => this.currentPlayer.Morale;

  protected override PlayerTeamCohesion GetPlayerTeamCohesion()
  {
    return this.currentPlayer?.Cohesion == null ? (PlayerTeamCohesion) null : this.currentPlayer.Cohesion;
  }

  protected override byte GetPlayerSquadNumber()
  {
    for (int index = 0; index < this.team.lineup.Length; ++index)
    {
      if (this.currentPlayer.ID == this.team.lineup[index])
        return (byte) (index + 1);
    }
    return 0;
  }
}
