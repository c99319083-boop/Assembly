// Decompiled with JetBrains decompiler
// Type: SquadProfile
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class SquadProfile
{
  public const byte NumberOfTopPlayers = 18;

  public SquadProfilePosition Keepers { get; } = new SquadProfilePosition();

  public SquadProfilePosition Defenders { get; } = new SquadProfilePosition();

  public SquadProfilePosition Midfielders { get; } = new SquadProfilePosition();

  public SquadProfilePosition Forwards { get; } = new SquadProfilePosition();

  public short TopPlayersRatingAverage { get; set; }

  private static Dictionary<int, short> ProfilePositionCount { get; } = new Dictionary<int, short>();

  public int NeedsPositionType { get; set; }

  public bool keepersrequired => this.Keepers.playersRequired;

  public short topKeeperRatingAverage => this.Keepers.topPlayersRatingAverage;

  public bool defendersRequired => this.Defenders.playersRequired;

  public short topDefenderRatingAverage => this.Defenders.topPlayersRatingAverage;

  public bool midfieldersRequired => this.Midfielders.playersRequired;

  public short topMidfielderRatingAverage => this.Midfielders.topPlayersRatingAverage;

  public bool forwardsRequired => this.Forwards.playersRequired;

  public short topForwardRatingAverage => this.Forwards.topPlayersRatingAverage;

  public bool AnyPlayersRequired
  {
    get
    {
      return this.Keepers.playersRequired || this.Defenders.playersRequired || this.Midfielders.playersRequired || this.Forwards.playersRequired;
    }
  }

  public void Reset()
  {
    this.Keepers.Reset();
    this.Defenders.Reset();
    this.Midfielders.Reset();
    this.Forwards.Reset();
  }

  public void RefreshClubTopPlayers(Club clubData)
  {
    if (!Game.instance.g_LeagueData.ContainsKey(Club.GetLeagueDataId(clubData.ID)))
      return;
    FormationHelper formationHelper = FormationHelperFactory.GetFormationHelper(clubData.TeamFormation);
    for (int index = 0; index < formationHelper.UniquePositions.Count; ++index)
      SquadProfile.ProfilePositionCount[formationHelper.UniquePositions[index]] = (short) 0;
    SortableClubPlayerList sortableListStatic = clubData.squad.GetPlayersAsSortableListStatic();
    sortableListStatic.Sort(new Comparison<PlayerData>(CustomSort.SortByRatingQuickOnlyDesc));
    clubData.profile.SquadProfile.Reset();
    int num1 = Math.Min(sortableListStatic.Count, 18);
    for (int key = 0; key < num1; ++key)
    {
      PlayerData playerData = sortableListStatic[key];
      int num2 = playerData.FavouredPosition();
      short ratingQuick = (short) playerData.RatingQuick;
      for (int index = 0; index < formationHelper.UniquePositions.Count; ++index)
      {
        int uniquePosition = formationHelper.UniquePositions[index];
        if ((num2 & uniquePosition) > 0)
          SquadProfile.ProfilePositionCount[uniquePosition]++;
      }
      this.TopPlayersRatingAverage += ratingQuick;
      if ((num2 & 1) != 0)
        this.Keepers.Add(ratingQuick);
      else if ((num2 & 126) != 0)
        this.Defenders.Add(ratingQuick);
      else if ((num2 & 8176) != 0)
        this.Midfielders.Add(ratingQuick);
      else
        this.Forwards.Add(ratingQuick);
    }
    this.NeedsPositionType = 0;
    for (int index = 0; index < formationHelper.UniquePositions.Count; ++index)
    {
      int uniquePosition = formationHelper.UniquePositions[index];
      int num3 = formationHelper.UniquePositionCount[uniquePosition];
      if ((int) SquadProfile.ProfilePositionCount[uniquePosition] < num3 << 1)
        this.NeedsPositionType |= uniquePosition;
    }
    if (sortableListStatic.Count != 0)
      this.TopPlayersRatingAverage /= (short) num1;
    this.Keepers.CalcAverage();
    this.Defenders.CalcAverage();
    this.Midfielders.CalcAverage();
    this.Forwards.CalcAverage();
  }

  public void Update()
  {
    this.Keepers.CheckIfRequired(this.TopPlayersRatingAverage);
    this.Defenders.CheckIfRequired(this.TopPlayersRatingAverage);
    this.Midfielders.CheckIfRequired(this.TopPlayersRatingAverage);
    this.Forwards.CheckIfRequired(this.TopPlayersRatingAverage);
  }

  internal bool ShouldMakeBid(PlayerData playerData)
  {
    bool flag = false;
    switch ((PlayerPosition) playerData.Position)
    {
      case PlayerPosition.GK:
        if (this.keepersrequired && (int) playerData.CacheRating > (int) this.topKeeperRatingAverage && (int) playerData.CacheRating < (int) this.topKeeperRatingAverage + 6)
        {
          flag = true;
          break;
        }
        break;
      case PlayerPosition.AnyDef:
        if (this.defendersRequired && (int) playerData.CacheRating > (int) this.topDefenderRatingAverage && (int) playerData.CacheRating < (int) this.topDefenderRatingAverage + 6)
        {
          flag = true;
          break;
        }
        break;
      case PlayerPosition.AnyMid:
        if (this.midfieldersRequired && (int) playerData.CacheRating > (int) this.topMidfielderRatingAverage && (int) playerData.CacheRating < (int) this.topMidfielderRatingAverage + 6)
        {
          flag = true;
          break;
        }
        break;
      case PlayerPosition.AnyFwd:
        if (this.forwardsRequired && (int) playerData.CacheRating > (int) this.topForwardRatingAverage && (int) playerData.CacheRating < (int) this.topForwardRatingAverage + 6)
        {
          flag = true;
          break;
        }
        break;
    }
    return flag;
  }
}
