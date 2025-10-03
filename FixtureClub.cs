// Decompiled with JetBrains decompiler
// Type: FixtureClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class FixtureClub
{
  public short clubId { get; set; }

  public short managerId { get; set; }

  public byte possession { get; set; }

  public byte shotsongoal { get; set; }

  public byte shotsontarget { get; set; }

  public byte corners { get; set; }

  public byte formationId { get; set; }

  public FixturePlayer[] playerFixtureData { get; set; } = new FixturePlayer[18];

  public FixtureClub()
  {
    for (int index = 0; index < 18; ++index)
      this.playerFixtureData[index] = new FixturePlayer();
  }

  public bool Contains(int _PlayerId)
  {
    bool flag = false;
    foreach (FixturePlayer fixturePlayer in this.playerFixtureData)
    {
      if (fixturePlayer.Id == _PlayerId)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  public bool IsUserClub => (int) this.clubId == (int) Game.instance.CurrentManagedClubId;

  public void UpdateStats(byte _Posession, byte _ShotsOnGoal, byte _ShotsOnTarget, byte _Corners)
  {
    this.possession = _Posession;
    this.shotsongoal = _ShotsOnGoal;
    this.shotsontarget = _ShotsOnTarget;
    this.corners = _Corners;
  }

  public int TeamPosition(int playerId)
  {
    int num = -1;
    for (int index = 0; index < 18; ++index)
    {
      if (this.playerFixtureData[index].Id == playerId)
      {
        num = index;
        break;
      }
    }
    return num;
  }

  internal void AddToSQL(int _FixtureId, int _competitionId)
  {
    Game.instance.sqLiteService.AddFixtureClubToSQL(this, _FixtureId, _competitionId);
  }

  public void RestoreFromSQL(
    int _fixtureId,
    FixtureClubRec clubRecord,
    FixtureClubStatsRec clubStatsRecord)
  {
    this.clubId = clubRecord.ClubId;
    this.managerId = clubStatsRecord.managerId;
    this.possession = clubStatsRecord.possession;
    this.shotsongoal = clubStatsRecord.shotsongoal;
    this.shotsontarget = clubStatsRecord.shotsontarget;
    this.corners = clubStatsRecord.corners;
    this.formationId = clubStatsRecord.formationId;
    clubRecord.CopyTo(this.playerFixtureData);
  }
}
