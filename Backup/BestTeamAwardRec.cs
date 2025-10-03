// Decompiled with JetBrains decompiler
// Type: BestTeamAwardRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class BestTeamAwardRec
{
  [PrimaryKey]
  [AutoIncrement]
  public int Id { get; set; }

  public string SeasonId { get; set; }

  public int MonthId { get; set; }

  public int CompetitionId { get; set; }

  public int CompetitionType { get; set; }

  public int PlayerId01 { get; set; }

  public short ClubId01 { get; set; }

  public float playerAvg01 { get; set; }

  public int PlayerId02 { get; set; }

  public short ClubId02 { get; set; }

  public float playerAvg02 { get; set; }

  public int PlayerId03 { get; set; }

  public short ClubId03 { get; set; }

  public float playerAvg03 { get; set; }

  public int PlayerId04 { get; set; }

  public short ClubId04 { get; set; }

  public float playerAvg04 { get; set; }

  public int PlayerId05 { get; set; }

  public short ClubId05 { get; set; }

  public float playerAvg05 { get; set; }

  public int PlayerId06 { get; set; }

  public short ClubId06 { get; set; }

  public float playerAvg06 { get; set; }

  public int PlayerId07 { get; set; }

  public short ClubId07 { get; set; }

  public float playerAvg07 { get; set; }

  public int PlayerId08 { get; set; }

  public short ClubId08 { get; set; }

  public float playerAvg08 { get; set; }

  public int PlayerId09 { get; set; }

  public short ClubId09 { get; set; }

  public float playerAvg09 { get; set; }

  public int PlayerId10 { get; set; }

  public short ClubId10 { get; set; }

  public float playerAvg10 { get; set; }

  public int PlayerId11 { get; set; }

  public short ClubId11 { get; set; }

  public float playerAvg11 { get; set; }

  internal void PackPlayers(BestTeamDictionary team)
  {
    this.PlayerId01 = team[1].List[0].playerId;
    this.ClubId01 = team[1].List[0].clubId;
    this.playerAvg01 = team[1].List[0].playerAvg;
    this.PlayerId02 = team[Constants.DefenceLeftMask].List[0].playerId;
    this.ClubId02 = team[Constants.DefenceLeftMask].List[0].clubId;
    this.playerAvg02 = team[Constants.DefenceLeftMask].List[0].playerAvg;
    this.PlayerId03 = team[4].List[0].playerId;
    this.ClubId03 = team[4].List[0].clubId;
    this.playerAvg03 = team[4].List[0].playerAvg;
    this.PlayerId04 = team[4].List[1].playerId;
    this.ClubId04 = team[4].List[1].clubId;
    this.playerAvg04 = team[4].List[1].playerAvg;
    this.PlayerId05 = team[Constants.DefenceRightMask].List[0].playerId;
    this.ClubId05 = team[Constants.DefenceRightMask].List[0].clubId;
    this.playerAvg05 = team[Constants.DefenceRightMask].List[0].playerAvg;
    this.PlayerId06 = team[Constants.MidfieldLeftMask].List[0].playerId;
    this.ClubId06 = team[Constants.MidfieldLeftMask].List[0].clubId;
    this.playerAvg06 = team[Constants.MidfieldLeftMask].List[0].playerAvg;
    this.PlayerId07 = team[Constants.MidfieldCentreMask].List[0].playerId;
    this.ClubId07 = team[Constants.MidfieldCentreMask].List[0].clubId;
    this.playerAvg07 = team[Constants.MidfieldCentreMask].List[0].playerAvg;
    this.PlayerId08 = team[Constants.MidfieldCentreMask].List[1].playerId;
    this.ClubId08 = team[Constants.MidfieldCentreMask].List[1].clubId;
    this.playerAvg08 = team[Constants.MidfieldCentreMask].List[1].playerAvg;
    this.PlayerId09 = team[Constants.MidfieldRightMask].List[0].playerId;
    this.ClubId09 = team[Constants.MidfieldRightMask].List[0].clubId;
    this.playerAvg09 = team[Constants.MidfieldRightMask].List[0].playerAvg;
    this.PlayerId10 = team[Constants.ForwardCentreMask].List[0].playerId;
    this.ClubId10 = team[Constants.ForwardCentreMask].List[0].clubId;
    this.playerAvg10 = team[Constants.ForwardCentreMask].List[0].playerAvg;
    this.PlayerId11 = team[Constants.ForwardCentreMask].List[1].playerId;
    this.ClubId11 = team[Constants.ForwardCentreMask].List[1].clubId;
    this.playerAvg11 = team[Constants.ForwardCentreMask].List[1].playerAvg;
  }

  internal void UnpackPlayers(PlayerForBestTeamList teamList)
  {
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId01,
      clubId = this.ClubId01,
      playerAvg = this.playerAvg01
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId02,
      clubId = this.ClubId02,
      playerAvg = this.playerAvg02
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId03,
      clubId = this.ClubId03,
      playerAvg = this.playerAvg03
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId04,
      clubId = this.ClubId04,
      playerAvg = this.playerAvg04
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId05,
      clubId = this.ClubId05,
      playerAvg = this.playerAvg05
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId06,
      clubId = this.ClubId06,
      playerAvg = this.playerAvg06
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId07,
      clubId = this.ClubId07,
      playerAvg = this.playerAvg07
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId08,
      clubId = this.ClubId08,
      playerAvg = this.playerAvg08
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId09,
      clubId = this.ClubId09,
      playerAvg = this.playerAvg09
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId10,
      clubId = this.ClubId10,
      playerAvg = this.playerAvg10
    });
    teamList.Add(new PlayerForBestTeam()
    {
      playerId = this.PlayerId11,
      clubId = this.ClubId11,
      playerAvg = this.playerAvg11
    });
  }
}
