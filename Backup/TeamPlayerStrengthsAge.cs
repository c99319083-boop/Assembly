// Decompiled with JetBrains decompiler
// Type: TeamPlayerStrengthsAge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public static class TeamPlayerStrengthsAge
{
  internal static int AverageAge(short clubId)
  {
    Team team = new Team();
    team.PickBestTeamIgnoreAvailability(Game.clubData(clubId));
    team.BuildTeamPlayerDataList();
    int num = 0;
    foreach (PlayerData teamPlayer in team.teamPlayers)
      num += teamPlayer.Age;
    return num / team.teamPlayers.Count;
  }

  internal static TransferTarget GetOldestFirstTeamPlayer(short clubId, bool orYoungest = false)
  {
    Team strongestTeam = new Team();
    if (strongestTeam.PickBestTeamIgnoreAvailability(Game.clubData(clubId)))
    {
      strongestTeam.BuildTeamPlayerDataList();
      return TeamPlayerStrengthsAge.OldestPlayer(strongestTeam, FormationHelperFactory.GetFormationHelper(Team.PickFormation(clubId)), orYoungest);
    }
    PlayerData playerData = !orYoungest ? Game.clubData(clubId).squad.OldestPlayer : Game.clubData(clubId).squad.YoungestPlayer;
    return new TransferTarget()
    {
      PlayerToReplace = playerData,
      AdjustedRating = playerData.TransferRating,
      PositionInFormation = playerData.Position,
      Age = playerData.Age,
      Reason = eTargetReason.OldFirstTeam
    };
  }

  internal static TransferTarget OldestPlayer(
    Team strongestTeam,
    FormationHelper formationHelper,
    bool orYoungest = false)
  {
    PlayerData playerData = (!orYoungest ? (IEnumerable<PlayerData>) strongestTeam.teamPlayers.OrderByDescending<PlayerData, int>((Func<PlayerData, int>) (x => x.Age)) : (IEnumerable<PlayerData>) strongestTeam.teamPlayers.OrderBy<PlayerData, int>((Func<PlayerData, int>) (x => x.Age))).FirstOrDefault<PlayerData>();
    int lineupPosition = formationHelper.LineupPositions[strongestTeam.teamPlayers.IndexOf(playerData)];
    return new TransferTarget()
    {
      PlayerToReplace = playerData,
      AdjustedRating = playerData.TransferRating,
      PositionInFormation = lineupPosition,
      Age = playerData.Age,
      Reason = eTargetReason.OldFirstTeam
    };
  }
}
