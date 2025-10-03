// Decompiled with JetBrains decompiler
// Type: TeamPlayerStrengths
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class TeamPlayerStrengths
{
  internal static TransferTarget GetStrongestFirstTeamPlayer(short clubId)
  {
    return TeamPlayerStrengths.GetWeakestFirstTeamPlayer(clubId, true);
  }

  internal static TransferTarget GetWeakestFirstTeamPlayer(short clubId, bool orStrongest = false)
  {
    return TeamPlayerStrengthsRating.GetWeakestFirstTeamPlayer(clubId, orStrongest);
  }

  internal static TransferTarget GetYoungestFirstTeamPlayer(short clubId)
  {
    return TeamPlayerStrengths.GetOldestFirstTeamPlayer(clubId, true);
  }

  internal static TransferTarget GetOldestFirstTeamPlayer(short clubId, bool orYoungest = false)
  {
    return TeamPlayerStrengthsAge.GetOldestFirstTeamPlayer(clubId, orYoungest);
  }

  public static bool IsGoodReplacement(PlayerData playerData, short clubToId)
  {
    if (TeamPlayerStrengths.CheckIfBetter(TeamPlayerStrengths.GetWeakestFirstTeamPlayer(clubToId), playerData))
      return true;
    Game.clubData(clubToId);
    int num = TransfersController.instance.ActiveClubList[1691] ? 1 : 0;
    TransferTarget oldestFirstTeamPlayer = TeamPlayerStrengths.GetOldestFirstTeamPlayer(clubToId);
    return oldestFirstTeamPlayer.PlayerToReplace.Age > playerData.Age + 5 && TeamPlayerStrengths.CheckIfBetter(oldestFirstTeamPlayer, playerData);
  }

  private static bool CheckIfBetter(TransferTarget target, PlayerData playerData)
  {
    return ((PlayerPosition) target.PositionInFormation & playerData.PositionMask) != PlayerPosition.None && (int) playerData.CacheRating > (int) target.PlayerToReplace.CacheRating;
  }
}
