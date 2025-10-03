// Decompiled with JetBrains decompiler
// Type: TransferProfileData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class TransferProfileData
{
  public AverageValue averageAge { get; set; } = new AverageValue();

  public short NumPlayers { get; set; }

  public short NumberPlayersLoanedIn { get; set; }

  public short NumberPlayersLoanedOut { get; set; }

  public TransferProfileItem SquadProfile { get; set; } = new TransferProfileItem();

  public TransferProfileItem Top25Profile { get; set; } = new TransferProfileItem();

  public TransferProfileItem FirstTeamProfile { get; set; } = new TransferProfileItem();

  public RatingBandingGroup RatingBandingGroup { get; set; } = new RatingBandingGroup();

  public void Reset()
  {
    this.averageAge.Reset();
    this.NumPlayers = (short) 0;
    this.NumberPlayersLoanedIn = (short) 0;
    this.NumberPlayersLoanedOut = (short) 0;
    this.FirstTeamProfile.Reset();
    this.SquadProfile.Reset();
    this.Top25Profile.Reset();
    this.RatingBandingGroup.Reset();
  }

  public void AddPlayer(PlayerData playerData, int clubId)
  {
    this.averageAge.Add((int) (short) playerData.Age);
    ++this.NumPlayers;
    if (playerData.IsLoanedToClub(clubId))
      ++this.NumberPlayersLoanedIn;
    else if (playerData.IsLoanedFromClub(clubId))
      ++this.NumberPlayersLoanedOut;
    if (!playerData.IsLoanedFromClub(clubId))
    {
      switch (playerData.SquadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
        case ePlayerSquadStatus.FirstTeam:
          this.FirstTeamProfile.Add(playerData);
          break;
      }
      switch (playerData.SquadStatus)
      {
        case ePlayerSquadStatus.KeyPlayer:
        case ePlayerSquadStatus.FirstTeam:
        case ePlayerSquadStatus.Rotation:
          this.SquadProfile.Add(playerData);
          break;
      }
    }
    this.RatingBandingGroup.addPlayer(playerData);
  }

  public void RemovePlayer(PlayerData playerData)
  {
    --this.NumPlayers;
    this.averageAge.RemoveOne((float) playerData.Age);
    this.RatingBandingGroup.removePlayer(playerData);
  }

  public void CheckGoalkeepers()
  {
    for (short index = 5; index >= (short) 0 && this.RatingBandingGroup.ratingBandings[(int) index].numKeepers != (byte) 1; --index)
    {
      if (this.RatingBandingGroup.ratingBandings[(int) index].numKeepers > (byte) 1)
      {
        if (index == (short) 0)
          break;
        --this.RatingBandingGroup.ratingBandings[(int) index].numKeepers;
        ++this.RatingBandingGroup.ratingBandings[(int) index - 1].numKeepers;
        break;
      }
    }
  }
}
