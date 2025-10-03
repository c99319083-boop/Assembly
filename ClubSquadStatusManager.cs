// Decompiled with JetBrains decompiler
// Type: ClubSquadStatusManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubSquadStatusManager
{
  public const int MaxAgeForYouthPlayerStatus = 22;
  private (int Min, int Max) NumKeyPlayers;
  private (int Min, int Max, int MaxTotal) NumFirstTeamPlayers;
  private (int Min, int Max, int MaxTotal) NumRotationPlayers;
  private (int Min, int Max) NumSquadPlayers;
  private int MinSquadGoalKeepers;
  private ReadOnlyPlayerList playersByRatingAsc;
  private int playersByRatingAscIndex;
  private BestLineup bestLineup;
  private ClubSquadStatusProfile squadStatusProfile = new ClubSquadStatusProfile();

  public ClubSquadStatusManager(IClubSquadStatusManagerConfig config)
  {
    this.NumKeyPlayers = config.GetNumKeyPlayers();
    this.NumFirstTeamPlayers = config.GetNumFirstTeamPlayers();
    this.NumRotationPlayers = config.GetNumRotationPlayers();
    this.NumSquadPlayers = config.GetNumSquadPlayers();
    this.MinSquadGoalKeepers = config.GetMinSquadGoalKeepers();
  }

  public ClubSquadStatusProfile CalculatePlayerSquadStatuses(PlayerSquad squad)
  {
    this.Init(squad);
    this.SetKeyPlayers();
    this.SetFirstTeamPlayers();
    this.SetRotationPlayers();
    this.SetBackUpPlayers();
    this.SetRestOfTeamPlayers();
    return this.squadStatusProfile;
  }

  public ePlayerSquadStatus GetProjectedSquadStatusForNewPlayer(
    PlayerSquad squad,
    PlayerData playerData)
  {
    ClubSquadStatusProfile playerSquadStatuses = this.CalculatePlayerSquadStatuses(squad);
    byte ratingQuick = playerData.RatingQuick;
    if ((int) ratingQuick >= playerSquadStatuses.KeyPlayerProfile.MinRating)
      return ePlayerSquadStatus.KeyPlayer;
    if ((int) ratingQuick >= playerSquadStatuses.FirstTeamPlayerProfile.MinRating)
      return ePlayerSquadStatus.FirstTeam;
    if ((int) ratingQuick >= playerSquadStatuses.RotationPlayerProfile.MinRating)
      return ePlayerSquadStatus.Rotation;
    if (!this.IsYoungPlayer(playerData))
      return ePlayerSquadStatus.Backup;
    return !this.IsPotentialFirstTeamPlayer(playerData) ? ePlayerSquadStatus.Youngster : ePlayerSquadStatus.HotProspect;
  }

  private void Init(PlayerSquad squad)
  {
    this.playersByRatingAsc = squad.Players;
    this.playersByRatingAscIndex = this.playersByRatingAsc.Count - 1;
    this.bestLineup = squad.BestLineup;
    this.squadStatusProfile.Reset();
  }

  private void SetKeyPlayers()
  {
    for (; this.playersByRatingAscIndex >= 0; --this.playersByRatingAscIndex)
    {
      PlayerData playerData = this.playersByRatingAsc[this.playersByRatingAscIndex];
      if (!this.QualifiesForStatus(playerData, ePlayerSquadStatus.KeyPlayer, this.NumKeyPlayers))
        break;
      this.SetKeyPlayer(playerData);
    }
  }

  private void SetKeyPlayer(PlayerData playerData)
  {
    this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.KeyPlayer);
  }

  private void SetFirstTeamPlayers()
  {
    if (this.bestLineup.IsSet)
    {
      for (int byRatingAscIndex = this.playersByRatingAscIndex; byRatingAscIndex >= 0; --byRatingAscIndex)
      {
        int id = this.playersByRatingAsc[byRatingAscIndex].Id;
        if (this.bestLineup.Contains(id))
        {
          PlayerData playerData = Game.playerData(id);
          if (this.QualifiesForStatus(playerData, ePlayerSquadStatus.FirstTeam, this.NumFirstTeamPlayers))
            this.SetFirstTeamPlayer(playerData);
          else
            break;
        }
      }
      if (this.squadStatusProfile.GoalKeeperCount != 0)
        return;
      this.SetFirstTeamPlayer(this.bestLineup.Lineup[0]);
    }
    else
    {
      for (; this.playersByRatingAscIndex >= 0; --this.playersByRatingAscIndex)
      {
        PlayerData playerData = Game.playerData(this.playersByRatingAsc[this.playersByRatingAscIndex].Id);
        if (!this.QualifiesForStatus(playerData, ePlayerSquadStatus.FirstTeam, this.NumFirstTeamPlayers))
          break;
        this.SetFirstTeamPlayer(playerData);
      }
    }
  }

  private void SetFirstTeamPlayer(PlayerData playerData)
  {
    this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.FirstTeam);
  }

  private void SetRotationPlayers()
  {
    if (this.bestLineup.IsSet)
    {
      for (int index = 0; index < 11; ++index)
      {
        int id = this.bestLineup.Lineup[index].Id;
        if (this.GetPlayerSquadStatus(id) == ePlayerSquadStatus.None)
          this.SetRotationPlayer(Game.playerData(id));
      }
    }
    for (; this.playersByRatingAscIndex >= 0; --this.playersByRatingAscIndex)
    {
      int id = this.playersByRatingAsc[this.playersByRatingAscIndex].Id;
      if (this.GetPlayerSquadStatus(id) == ePlayerSquadStatus.None)
      {
        PlayerData playerData = Game.playerData(id);
        if (!this.QualifiesForStatus(playerData, ePlayerSquadStatus.Rotation, this.NumRotationPlayers))
          break;
        this.SetRotationPlayer(playerData);
      }
    }
  }

  private void SetRotationPlayer(PlayerData playerData)
  {
    if (playerData.IsGoalKeeper)
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Backup);
    else
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Rotation);
  }

  private void SetBackUpPlayers()
  {
    for (; this.playersByRatingAscIndex >= 0; --this.playersByRatingAscIndex)
    {
      int id = this.playersByRatingAsc[this.playersByRatingAscIndex].Id;
      PlayerData playerData = Game.playerData(id);
      byte ratingQuick = playerData.RatingQuick;
      if (this.GetPlayerSquadStatus(id) == ePlayerSquadStatus.None)
      {
        if (this.squadStatusProfile.SquadCount < this.NumSquadPlayers.Min)
        {
          this.SetBackUpPlayer(playerData);
        }
        else
        {
          if (this.squadStatusProfile.SquadCount >= this.NumSquadPlayers.Max || (int) ratingQuick != (int) this.squadStatusProfile.LastAddedPlayerRating)
            break;
          this.SetBackUpPlayer(playerData);
        }
      }
    }
  }

  private void SetBackUpPlayer(PlayerData playerData)
  {
    if (this.IsYoungPlayer(playerData))
    {
      if (this.IsPotentialFirstTeamPlayer(playerData))
        this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.HotProspect);
      else
        this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Youngster);
    }
    else
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Backup);
  }

  private void SetRestOfTeamPlayers()
  {
    for (; this.playersByRatingAscIndex >= 0; --this.playersByRatingAscIndex)
    {
      int id = this.playersByRatingAsc[this.playersByRatingAscIndex].Id;
      if (this.GetPlayerSquadStatus(id) == ePlayerSquadStatus.None)
      {
        PlayerData playerData = Game.playerData(id);
        if (this.IsYoungPlayer(playerData))
          this.SetYoungPlayer(playerData);
        else
          this.SetNotNeededPlayer(playerData);
      }
    }
  }

  private void SetYoungPlayer(PlayerData playerData)
  {
    if (this.IsPotentialFirstTeamPlayer(playerData))
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.HotProspect);
    else
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Youngster);
  }

  private void SetNotNeededPlayer(PlayerData playerData)
  {
    if (this.squadStatusProfile.GoalKeeperCount < this.MinSquadGoalKeepers && playerData.IsGoalKeeper)
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.Backup);
    else
      this.SetPlayerSquadStatus(playerData, ePlayerSquadStatus.NotNeeded);
  }

  private bool IsYoungPlayer(PlayerData playerData) => playerData.Age <= 22;

  private bool IsPotentialFirstTeamPlayer(PlayerData playerData)
  {
    return (int) playerData.SupposedPotential >= this.squadStatusProfile.FirstTeamPlayerProfile.MinRating;
  }

  public bool QualifiesForStatus(
    PlayerData playerData,
    ePlayerSquadStatus squadStatus,
    (int Min, int Max) minMaxCount)
  {
    ClubSquadStatusTypeProfile typeProfile = this.squadStatusProfile.GetTypeProfile(squadStatus);
    byte ratingQuick = playerData.RatingQuick;
    return typeProfile.Count < minMaxCount.Min || typeProfile.Count < minMaxCount.Max && (int) ratingQuick == typeProfile.MinRating;
  }

  public bool QualifiesForStatus(
    PlayerData playerData,
    ePlayerSquadStatus squadStatus,
    (int Min, int Max, int MaxTotal) minMaxCount)
  {
    ClubSquadStatusTypeProfile typeProfile = this.squadStatusProfile.GetTypeProfile(squadStatus);
    byte ratingQuick = playerData.RatingQuick;
    return typeProfile.Count < minMaxCount.Min || typeProfile.Count < minMaxCount.Max && (int) ratingQuick == typeProfile.MinRating || this.squadStatusProfile.SquadCount < minMaxCount.MaxTotal && (int) ratingQuick == typeProfile.MinRating;
  }

  protected virtual ePlayerSquadStatus GetPlayerSquadStatus(int playerID)
  {
    return this.squadStatusProfile.PlayerSquadStatus.ContainsKey(playerID) ? this.squadStatusProfile.PlayerSquadStatus[playerID] : ePlayerSquadStatus.None;
  }

  protected virtual void SetPlayerSquadStatus(PlayerData playerData, ePlayerSquadStatus status)
  {
    this.squadStatusProfile.AddPlayer(playerData, status);
  }
}
