// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.SQLiteAwardsLogger
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class SQLiteAwardsLogger
{
  [Conditional("SQL_LOGGING")]
  public static void AwardGoldenGlove(PlayerData playerData, ChosenLeague chosenLeague)
  {
    StatContainer statContainer = playerData.CareerStats.CurrentLeagueStats(chosenLeague.LeagueDataID);
    if (statContainer == null)
      return;
    int totalAppearances = statContainer.TotalAppearances;
    double averagePerformance = (double) statContainer.GetAveragePerformance(playerData.PrimaryRole);
    statContainer.GetStat(StatType.CleanSheets);
  }

  [Conditional("SQL_LOGGING")]
  public static void AwardPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
    StatContainer statContainer = playerData.CareerStats.CurrentLeagueStats(chosenLeague.LeagueDataID);
    if (statContainer == null)
      return;
    int totalAppearances = statContainer.TotalAppearances;
    double averagePerformance = (double) statContainer.GetAveragePerformance(playerData.PrimaryRole);
  }

  [Conditional("SQL_LOGGING")]
  public static void AwardYoungPlayerOfTheYear(PlayerData playerData, ChosenLeague chosenLeague)
  {
    StatContainer statContainer = playerData.CareerStats.CurrentLeagueStats(chosenLeague.LeagueDataID);
    if (statContainer == null)
      return;
    int totalAppearances = statContainer.TotalAppearances;
    double averagePerformance = (double) statContainer.GetAveragePerformance(playerData.PrimaryRole);
  }

  [Conditional("SQL_LOGGING")]
  public static void AddClubPlayerOfTheYear(PlayerData playerData, short clubId)
  {
    StatContainer seasonStatsForClub = playerData.CareerStats.GetCurrentSeasonStatsForClub(clubId);
    if (seasonStatsForClub == null)
      return;
    int totalAppearances = seasonStatsForClub.TotalAppearances;
    double averagePerformance = (double) seasonStatsForClub.GetAveragePerformance(playerData.PrimaryRole);
  }

  [Conditional("SQL_LOGGING")]
  public static void AddPlayerOfTheMonth(PlayerData playerData, short clubId)
  {
    StatContainer statContainer = playerData.CareerStats.LatestMonthStats.TotalStatsForClubLeague(clubId);
    if (statContainer == null)
      return;
    int totalAppearances = statContainer.TotalAppearances;
    double averagePerformance = (double) statContainer.GetAveragePerformance(playerData.PrimaryRole);
  }
}
