// Decompiled with JetBrains decompiler
// Type: ValidateGameState
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class ValidateGameState
{
  public ValidateGameState.State GameState { get; private set; }

  public void Reset() => this.GameState = ValidateGameState.State.Ok;

  public void ValidateEverything()
  {
    this.ValidatePlayersAndClubs();
    this.ValidateManagers();
    this.ValidateFixtures();
  }

  public void ValidatePlayersAndClubs()
  {
    foreach (PlayerData player in Game.instance.g_PlayerData.Values)
    {
      if (player.IsRetired)
      {
        this.ValidateRetiredPlayer(player);
      }
      else
      {
        this.ValidatePlayersClub(player);
        this.ValidatePlayersLoanClub(player);
      }
    }
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      this.ValidateClubsPlayers(club);
      this.ValidateClubsLoanedOutPlayers(club);
    }
    this.ValidateLoanReturns();
  }

  private void ValidateRetiredPlayer(PlayerData player)
  {
    if (!player.IsFreeAgent)
    {
      this.GameState = ValidateGameState.State.NotOk;
      DebugSM.LogError($"Player {player.Name}({player.Id}) is retired but at the club {Game.clubData(player.ClubId)?.Name}({player.ClubId})");
    }
    if (player.IsOnLoan)
    {
      this.GameState = ValidateGameState.State.NotOk;
      DebugSM.LogError($"Player {player.Name}({player.Id}) is retired but is on loan from the club {Game.clubData(player.LoanParentClubId)?.Name}({player.LoanParentClubId})");
    }
    if (!TransfersController.instance.IsFreeAgent(player.Id))
      return;
    this.GameState = ValidateGameState.State.NotOk;
    DebugSM.LogError($"Player {player.Name}({player.Id}) is on the free-agent list but shouldn't be as he is retired");
  }

  private void ValidatePlayersClub(PlayerData player)
  {
    if (!player.IsFreeAgent)
    {
      if (player.ClubId < (short) -1)
      {
        CrashReportLogging.Log($"ValidatePlayersClub(). The clubID data is bad for {player.Name}({player.Id.ToString()}). ClubId is: {player.ClubId.ToString()}");
        UnityEngine.Debug.LogError((object) "ValidatePlayersClub() invalid clubid");
        player.ClubId = (short) -1;
        TransfersController.instance.FreeAgentManager.Add(player);
      }
      else
      {
        Club club;
        if (Game.instance.g_ClubData.TryGetValue((int) player.ClubId, out club))
        {
          if (!club.squad.Players.Contains(player))
          {
            this.GameState = ValidateGameState.State.NotOk;
            DebugSM.LogError($"Player {player.Name}({player.Id}) not in squad for {club.Name}({club.ID})");
          }
        }
        else
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Player {player.Name}({player.Id}) at non-existant club {player.ClubId}");
        }
        if (!TransfersController.instance.IsFreeAgent(player.Id))
          return;
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {player.Name}({player.Id}) is on the free-agent list but shouldn't be as he plays for {club?.Name}({club?.ID})");
      }
    }
    else
    {
      if (TransfersController.instance.IsFreeAgent(player.Id))
        return;
      this.GameState = ValidateGameState.State.NotOk;
      DebugSM.LogError($"Player {player.Name}({player.Id}) is not on the free-agent list but should be");
    }
  }

  private void ValidatePlayersLoanClub(PlayerData player)
  {
    if (!player.IsOnLoan)
      return;
    Club club;
    if (Game.instance.g_ClubData.TryGetValue((int) player.LoanParentClubId, out club))
    {
      if (!club.squad.LoanedOutPlayerIds.Contains(player.Id))
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {player.Name}({player.Id}) not on loan from {club.Name}({club.ID})");
      }
      bool flag = false;
      foreach (LoanReturn returnDate in TransfersController.instance.LoanManager.ReturnManager.ReturnDates)
      {
        if (returnDate.PlayerId == player.Id && (int) returnDate.ClubBidToId == (int) player.LoanParentClubId && (int) returnDate.ClubBidFromId == (int) player.ClubId)
          flag = true;
      }
      if (flag)
        return;
      this.GameState = ValidateGameState.State.NotOk;
      DebugSM.LogError($"Invalid LoanReturn entry for Player {player.Name}({player.Id})");
    }
    else
    {
      this.GameState = ValidateGameState.State.NotOk;
      DebugSM.LogError($"Player {player.Name}({player.Id}) on loan from non-existant club {player.LoanParentClubId}");
    }
  }

  private void ValidateClubsPlayers(Club club)
  {
    foreach (PlayerData player in (ReadOnlyList<PlayerData>) club.squad.Players)
    {
      PlayerData playerData;
      if (Game.instance.g_PlayerData.TryGetValue(player.Id, out playerData))
      {
        if ((int) playerData.ClubId != (int) club.ID)
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) club {playerData.ClubData?.Name}({playerData.ClubData?.ID}) does not match his squad {club.Name}({club.ID})");
        }
      }
      else
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Non-existent player {playerData.Id} at club {club.Name}({club.ID})");
      }
      if (TransfersController.instance.IsFreeAgent(playerData.Id))
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) is on the free-agent list but shouldn't be as he plays for {club?.Name}({club?.ID})");
      }
      if (playerData.IsRetired)
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) is retired but at the club {club?.Name}({club.ID})");
      }
    }
  }

  private void ValidateClubsLoanedOutPlayers(Club club)
  {
    foreach (int loanedOutPlayerId in club.squad.LoanedOutPlayerIds)
    {
      PlayerData playerData;
      if (Game.instance.g_PlayerData.TryGetValue(loanedOutPlayerId, out playerData))
      {
        if ((int) playerData.LoanParentClubId != (int) club.ID)
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) parent club {playerData.LoanParentClubData?.Name}({playerData.LoanParentClubData?.ID}) does not match his squad {club.Name}({club.ID})");
        }
      }
      else
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Non-existent player {playerData.Id} loaned out from club {club.Name}({club.ID})");
      }
      if (TransfersController.instance.IsFreeAgent(playerData.Id))
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) is on the free-agent list but shouldn't be as he plays for {club?.Name}({club?.ID}) on loan from {playerData.LoanParentClubData?.Name}({playerData.LoanParentClubData?.ID})");
      }
      if (playerData.IsRetired)
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player {playerData.Name}({playerData.Id}) is retired but at the club {club?.Name}({club.ID}) on loan from {playerData.LoanParentClubData?.Name}({playerData.LoanParentClubData?.ID})");
      }
    }
  }

  private void ValidateLoanReturns()
  {
    List<int> intList = new List<int>();
    foreach (LoanReturn returnDate in TransfersController.instance.LoanManager.ReturnManager.ReturnDates)
    {
      if ((int) returnDate.ClubBidFromId != (int) returnDate.playerData.ClubId || (int) returnDate.ClubBidToId != (int) returnDate.playerData.ClubIDLoanParent)
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player loan return invalid {returnDate.playerData.Name}({returnDate.playerData.Id})");
      }
      if (intList.Contains(returnDate.PlayerId))
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player in loan returns twice {returnDate.playerData.Name}({returnDate.playerData.Id})");
      }
      if (!Game.playerData(returnDate.PlayerId).IsOnLoan)
      {
        this.GameState = ValidateGameState.State.NotOk;
        DebugSM.LogError($"Player is not on loan but should be {returnDate.playerData.Name}({returnDate.playerData.Id})");
      }
      intList.Add(returnDate.PlayerId);
    }
  }

  public void ValidateManagers()
  {
    System.Version version = new System.Version(Save.buildVersion);
    if (!(Save.buildVersion == "0.1.7") && !(Save.buildVersion == "0.1.8") && version.Major <= 2 && (version.Major != 2 || version.Minor < 2 || version.Build <= 2))
      return;
    this.ValidateManagersClubs();
    this.ValidateClubsManagers();
  }

  private void ValidateManagersClubs()
  {
    List<int> unemployedManagers = Game.instance.ManagerController.UnemployedManagers;
    foreach (ManagerData managerData in Game.instance.ManagerController.ManagerDataList.Values)
    {
      if (managerData.ClubId == (short) -1)
      {
        if (managerData.Status == ManagerStatus.Retired && unemployedManagers.Contains(managerData.Id))
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Manager is retired but on the unemployed list {managerData.Name}({managerData.Id})");
        }
        if (managerData.Status != ManagerStatus.Retired && !unemployedManagers.Contains(managerData.Id))
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Manager is unemployed but not on the unemployed list {managerData.Name}({managerData.Id})");
        }
      }
      else
      {
        if (managerData.Status == ManagerStatus.Retired)
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Manager {managerData.Name}({managerData.Id}) is retired but at club {managerData.Club.Name}({managerData.ClubId})");
        }
        if (managerData.Club.ManagerId != managerData.Id)
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Manager {managerData.Name}({managerData.Id}) thinks he's at {managerData.Club.Name}({managerData.ClubId}) clubs ManagerId doesn't match");
        }
      }
    }
  }

  private void ValidateClubsManagers()
  {
    foreach (Club club in Game.instance.g_ClubData.Values)
    {
      if (club.ManagerId != -1)
      {
        ManagerData managerData = Game.instance.ManagerController.ManagerDataList[club.ManagerId];
        if ((int) managerData.ClubId != (int) club.ID)
        {
          this.GameState = ValidateGameState.State.NotOk;
          DebugSM.LogError($"Club {club.Name}({club.ID}) thinks they have manager: {managerData.Name}({managerData.Id}) thinks he's at a different club");
        }
      }
    }
  }

  public void ValidateFixtures()
  {
    this.CheckForUnplayedFixtures();
    this.CheckForFixtureClashes();
  }

  private void CheckForUnplayedFixtures()
  {
    DateTime dateTime = Game.instance.CurrentDate.AddHours(-1.0);
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (fixtureSet.Date < dateTime)
      {
        foreach (Fixture fixture in fixtureSet.Fixtures)
        {
          if (!fixture.IsPlayed)
          {
            this.GameState = ValidateGameState.State.NotOk;
            DebugSM.LogError($"Unplayed {fixture.CompetitionName} fixture, {$"on {fixtureSet.Date}, offset: {fixture.dateoffset}, "}between {fixture.HomeClubName} and {fixture.AwayClubName}");
          }
        }
      }
    }
  }

  private void CheckForFixtureClashes()
  {
    DateTime currentFixtureDate = DateTime.MinValue;
    List<Fixture> daysFixtures = new List<Fixture>();
    List<short> fixtureClubs = new List<short>();
    List<short> fixtureInternationalTeams = new List<short>();
    HashSet<DateTime> clubFixtureTimes = new HashSet<DateTime>();
    HashSet<DateTime> internationalFixtureTimes = new HashSet<DateTime>();
    HashSet<short> duplicateClubs = new HashSet<short>();
    HashSet<short> duplicateInternationalTeams = new HashSet<short>();
    List<(DateTime, DateTime)> internationalClubClashTimes = new List<(DateTime, DateTime)>();
    foreach (FixtureSet fixtureSet in Game.instance.g_season.Schedule.schedule.List)
    {
      if (fixtureSet.Date.Date != currentFixtureDate)
      {
        EndOfPreviousDay();
        currentFixtureDate = fixtureSet.Date.Date;
      }
      foreach (Fixture fixture in fixtureSet.Fixtures)
      {
        if (fixture.competitiontype != eCompetitionType.Friendly && fixture.HomeTeamID != (short) -1 && fixture.AwayTeamID != (short) -1)
        {
          daysFixtures.Add(fixture);
          if (fixture.IsInternationalMode)
          {
            if (fixtureInternationalTeams.Contains(fixture.HomeTeamID))
            {
              this.GameState = ValidateGameState.State.NotOk;
              duplicateInternationalTeams.Add(fixture.HomeTeamID);
            }
            if (fixtureInternationalTeams.Contains(fixture.AwayTeamID))
            {
              this.GameState = ValidateGameState.State.NotOk;
              duplicateInternationalTeams.Add(fixture.AwayTeamID);
            }
            fixtureInternationalTeams.Add(fixture.HomeTeamID);
            fixtureInternationalTeams.Add(fixture.AwayTeamID);
            internationalFixtureTimes.Add(fixture.Time);
          }
          else
          {
            if (fixtureClubs.Contains(fixture.HomeTeamID))
            {
              this.GameState = ValidateGameState.State.NotOk;
              duplicateClubs.Add(fixture.HomeTeamID);
            }
            if (fixtureClubs.Contains(fixture.AwayTeamID))
            {
              this.GameState = ValidateGameState.State.NotOk;
              duplicateClubs.Add(fixture.AwayTeamID);
            }
            fixtureClubs.Add(fixture.HomeTeamID);
            fixtureClubs.Add(fixture.AwayTeamID);
            clubFixtureTimes.Add(fixture.Time);
          }
        }
      }
    }
    EndOfPreviousDay();

    void EndOfPreviousDay()
    {
      CheckForInternationalClubFixtureClashes();
      LogErrors();
      daysFixtures.Clear();
      fixtureClubs.Clear();
      fixtureInternationalTeams.Clear();
      clubFixtureTimes.Clear();
      internationalFixtureTimes.Clear();
      duplicateClubs.Clear();
      duplicateInternationalTeams.Clear();
      internationalClubClashTimes.Clear();
    }

    void CheckForInternationalClubFixtureClashes()
    {
      foreach (DateTime internationalFixtureTime in internationalFixtureTimes)
      {
        foreach (DateTime clubFixtureTime in clubFixtureTimes)
        {
          if (Math.Abs(internationalFixtureTime.Hour - clubFixtureTime.Hour) <= 2)
          {
            internationalClubClashTimes.Add((internationalFixtureTime, clubFixtureTime));
            this.GameState = ValidateGameState.State.NotOk;
          }
        }
      }
    }

    void LogErrors()
    {
      foreach (short duplicateClub in duplicateClubs)
      {
        short clubId = duplicateClub;
        string matchDetails = string.Empty;
        daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.IsForSpecificTeam(clubId))).ToList<Fixture>().ForEach((Action<Fixture>) (i => matchDetails = $"{matchDetails}{i.HomeClubName} v {i.AwayClubName}, {i.CompetitionName}, "));
        DebugSM.LogError($"Fixture Clash - {Game.clubData(clubId).Name} has duplicate fixtures on {currentFixtureDate}, {matchDetails}");
      }
      foreach (short internationalTeam in duplicateInternationalTeams)
      {
        short clubId = internationalTeam;
        string matchDetails = string.Empty;
        daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.IsForSpecificTeam(clubId))).ToList<Fixture>().ForEach((Action<Fixture>) (i => matchDetails = $"{matchDetails}{i.HomeClubName} v {i.AwayClubName}, {i.CompetitionName}, "));
        DebugSM.LogError($"Fixture Clash - {Game.GetInternationalTeam((int) clubId).Name} has duplicate fixtures on {currentFixtureDate}, {matchDetails}");
      }
      DateTime lastFixtureTime = DateTime.MinValue;
      foreach (DateTime clubFixtureTime in clubFixtureTimes)
      {
        DateTime fixtureTime = clubFixtureTime;
        if (fixtureTime != lastFixtureTime && fixtureTime.Hour - lastFixtureTime.Hour <= 2)
        {
          Fixture fixture1 = daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.Time == lastFixtureTime)).FirstOrDefault<Fixture>();
          Fixture fixture2 = daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.Time == fixtureTime)).FirstOrDefault<Fixture>();
          DebugSM.LogError($"There are club matches scheduled on the same day that are less than 3 hours apart. \nThis will result in match skipping. (comptype:{fixture1.competitiontype},id:{(int) fixture1.CompetitionID},name:{fixture1.CompetitionName},time:{fixture1.Time}) (comptype:{fixture2.competitiontype},id:{(int) fixture2.CompetitionID},name:{fixture2.CompetitionName},time:{fixture2.Time})");
        }
        lastFixtureTime = fixtureTime;
      }
      foreach ((DateTime InternationalTime, DateTime ClubTime) in internationalClubClashTimes)
      {
        DebugSM.LogError($"International and Club Fixture Clash - InternationalTime: {InternationalTime}, ClubTime: {ClubTime}");
        List<Fixture> list1 = daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.Time == ClubTime)).ToList<Fixture>();
        List<Fixture> list2 = daysFixtures.Where<Fixture>((Func<Fixture, bool>) (x => x.Time == InternationalTime)).ToList<Fixture>();
        list1.ForEach((Action<Fixture>) (i => DebugSM.LogError($"{i.HomeClubName} v {i.AwayClubName}, {i.CompetitionName}, ")));
        list2.ForEach((Action<Fixture>) (i => DebugSM.LogError($"{i.HomeClubName} v {i.AwayClubName}, {i.CompetitionName}, ")));
      }
    }
  }

  public enum State
  {
    Ok,
    NotOk,
  }
}
