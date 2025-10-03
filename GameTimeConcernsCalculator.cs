// Decompiled with JetBrains decompiler
// Type: GameTimeConcernsCalculator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class GameTimeConcernsCalculator
{
  private const float MinutesForFullAppearance = 55f;
  private const int MinGamesForTooLittleGameTime = 10;
  private const int MinGamesForTooMuchGameTime = 20;
  private const int RecentNumGames = 5;
  private ExpectedGameTimeRatioByPositionFactory expectedGameTimeByPositionFactory;

  public GameTimeConcernsCalculator()
  {
    this.expectedGameTimeByPositionFactory = new ExpectedGameTimeRatioByPositionFactory();
  }

  public static bool IsGameTimeTooHighForSquadStatus(PlayerData playerData)
  {
    if (playerData.SquadStatus == ePlayerSquadStatus.KeyPlayer || playerData.HandlingPressure == AttributeDiscreteValue.Low || playerData.Ambition == AttributeDiscreteValue.Low)
      return false;
    float minutesForPlayer = GameTimeConcernsCalculator.GetMaxExpectedRatioOfMinutesForPlayer(playerData);
    if ((double) GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData) >= (double) minutesForPlayer && (playerData.Ambition == AttributeDiscreteValue.High || playerData.Loyalty == AttributeDiscreteValue.Low))
    {
      ePlayerSquadStatus status1 = GameTimeConcernsCalculator.GetExpectedSquadStatusFromPlayerGameTime(playerData);
      if (PlayerSquadStatus.Compare(status1, ePlayerSquadStatus.Rotation) > 0)
        status1 = ePlayerSquadStatus.Rotation;
      if (PlayerSquadStatus.Compare(status1, playerData.SquadStatus) > 0)
        return true;
    }
    return false;
  }

  public static bool IsGameTimeTooLowForSquadStatus(PlayerData playerData)
  {
    double actualGameTimeRatio = (double) GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData);
    float minutesForPlayer = GameTimeConcernsCalculator.GetMinExpectedRatioOfMinutesForPlayer(playerData);
    double num = (double) minutesForPlayer;
    return actualGameTimeRatio < num && (double) GameTimeConcernsCalculator.GetRecentActualGameTimeRatio(playerData) < (double) minutesForPlayer;
  }

  public static float GetSeasonActualGameTimeRatio(PlayerData playerData)
  {
    short clubId = playerData.ClubId;
    StatContainer seasonStatsForClub = playerData.CareerStats.GetCurrentSeasonStatsForClub(clubId);
    float potentialNumGamesSoFar = (float) GameTimeConcernsCalculator.GetSeasonPotentialNumGamesSoFar(playerData);
    float num = (float) seasonStatsForClub.GetStat(StatType.Appearances) + (float) seasonStatsForClub.GetStat(StatType.SubstituteAppearances) / 2f;
    if ((double) potentialNumGamesSoFar != 0.0)
      return num / potentialNumGamesSoFar;
    return (double) num <= 0.0 ? 0.0f : 1f;
  }

  public static bool EnoughGamesForTooLittleGameTime(PlayerData playerData)
  {
    return GameTimeConcernsCalculator.GetSeasonPotentialNumGamesSoFar(playerData) >= 10;
  }

  public static bool EnoughGamesForTooMuchGameTime(PlayerData playerData)
  {
    return GameTimeConcernsCalculator.GetSeasonPotentialNumGamesSoFar(playerData) >= 20;
  }

  public static int GetSeasonPotentialNumGamesSoFar(PlayerData playerData)
  {
    int clubId = (int) playerData.ClubId;
    DateTime playerSeasonStartDate = GameTimeConcernsCalculator.GetPlayerSeasonStartDate(playerData);
    List<FixtureScheduleInfo> playedFixturesSince = Game.clubData((short) clubId).GetPlayedFixturesSince(playerSeasonStartDate);
    int potentialNumGamesSoFar = 0;
    foreach (FixtureScheduleInfo fixtureScheduleInfo in playedFixturesSince)
    {
      if (GameTimeConcernsCalculator.IsCompetitiveMatch(fixtureScheduleInfo.Fixture.competitiontype) && !playerData.WasInjured(fixtureScheduleInfo.Date))
        ++potentialNumGamesSoFar;
    }
    return potentialNumGamesSoFar;
  }

  public static float GetRecentActualGameTimeRatio(PlayerData playerData)
  {
    DateTime dateTime = Game.instance.CurrentDate.AddDays(-31.0);
    int num = Game.clubData(playerData.ClubId).GetPlayedFixturesSince(dateTime).Where<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (x => GameTimeConcernsCalculator.IsCompetitiveMatch(x.CompetitionType))).Count<FixtureScheduleInfo>();
    return num > 0 ? (float) Game.CurrentUserClub.PerformanceManager.RecentMinutesPlayed(playerData.Id, dateTime, true) / ((float) num * 55f) : 0.0f;
  }

  public static float GetMinExpectedRatioOfMinutesForPlayer(PlayerData playerData)
  {
    return ExpectedGameTimeRatioByPositionFactory.Create(playerData).CalculateMinExpectedGameTimeRatio(playerData.SquadStatus);
  }

  public static float GetMaxExpectedRatioOfMinutesForPlayer(PlayerData playerData)
  {
    return ExpectedGameTimeRatioByPositionFactory.Create(playerData).CalculateMaxExpectedGameTimeRatio(playerData.SquadStatus);
  }

  public static ePlayerSquadStatus GetExpectedSquadStatusFromPlayerGameTime(PlayerData playerData)
  {
    float actualGameTimeRatio = GameTimeConcernsCalculator.GetSeasonActualGameTimeRatio(playerData);
    ExpectedGameTimeRatio expectedGameTimeRatio = ExpectedGameTimeRatioByPositionFactory.Create(playerData);
    if ((double) actualGameTimeRatio > (double) expectedGameTimeRatio.CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus.FirstTeam))
      return ePlayerSquadStatus.KeyPlayer;
    if ((double) actualGameTimeRatio > (double) expectedGameTimeRatio.CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus.Rotation))
      return ePlayerSquadStatus.FirstTeam;
    return (double) actualGameTimeRatio > (double) expectedGameTimeRatio.CalculateMaxExpectedGameTimeRatio(ePlayerSquadStatus.Backup) ? ePlayerSquadStatus.Rotation : ePlayerSquadStatus.Backup;
  }

  private static DateTime GetPlayerSeasonStartDate(PlayerData playerData)
  {
    Association association = Game.instance.managedClub[Game.instance.g_currUser].Association;
    string currentSeasonId = association.GetCurrentSeasonID();
    short clubId = playerData.ClubId;
    DateTime playerSeasonStartDate = association.GetSeasonStartDate(currentSeasonId);
    int managerId = Game.clubData(clubId).GetManagerId();
    if (managerId >= 0)
    {
      DateTime currentJobStartDate = ManagerList.GetCurrentJobStartDate(managerId);
      if (currentJobStartDate > playerSeasonStartDate)
        playerSeasonStartDate = currentJobStartDate;
    }
    DateTime lastTransferDate = playerData.LastTransferDate;
    if (lastTransferDate > playerSeasonStartDate)
      playerSeasonStartDate = lastTransferDate;
    return playerSeasonStartDate;
  }

  private static bool IsCompetitiveMatch(eCompetitionType competitionType)
  {
    return competitionType != eCompetitionType.Friendly && competitionType != eCompetitionType.PreSeasonComp;
  }
}
