// Decompiled with JetBrains decompiler
// Type: Awards
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class Awards
{
  public static void Calculate()
  {
    DateTime currentDate = Game.instance.CurrentDate;
    if (currentDate.Day == 1)
      Awards.CalculateMonthlyAwards();
    if (currentDate.Day == 30 && currentDate.Month == 12)
      Awards.AwardGoal50();
    if (currentDate.Day == 28 && currentDate.Month == 3)
      Awards.AwardNxGnBestU19();
    if (currentDate.Day != 10 || currentDate.Month != 6)
      return;
    Awards.CalculateAnnualWorldAwards();
  }

  public static void Process()
  {
    if (Season.IsFirstSeason())
      return;
    DateTime currentDate = Game.instance.CurrentDate;
    if (TimeDateHelpers.GetNthDayOfMonth(3, DayOfWeek.Monday, 9, currentDate.Year) == currentDate)
      Awards.AnnounceWorldPlayerofYearAwards();
    if (!(TimeDateHelpers.GetNthDayOfMonth(3, DayOfWeek.Monday, 10, currentDate.Year) == currentDate))
      return;
    Awards.WorldCleanup();
  }

  private static void CalculateMonthlyAwards()
  {
    ClubPlayerOfTheMonth.Calculate();
    Game.instance.sqLiteService.BeginTransaction();
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      LeagueTeamOfTheMonth.Calculate(league);
      league.UpdateManagerOfTheSeasonScores();
      league.AwardManagerOfTheMonth();
    }
    Game.instance.sqLiteService.EndTransaction();
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.MonthlyAwards);
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.MonthStart);
    PlayerCareerStats.ResetLatestMonthObject();
  }

  private static void AnnounceWorldPlayerofYearAwards()
  {
    string seasonId = Season.GetPreviousSeasonID(Game.instance.g_season.SeasonID);
    if (Game.CurrentUserClub.Association.IsSingleYearSeason())
      seasonId = Game.instance.g_season.SeasonID;
    AwardsContainerList awardsContainerList = Game.instance.sqLiteService.playerAwardTbl.LastSeasonsAwardWinners(seasonId);
    List<int> players = new List<int>();
    if (awardsContainerList.Count() > 2)
    {
      players.Add(awardsContainerList[0].playerid);
      players.Add(awardsContainerList[1].playerid);
      players.Add(awardsContainerList[2].playerid);
      MessageManager.WorldPlayerYear(players);
    }
    if (awardsContainerList.Count() <= 5)
      return;
    players.Clear();
    players.Add(awardsContainerList[3].playerid);
    players.Add(awardsContainerList[4].playerid);
    players.Add(awardsContainerList[5].playerid);
    MessageManager.WorldGoalkeeperYear(players);
  }

  private static void WorldCleanup()
  {
    Game.instance.sqLiteService.playerAwardTbl.RemoveRunnersUp();
  }

  public static void CalculateAnnualLeagueAwards(CountryAssociationID countryId)
  {
    if (countryId == Game.CurrentUserClubAssociationID)
      ClubPlayerOfYear.Calculate();
    foreach (ChosenLeague league in Game.instance.g_season.Leagues)
    {
      if (league.AssocID == countryId)
      {
        LeagueTeamOfTheYear.Calculate(league);
        LeagueGoldenBoot.Calculate(league);
        LeaguePlaymaker.Calculate(league);
        league.AwardManagerOfTheSeason();
      }
    }
  }

  public static void CalculateAnnualContinentalAwards()
  {
    using (Dictionary<CompetitionID, Competition>.ValueCollection.Enumerator enumerator = Game.instance.g_competitions.Values.GetEnumerator())
    {
      if (!enumerator.MoveNext())
        return;
      ContinentalTeamOfTheYear.Calculate(enumerator.Current);
    }
  }

  private static void CalculateAnnualWorldAwards()
  {
    WorldPlayerOfTheYear.Calculate();
    WorldGoalKeeperOfTheYear.Calculate();
  }

  private static void AwardGoal50() => Goal50.Calculate();

  private static void AwardNxGnBestU19() => NxGnBestU19.Calculate();

  public static string GetAwardName(AwardType type)
  {
    if (type == AwardType.NxGnU19 || type == AwardType.Goal50)
      return Translation.GetText(type == AwardType.Goal50 ? "goal50" : "best-u19").Replace("{", "").Replace("}", "");
    string awardName;
    switch (type)
    {
      case AwardType.ClubPlayerMonth:
        awardName = Translation.GetText("award-potm");
        break;
      case AwardType.LeaguePlayerMonth:
        awardName = Translation.GetText("award-potm");
        break;
      case AwardType.LeagueTeamMonth:
        awardName = Translation.GetText("award-totm");
        break;
      case AwardType.ClubPlayerYear:
        awardName = Translation.GetText("award-poty");
        break;
      case AwardType.LeaguePlayerYear:
        awardName = Translation.GetText("award-poty");
        break;
      case AwardType.LeagueYoungPlayerYear:
        awardName = Translation.GetText("award-ypoty");
        break;
      case AwardType.LeagueGoldenBoot:
        awardName = Translation.GetText("award-goldboot");
        break;
      case AwardType.LeagueGoldenGlove:
        awardName = Translation.GetText("award-goldglove");
        break;
      case AwardType.LeaguePlaymaker:
        awardName = Translation.GetText("award-playmaker");
        break;
      case AwardType.LeagueTeamYear:
        awardName = Translation.GetText("award-toty");
        break;
      case AwardType.ContiTeamYear:
        awardName = Translation.GetText("award-toty");
        break;
      case AwardType.WorldPlayerYear:
        awardName = Translation.GetText("award-poty");
        break;
      case AwardType.WorldGKYear:
        awardName = Translation.GetText("world-goalkeeper-year");
        break;
      case AwardType.LeagueManagerMonth:
        awardName = Translation.GetText("award-motm");
        break;
      case AwardType.LeagueManagerYear:
        awardName = Translation.GetText("award-moty");
        break;
      default:
        awardName = "";
        break;
    }
    return awardName;
  }
}
