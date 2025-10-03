// Decompiled with JetBrains decompiler
// Type: TeamPlayerStrengthsRating
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public static class TeamPlayerStrengthsRating
{
  internal static TransferTarget GetWeakestFirstTeamPlayer(short clubId, bool orStrongest = false)
  {
    Team team = new Team();
    int num1 = 0;
    int num2 = 0;
    if (team.PickBestTeamIgnoreAvailability(Game.clubData(clubId)))
      return TeamPlayerStrengthsRating.WeakestPlayer(team, FormationHelperFactory.GetFormationHelper(Team.PickFormation(clubId)), orStrongest);
    PlayerData playerData;
    if (orStrongest)
    {
      playerData = Game.clubData(clubId).squad.BestPlayer();
    }
    else
    {
      int count = Game.clubData(clubId).squad.Players.Count;
      playerData = Game.clubData(clubId).squad.BestPlayer(count - 1);
    }
    int position = playerData.Position;
    return new TransferTarget()
    {
      PlayerToReplace = playerData,
      AdjustedRating = num1,
      PositionInFormation = position,
      Age = num2,
      Reason = eTargetReason.WeakFirstTeam
    };
  }

  public static TransferTarget StrongestPlayer(Team team, FormationHelper formationHelper)
  {
    return TeamPlayerStrengthsRating.WeakestPlayer(team, formationHelper, true);
  }

  public static TransferTarget WeakestPlayer(
    Team team,
    FormationHelper formationHelper,
    bool orStrongest = false)
  {
    team.BuildTeamPlayerDataList();
    PlayerData playerData = (PlayerData) null;
    int num1 = 0;
    int num2 = 0;
    int num3 = 0;
    for (int index = 0; index < 11; ++index)
    {
      PlayerData teamPlayer = team.teamPlayers[index];
      int transferRating = teamPlayer.TransferRating;
      int age = teamPlayer.Age;
      bool flag = false;
      if ((teamPlayer.Position & 15) > 0)
        ++transferRating;
      switch (teamPlayer.RatingState)
      {
        case PlayerRatingState.INCREASING:
          ++transferRating;
          break;
        case PlayerRatingState.DECLINING:
          --transferRating;
          break;
      }
      if (playerData == null || transferRating == num2 && age > num3)
        flag = true;
      else if (orStrongest)
      {
        if (transferRating > num2)
          flag = true;
      }
      else if (transferRating < num2)
        flag = true;
      if (flag)
      {
        playerData = teamPlayer;
        num2 = transferRating;
        num3 = age;
        num1 = formationHelper.LineupPositions[index];
      }
    }
    return new TransferTarget()
    {
      PlayerToReplace = playerData,
      AdjustedRating = num2,
      PositionInFormation = num1,
      Age = num3,
      Reason = eTargetReason.WeakFirstTeam
    };
  }
}
