// Decompiled with JetBrains decompiler
// Type: PlayerClubCareerStatsManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class PlayerClubCareerStatsManager : PlayerCareerStatsManager
{
  public static PlayerClubCareerStatsManager instance { get; set; }

  public static PlayerClubCareerStatsManager GetInstance()
  {
    if (PlayerClubCareerStatsManager.instance == null)
      PlayerClubCareerStatsManager.instance = new PlayerClubCareerStatsManager();
    return PlayerClubCareerStatsManager.instance;
  }

  public override void RecordAllPlayerStats(Fixture fix)
  {
    this.fixture = fix;
    this.RecordAllPlayerStats();
    if (!this.fixture.IsPlayed || !this.fixture.IsUserTeamInvolved)
      return;
    this.RecordUserClubPlayerPerformance(this.fixture);
  }

  protected override IPlayerCareerStats GetPlayerCareerStats(int playerId)
  {
    return (IPlayerCareerStats) Game.playerData(playerId).CareerStats;
  }

  protected override short GetPlayerTeamId(int playerId) => Game.playerData(playerId).ClubId;

  private void RecordUserClubPlayerPerformance(Fixture fixture)
  {
    for (int index1 = 0; index1 < fixture.fixtureClubs.Length; ++index1)
    {
      FixtureClub fixtureClub = fixture.fixtureClubs[index1];
      if (fixtureClub.IsUserClub)
      {
        for (int index2 = 0; index2 < 18; ++index2)
        {
          FixturePlayer fixturePlayer = fixtureClub.playerFixtureData[index2];
          if (fixturePlayer.performance != (byte) 0 && fixturePlayer.TimePlayed > (short) 0)
            Game.CurrentUserClub.AddPlayerPerformance(fixturePlayer, fixture);
        }
      }
    }
  }
}
