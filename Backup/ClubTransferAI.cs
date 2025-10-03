// Decompiled with JetBrains decompiler
// Type: ClubTransferAI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class ClubTransferAI
{
  private PlayerSquad squad;
  private FormationHelper formation;

  public SquadAnalysis SquadAnalysis { get; set; } = new SquadAnalysis();

  public bool NeedKeeper => this.NeedFirstTeamKeeper || this.SquadAnalysis.NeedsPosition(1);

  public bool RequiresTransferIn => this.SquadAnalysis.RequiresTransferIn;

  public PlayerPosition TransferSearchPosition
  {
    get
    {
      if (this.NeedKeeper)
        return PlayerPosition.GK;
      if (this.SquadAnalysis.NeedFirstTeamQuality && this.HasLowRatedLineupPlayer)
        return this.SquadAnalysis.LowRatedFirstTeamPositions;
      if (this.SquadAnalysis.RequiredSquadPositions != PlayerPosition.None)
        return this.SquadAnalysis.RequiredSquadPositions;
      return this.SquadAnalysis.NeedFirstTeamQuality || this.SquadAnalysis.NeedSquadQuality ? PlayerPosition.Any : PlayerPosition.None;
    }
  }

  private bool NeedFirstTeamKeeper
  {
    get
    {
      return this.SquadAnalysis.NeedFirstTeamQuality && (this.SquadAnalysis.LowRatedFirstTeamPositions & PlayerPosition.GK) != 0;
    }
  }

  private bool HasLowRatedLineupPlayer
  {
    get => this.SquadAnalysis.LowRatedFirstTeamPositions > PlayerPosition.None;
  }

  public void Setup(PlayerSquad squad, FormationHelper formation)
  {
    this.squad = squad;
    this.formation = formation;
    this.SquadAnalysis.Setup(squad, formation);
  }

  public void Init() => this.SquadAnalysis.Init();

  public void Refresh() => this.SquadAnalysis.Refresh();

  public void TryRaiseTargetRatings()
  {
    if (this.RequiresTransferIn || (double) this.SquadAnalysis.CurrentStats.AverageFirstTeamRating < (double) this.SquadAnalysis.TargetStats.AverageSquadRating + 1.0)
      return;
    this.SquadAnalysis.ChangeTargetRating(1f);
  }

  public void LowerTargetRatings() => this.SquadAnalysis.ChangeTargetRating(-1f);

  public bool IsPlayerSuitableForAuctionBid(PlayerData player)
  {
    if (this.NeedKeeper && !player.IsGoalKeeper)
      return false;
    if (player.Age <= 22 && (double) player.SupposedPotential > (double) this.SquadAnalysis.TargetStats.AverageSquadRating)
      return true;
    int transferRating = TransferRatingMapper.MapRatingToTransferRating((int) player.CacheRating, player.Age);
    if (this.IsForFirstTeam(player, transferRating))
      return true;
    return player.Age <= 25 && (double) transferRating > (double) this.SquadAnalysis.TargetStats.AverageSquadRating;
  }

  public bool IsPlayerCostEffective(PlayerData player, int clubBudget)
  {
    if (this.NeedKeeper && player.IsGoalKeeper || player.IsFreeAgent)
      return true;
    int num = this.squad.RankInSquadForRating((int) player.CacheRating);
    return player.Age <= 26 || num < 11 || (num < 16 /*0x10*/ ? (int) player.Contract.RemainingYears < 2 : (int) player.Contract.RemainingYears < 1);
  }

  public PlayerTransferSuitability IsPlayerSuitable(PlayerData player, bool considerWonderKid = false)
  {
    if (this.NeedKeeper && !player.IsGoalKeeper)
      return PlayerTransferSuitability.RequiresDifferentPosition;
    return player.IsGoalKeeper ? this.IsGoalkeeperSuitable(player) : this.IsOutfieldPlayerSuitable(player, considerWonderKid);
  }

  private PlayerTransferSuitability IsOutfieldPlayerSuitable(
    PlayerData player,
    bool considerWonderKid)
  {
    int age = player.Age;
    int transferRating = TransferRatingMapper.MapRatingToTransferRating((int) player.CacheRating, age);
    if (!player.CanPlayPosition(this.formation.AllPositionsMask))
      return PlayerTransferSuitability.PositionNotNeeded;
    if (this.IsPlayerTooOld(player, transferRating))
      return PlayerTransferSuitability.TooOld;
    if (!this.IsPlayerPotentialHighEnough((int) player.SupposedPotential, age))
      return PlayerTransferSuitability.PotentialTooLow;
    if (this.SquadAnalysis.NeedFirstTeamQuality)
      return this.AssessForFirstTeamImprovement(player, transferRating);
    if (this.RequiresDifferentPosition(player.Position))
      return PlayerTransferSuitability.RequiresDifferentPosition;
    return this.SquadAnalysis.NeedSquadQuality ? (transferRating <= (int) this.SquadAnalysis.TargetStats.AverageSquadRating ? PlayerTransferSuitability.RatingTooLow : PlayerTransferSuitability.Success) : (this.SquadAnalysis.NeedsPosition(player.Position) ? (!this.IsRatingGoodEnough(age, (int) player.CacheRating, (int) player.SupposedPotential) ? PlayerTransferSuitability.RatingTooLow : PlayerTransferSuitability.Success) : (considerWonderKid && this.IsWonderKid(player) ? PlayerTransferSuitability.Success : PlayerTransferSuitability.PositionNotNeeded));
  }

  private PlayerTransferSuitability IsGoalkeeperSuitable(PlayerData player)
  {
    int transferRating = TransferRatingMapper.MapRatingToTransferRating((int) player.CacheRating, player.Age);
    if (this.SquadAnalysis.NeedFirstTeamQuality)
      return this.AssessForFirstTeamImprovement(player, transferRating);
    if (!this.SquadAnalysis.NeedsPosition(1))
      return PlayerTransferSuitability.PositionNotNeeded;
    if (transferRating < this.SquadAnalysis.MinBackupKeeperRating)
      return PlayerTransferSuitability.RatingTooLow;
    return transferRating > this.SquadAnalysis.IdealBackupKeeperRating ? PlayerTransferSuitability.RatingTooHigh : PlayerTransferSuitability.Success;
  }

  private PlayerTransferSuitability AssessForFirstTeamImprovement(
    PlayerData player,
    int transferRating)
  {
    if (this.HasLowRatedLineupPlayer && !this.IsLowRatedLineupPlayer(player))
      return PlayerTransferSuitability.RequiresDifferentPosition;
    return this.IsForFirstTeam(player, transferRating) ? PlayerTransferSuitability.Success : PlayerTransferSuitability.RatingTooLow;
  }

  private bool IsPlayerTooOld(PlayerData player, int transferRating)
  {
    return this.IsForFirstTeam(player, transferRating) ? this.SquadAnalysis.NeedToReduceFirstTeamAge && player.Age > (int) this.SquadAnalysis.TargetStats.AverageFirstTeamAge : this.SquadAnalysis.NeedToReduceSquadAge && player.Age > (int) this.SquadAnalysis.TargetStats.AverageSquadAge;
  }

  private bool IsForFirstTeam(PlayerData player, int transferRating)
  {
    if (!this.squad.BestLineup.IsSet)
      return transferRating > (int) this.SquadAnalysis.CurrentStats.AverageFirstTeamRating;
    for (int index = 0; index < this.squad.BestLineup.Lineup.Length; ++index)
    {
      PlayerPosition lineupPosition = (PlayerPosition) this.formation.LineupPositions[index];
      float averageFirstTeamRating = this.SquadAnalysis.TargetStats.AverageFirstTeamRating;
      bool flag = lineupPosition == PlayerPosition.GK ? (double) transferRating >= (double) averageFirstTeamRating - 3.0 : transferRating >= (int) averageFirstTeamRating;
      if (((!player.CanPlayPosition(lineupPosition) ? 0 : ((int) player.CacheRating > (int) this.squad.BestLineup.Lineup[index].CacheRating ? 1 : 0)) & (flag ? 1 : 0)) != 0)
        return true;
    }
    return false;
  }

  private bool IsPlayerPotentialHighEnough(int potential, int age)
  {
    return age >= 29 ? (double) potential > (double) this.SquadAnalysis.TargetStats.AverageFirstTeamRating : potential > (int) this.SquadAnalysis.TargetStats.AverageSquadRating;
  }

  private bool RequiresDifferentPosition(int position)
  {
    return this.SquadAnalysis.NeedPositionalCover && !this.SquadAnalysis.NeedsPosition(position);
  }

  private bool IsLowRatedLineupPlayer(PlayerData player)
  {
    return player.CanPlayPosition(this.SquadAnalysis.LowRatedFirstTeamPositions);
  }

  private bool IsWonderKid(PlayerData player)
  {
    return (double) player.SupposedPotential > (double) this.SquadAnalysis.TargetStats.AverageFirstTeamRating && player.Age < 22;
  }

  private bool IsRatingGoodEnough(int age, int rating, int potential)
  {
    int num = this.squad.RankInSquadForRating(rating);
    if (age >= 26)
      return num < 15;
    return (double) potential < (double) this.SquadAnalysis.TargetStats.AverageFirstTeamRating ? num < 20 : num < 25;
  }
}
