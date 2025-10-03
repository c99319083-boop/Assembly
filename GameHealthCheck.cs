// Decompiled with JetBrains decompiler
// Type: GameHealthCheck
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class GameHealthCheck
{
  private static Dictionary<CompetitionID, bool> ContinentalPlayoffDrawSuccess = (Dictionary<CompetitionID, bool>) null;
  private static Dictionary<CompetitionID, bool> ContinentalGroupStageSuccess = (Dictionary<CompetitionID, bool>) null;
  private static bool SeasonCreatedSuccessfully = true;
  private static string ErrorMessage;
  private static bool StopGame;
  public static List<short> ClubIDList = new List<short>();

  private static Dictionary<int, bool> LeaguePlayoffDrawSuccess { get; set; } = (Dictionary<int, bool>) null;

  public static void DailyHealthCheck()
  {
    GameHealthCheck.CheckAllGamesHaveBeenPlayed();
    GameHealthCheck.CheckContinentalPlayoffSuccess();
    GameHealthCheck.CheckContinentalGroupStageSuccess();
    GameHealthCheck.CheckSeasonSuccess();
  }

  public static void FixMultiSquadPlayersBug()
  {
    try
    {
      List<PlayerData> playerDataList1 = new List<PlayerData>();
      List<PlayerData> playerDataList2 = new List<PlayerData>();
      List<Club> values = Game.instance.g_ClubData.Values;
      PlayerDataList gPlayerData = Game.instance.g_PlayerData;
      short currentUserClubId = Game.GetCurrentUserClubID();
      foreach (PlayerData player in (ReadOnlyList<PlayerData>) Game.CurrentUserClubData.squad.Players)
      {
        if ((int) player.ClubId != (int) currentUserClubId)
        {
          Debug.LogError((object) "GameHealthCheck.RunClubPlayersCheck - Player at managed club and another");
          player.ClubId = currentUserClubId;
        }
      }
      List<PendingTransfer> list = TransfersController.instance.PendingTransferList.list;
      for (int index = list.Count - 1; index >= 0; --index)
      {
        if (list[index].PlayerId == -1)
          list.RemoveAt(index);
      }
      List<LoanReturn> loanReturns = TransfersController.instance.LoanManager.ReturnManager.ReturnDates;
      if (loanReturns.Where<LoanReturn>((Func<LoanReturn, bool>) (x => x.PlayerId == loanReturns[0].PlayerId)).Count<LoanReturn>() > 1)
        DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - Duplicate loan returns in list");
      loanReturns = TransfersController.instance.LoanManager.ReturnManager.ReturnDates;
      for (int index = loanReturns.Count - 1; index >= 0; --index)
      {
        LoanReturn loanReturn = loanReturns[index];
        if (loanReturn.playerData.LoanParentClubId == (short) -1 || loanReturn.playerData.IsFreeAgent)
        {
          loanReturns.RemoveAt(index);
          DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - Removed invalid loan return");
        }
      }
      foreach (Club club in values)
      {
        ReadOnlyPlayerList players = club.squad.Players;
        List<int> intList = TransfersController.instance.PlayerIdsLoanedOutByClub((int) club.ID);
        for (int index = 0; index < players.Count; ++index)
        {
          int id = players[index].Id;
          PlayerData playerData;
          if (gPlayerData.TryGetValue(id, out playerData))
          {
            if ((int) playerData.ClubId != (int) club.ID)
            {
              DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - Player at more than one club");
              playerDataList2.Add(playerData);
              playerDataList1.Add(playerData);
            }
          }
          else
          {
            DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - PlayerId doesn't exist");
            playerDataList2.Add(playerData);
          }
        }
        for (int index = intList.Count - 1; index >= 0; --index)
        {
          int id = intList[index];
          if (gPlayerData[id].IsFreeAgent)
          {
            intList.RemoveAt(index);
            DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - Player is free agent, but in clubs loaned out list");
          }
        }
        if (playerDataList2.Count > 0)
        {
          foreach (PlayerData playerData in playerDataList2)
            club.squad.RemovePlayer(playerData, eSquadAction.FreeOut);
          playerDataList2.Clear();
        }
      }
      foreach (PlayerData playerData in playerDataList1)
      {
        if (!playerData.IsFreeAgent && !playerData.IsRetired)
        {
          Club club = Game.clubData(playerData.ClubId);
          if (!club.squad.Players.Contains(playerData))
            club.squad.AddPlayer(playerData, eSquadAction.FreeIn);
        }
      }
    }
    catch (Exception ex)
    {
      DebugSM.LogError("GameHealthCheck.RunClubPlayersCheck - Exception: " + ex.Message);
    }
  }

  private static void TurnOnGameStopper(string message)
  {
    GameHealthCheck.StopGame = true;
    DebugSM.LogError(message);
    GameHealthCheck.ErrorMessage = (string) null;
  }

  private static bool CheckClubsListForNoClubAndDuplicates(List<short> clubs)
  {
    bool flag = true;
    for (int index1 = 0; index1 < clubs.Count; ++index1)
    {
      if (clubs[index1] == (short) -1)
      {
        flag = false;
        break;
      }
      for (int index2 = 0; index2 < clubs.Count; ++index2)
      {
        if (index1 != index2 && (int) clubs[index2] == (int) clubs[index1])
        {
          flag = false;
          break;
        }
      }
    }
    return flag;
  }

  private static bool CheckAllGamesHaveBeenPlayed()
  {
    bool flag = true;
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.GetFixtureSetsForDateDay(Game.instance.CurrentDate.AddDays(-1.0)))
    {
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (!fixture.IsPlayed)
        {
          fixture.PreFixture(fixtureSet.Date);
          EngineQuick.PlayFixture(fixture, fixtureSet.Date);
          fixture.PostMatch(fixtureSet.Date);
        }
      }
    }
    return flag;
  }

  public static void SetPlayoffSuccessState(CompetitionID compid, bool success)
  {
    if (GameHealthCheck.ContinentalPlayoffDrawSuccess == null)
      GameHealthCheck.ContinentalPlayoffDrawSuccess = new Dictionary<CompetitionID, bool>();
    if (GameHealthCheck.ContinentalPlayoffDrawSuccess.ContainsKey(compid))
      GameHealthCheck.ContinentalPlayoffDrawSuccess[compid] = success;
    else
      GameHealthCheck.ContinentalPlayoffDrawSuccess.Add(compid, success);
  }

  public static void SetGroupStageSuccessState(CompetitionID compid, bool success)
  {
    if (GameHealthCheck.ContinentalGroupStageSuccess == null)
      GameHealthCheck.ContinentalGroupStageSuccess = new Dictionary<CompetitionID, bool>();
    if (GameHealthCheck.ContinentalGroupStageSuccess.ContainsKey(compid))
      GameHealthCheck.ContinentalGroupStageSuccess[compid] = success;
    else
      GameHealthCheck.ContinentalGroupStageSuccess.Add(compid, success);
  }

  private static bool CheckContinentalPlayoffSuccess()
  {
    bool flag = true;
    if (GameHealthCheck.ContinentalGroupStageSuccess != null)
    {
      List<CompetitionID> competitionIdList = new List<CompetitionID>();
      foreach (CompetitionID key in GameHealthCheck.ContinentalGroupStageSuccess.Keys)
      {
        if (!GameHealthCheck.ContinentalGroupStageSuccess[key])
        {
          if (GameHealthCheck.ErrorMessage == null)
            GameHealthCheck.ErrorMessage = $"Continental comp id = {key.ToString()} has failed to generated playoffs";
          GameHealthCheck.TurnOnGameStopper(GameHealthCheck.ErrorMessage);
        }
        else
          competitionIdList.Add(key);
      }
      foreach (CompetitionID key in competitionIdList)
        GameHealthCheck.ContinentalGroupStageSuccess.Remove(key);
    }
    return flag;
  }

  private static bool CheckContinentalGroupStageSuccess()
  {
    bool flag = true;
    if (GameHealthCheck.ContinentalPlayoffDrawSuccess != null)
    {
      List<CompetitionID> competitionIdList = new List<CompetitionID>();
      foreach (CompetitionID key in GameHealthCheck.ContinentalPlayoffDrawSuccess.Keys)
      {
        if (!GameHealthCheck.ContinentalPlayoffDrawSuccess[key])
        {
          if (GameHealthCheck.ErrorMessage == null)
            GameHealthCheck.ErrorMessage = $"Continental comp id = {key.ToString()} has failed to generated group stage";
          GameHealthCheck.TurnOnGameStopper(GameHealthCheck.ErrorMessage);
        }
        else
          competitionIdList.Add(key);
      }
      foreach (CompetitionID key in competitionIdList)
        GameHealthCheck.ContinentalPlayoffDrawSuccess.Remove(key);
    }
    return flag;
  }

  public static bool RunContinentalPlayoffChecks(Competition comp)
  {
    int num = 1;
    if (comp.Qualifiers != null)
    {
      if (GameHealthCheck.CheckClubsListForNoClubAndDuplicates(comp.Qualifiers.InCup))
        return num != 0;
      GameHealthCheck.ErrorMessage = $"Continental comp id = {comp.ID.ToString()} - Failed the club list checks for playoffs";
      return num != 0;
    }
    GameHealthCheck.ErrorMessage = $"Continental comp id = {comp.ID.ToString()} - No playoff cup object found";
    return num != 0;
  }

  public static bool CheckGroupStageCreatedFully(Competition comp)
  {
    bool flag = true;
    int num = comp.ID == CompetitionID.ScottishLeagueCup ? 5 : 4;
    foreach (CupGroup group in comp.Groups)
    {
      if (group.TeamIDs.Count != num)
      {
        GameHealthCheck.ErrorMessage = $"Continental comp id = {comp.ID.ToString()} - Group stage checks failed, not enough teams found in group";
        flag = false;
        break;
      }
      if (!GameHealthCheck.CheckClubsListForNoClubAndDuplicates(group.TeamIDs))
      {
        GameHealthCheck.ErrorMessage = $"Continental comp id = {comp.ID.ToString()} - Group stage checks failed, club id 0 or duplicates found";
        flag = false;
        break;
      }
    }
    return flag;
  }

  public static bool IsCopaSudamericanaValid(Competition competition)
  {
    bool flag = false;
    if ((competition.ClubIDs.Count & competition.ClubIDs.Count - 1) != 0)
      flag = true;
    if (flag)
    {
      DebugSM.LogError("IsCopaSudamericanaValid()" + competition.ClubIDs.Count.ToString());
      GameHealthCheck.TurnOnGameStopper($"Continental comp id = {competition.ID.ToString()} - Knockout stage club count is invalid");
    }
    return !flag;
  }

  public static void SetSeasonSuccessState(bool success)
  {
    GameHealthCheck.SeasonCreatedSuccessfully = success;
  }

  private static void CheckSeasonSuccess()
  {
    if (GameHealthCheck.SeasonCreatedSuccessfully)
      return;
    if (GameHealthCheck.ErrorMessage == null)
    {
      DateTime dateTime = Game.instance.CurrentDate;
      dateTime = dateTime.AddDays(-1.0);
      GameHealthCheck.ErrorMessage = "Season has failed to generate on " + dateTime.ToString("dd MMM yyyy");
    }
    GameHealthCheck.TurnOnGameStopper(GameHealthCheck.ErrorMessage);
  }

  public static bool CheckLeaguesInSeason(Season season)
  {
    bool flag = true;
    foreach (ChosenLeague league in season.Leagues)
    {
      LeagueData leagueData = Game.instance.g_LeagueData[league.LeagueDataID];
      int num = 0;
      foreach (short clubId in league.ClubIdList)
      {
        if (clubId != (short) -1)
          ++num;
      }
      if ((int) leagueData.NumClubs == num)
      {
        GameHealthCheck.ClubIDList.Clear();
        GameHealthCheck.ClubIDList.AddRange((IEnumerable<short>) league.ClubIdList);
        if (!GameHealthCheck.CheckClubsListForNoClubAndDuplicates(GameHealthCheck.ClubIDList))
        {
          GameHealthCheck.ErrorMessage = $"League id = {league.LeagueDataID.ToString()} - Duplicates or 0 IDs found";
          flag = false;
          break;
        }
      }
      else
      {
        GameHealthCheck.ErrorMessage = $"League id = {league.LeagueDataID.ToString()} - league object does not have the right number of clubs";
        flag = false;
        break;
      }
    }
    return flag;
  }
}
