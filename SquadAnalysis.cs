// Decompiled with JetBrains decompiler
// Type: SquadAnalysis
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SquadAnalysis
{
  public const int MaxRatingDeficitForFirstTeamPlayer = 3;
  public const int MaxRatingDeficitForBackupKeeper = 10;
  public const int IdealRatingDeficitForBackupKeeper = 3;
  public int FormationID;
  public TargetStats TargetStats = new TargetStats();
  public SquadStats CurrentStats = new SquadStats();
  public List<int> PositionCountDiff = new List<int>(11);
  public PlayerPosition LowRatedFirstTeamPositions;
  public PlayerPosition RequiredSquadPositions;
  private PlayerSquad squad;
  private FormationHelper formation;

  public int IdealBackupKeeperRating => (int) this.TargetStats.AverageFirstTeamRating - 3;

  public int MinBackupKeeperRating => (int) this.TargetStats.AverageFirstTeamRating - 10;

  public bool NeedToReduceFirstTeamAge
  {
    get => (int) this.CurrentStats.AverageFirstTeamAge > (int) this.TargetStats.AverageFirstTeamAge;
  }

  public bool NeedToReduceSquadAge
  {
    get => (int) this.CurrentStats.AverageSquadAge > (int) this.TargetStats.AverageSquadAge;
  }

  public bool NeedFirstTeamQuality
  {
    get
    {
      return (double) this.CurrentStats.AverageFirstTeamRating < (double) this.TargetStats.AverageFirstTeamRating;
    }
  }

  public bool NeedSquadQuality
  {
    get
    {
      return !this.NeedFirstTeamQuality && (double) this.CurrentStats.AverageSquadRating < (double) this.TargetStats.AverageSquadRating;
    }
  }

  public bool NeedPositionalCover => this.NumberOfPositionsNeeded > 0;

  public int NumberOfPositionsNeeded
  {
    get
    {
      int ofPositionsNeeded = 0;
      for (int index = 0; index < this.PositionCountDiff.Count; ++index)
      {
        if (this.PositionCountDiff[index] < 0)
          ofPositionsNeeded -= this.PositionCountDiff[index];
      }
      return ofPositionsNeeded;
    }
  }

  public bool RequiresTransferIn
  {
    get => this.NeedFirstTeamQuality || this.NeedSquadQuality || this.NeedPositionalCover;
  }

  public void Setup(PlayerSquad squad, FormationHelper formation)
  {
    this.squad = squad;
    this.formation = formation;
  }

  public void Init() => this.Refresh(true);

  public void Refresh(bool init = false)
  {
    this.FormationID = this.formation.FormationId;
    this.CurrentStats.Refresh(this.squad);
    if (init)
      this.TargetStats.SetFromSquadStats(this.CurrentStats);
    this.CalculateMissingPositions();
    this.CalculateLowestRatedFirstTeamPositions();
  }

  public void ChangeTargetRating(float amount)
  {
    this.TargetStats.AverageFirstTeamRating += amount;
    this.TargetStats.AverageSquadRating += amount;
  }

  public bool NeedsPosition(int position)
  {
    if (this.formation.FormationId != this.FormationID)
      throw new InvalidOperationException("Incorrect FormationHelper provided");
    for (int index = 0; index < this.formation.UniquePositions.Count; ++index)
    {
      if ((this.formation.UniquePositions[index] & position) > 0 && this.PositionCountDiff[index] < 0)
        return true;
    }
    return false;
  }

  public int GetPositionCountDiff(int position)
  {
    if (this.formation.FormationId != this.FormationID)
      throw new InvalidOperationException("Incorrect FormationHelper provided");
    int maxValue = int.MaxValue;
    for (int index = 0; index < this.formation.UniquePositions.Count; ++index)
    {
      if ((this.formation.UniquePositions[index] & position) != 0 && this.PositionCountDiff[index] < maxValue)
        maxValue = this.PositionCountDiff[index];
    }
    return maxValue;
  }

  private void CalculateMissingPositions()
  {
    Span<int> positionCounts = stackalloc int[this.formation.UniquePositions.Count];
    this.CountOutfieldPlayers(positionCounts);
    this.CountGoalkeepers(positionCounts);
    this.PositionCountDiff.Clear();
    this.RequiredSquadPositions = PlayerPosition.None;
    for (int index = 0; index < positionCounts.Length; ++index)
    {
      int uniquePosition = this.formation.UniquePositions[index];
      int num = positionCounts[index] - this.formation.UniquePositionCount[uniquePosition] * 2;
      this.PositionCountDiff.Add(num);
      if (num < 0)
        this.RequiredSquadPositions |= (PlayerPosition) uniquePosition;
    }
  }

  private void CountOutfieldPlayers(Span<int> positionCounts)
  {
    int key = this.squad.Count - 1;
    int num = 0;
    while (key >= 0)
    {
      PlayerData playerData = this.squad[key];
      if (num >= 25)
        break;
      if (!playerData.IsGoalKeeper)
      {
        for (int index = 0; index < this.formation.UniquePositions.Count; ++index)
        {
          if (playerData.CanPlayPosition((PlayerPosition) this.formation.UniquePositions[index]))
            ++positionCounts[index];
        }
      }
      --key;
      ++num;
    }
  }

  private void CountGoalkeepers(Span<int> positionCounts)
  {
    for (int key = this.squad.Count - 1; key >= 0; --key)
    {
      PlayerData playerData = this.squad[key];
      if ((int) playerData.CacheRating < this.MinBackupKeeperRating)
        break;
      if (playerData.IsGoalKeeper)
        ++positionCounts[0];
    }
  }

  private void CalculateLowestRatedFirstTeamPositions()
  {
    this.LowRatedFirstTeamPositions = PlayerPosition.None;
    if (!this.squad.BestLineup.IsSet)
      return;
    for (int index = 0; index < 11; ++index)
    {
      PlayerData playerData = this.squad.BestLineup.Lineup[index];
      if ((double) TransferRatingMapper.MapRatingToTransferRating((int) playerData.CacheRating, playerData.Age) < (double) this.CurrentStats.AverageFirstTeamRating - 3.0)
        this.LowRatedFirstTeamPositions |= (PlayerPosition) this.formation.LineupPositions[index];
    }
  }
}
