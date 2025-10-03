// Decompiled with JetBrains decompiler
// Type: SquadStats
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadStats
{
  public const int SquadSize = 25;
  public float FirstTeamTotalRating;
  public float FirstTeamTotalAge;
  public int FirstTeamNumPlayers;
  public float SquadTotalRating;
  public float SquadTotalAge;
  public int SquadNumPlayers;

  public float AverageFirstTeamRating
  {
    get
    {
      return this.FirstTeamNumPlayers <= 0 ? 0.0f : this.FirstTeamTotalRating / (float) this.FirstTeamNumPlayers;
    }
  }

  public float AverageSquadRating
  {
    get => this.SquadNumPlayers <= 0 ? 0.0f : this.SquadTotalRating / (float) this.SquadNumPlayers;
  }

  public float AverageFirstTeamAge
  {
    get
    {
      return this.FirstTeamNumPlayers <= 0 ? 0.0f : this.FirstTeamTotalAge / (float) this.FirstTeamNumPlayers;
    }
  }

  public float AverageSquadAge
  {
    get => this.SquadNumPlayers <= 0 ? 0.0f : this.SquadTotalAge / (float) this.SquadNumPlayers;
  }

  public void Refresh(PlayerSquad squad)
  {
    this.Reset();
    if (squad.BestLineup.IsSet)
      this.UpdateFirstTeamFromBestLineup(squad.BestLineup);
    else
      this.UpdateFirstTeamFromPlayerList(squad.Players);
    this.UpdateSquadFromPlayerList(squad.Players);
  }

  private void UpdateFirstTeamFromBestLineup(BestLineup bestLineup)
  {
    for (int index = 0; index < 11; ++index)
      this.UpdateFirstTeam(bestLineup.Lineup[index]);
  }

  private void UpdateFirstTeamFromPlayerList(ReadOnlyPlayerList squadPlayers)
  {
    int index1 = squadPlayers.Count - 1;
    for (int index2 = 0; index1 >= 0 && index2 < 11; ++index2)
    {
      this.UpdateFirstTeam(squadPlayers[index1]);
      --index1;
    }
  }

  private void UpdateFirstTeam(PlayerData player)
  {
    this.FirstTeamTotalRating += (float) TransferRatingMapper.MapRatingToTransferRating((int) player.CacheRating, player.Age);
    this.FirstTeamTotalAge += (float) player.Age;
    ++this.FirstTeamNumPlayers;
  }

  private void UpdateSquadFromPlayerList(ReadOnlyPlayerList squadPlayers)
  {
    int index1 = squadPlayers.Count - 1;
    for (int index2 = 0; index1 >= 0 && index2 < 25; ++index2)
    {
      PlayerData squadPlayer = squadPlayers[index1];
      this.SquadTotalRating += (float) TransferRatingMapper.MapRatingToTransferRating((int) squadPlayer.CacheRating, squadPlayer.Age);
      this.SquadTotalAge += (float) squadPlayer.Age;
      ++this.SquadNumPlayers;
      --index1;
    }
  }

  private void Reset()
  {
    this.FirstTeamTotalRating = 0.0f;
    this.FirstTeamTotalAge = 0.0f;
    this.FirstTeamNumPlayers = 0;
    this.SquadTotalRating = 0.0f;
    this.SquadTotalAge = 0.0f;
    this.SquadNumPlayers = 0;
  }
}
