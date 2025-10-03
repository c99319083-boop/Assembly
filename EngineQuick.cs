// Decompiled with JetBrains decompiler
// Type: EngineQuick
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class EngineQuick
{
  public const byte GoalTypeOpenPlay = 0;
  public const byte GoalTypePenalty = 1;
  public const byte GoalTypeSetPiece = 2;
  public const byte GoalTypeCorner = 3;
  public const byte GoalTypeOwnGoal = 4;
  public const byte AssistTypeOpenPlay = 0;
  public const byte AssistTypeSetPiece = 1;
  public const byte AssistTypeCorner = 2;
  private static List<EngineQuick_TmStats> TeamStats = new List<EngineQuick_TmStats>()
  {
    new EngineQuick_TmStats(),
    new EngineQuick_TmStats()
  };
  private static int[] EventType = new int[91];
  private static int[] EventGoalType = new int[91];
  private static int[] EventAssistType = new int[91];
  private static PlayerSquad[] MatchPlayerSquads = new PlayerSquad[2];
  private const int DEFENDERSHOTCHANCE = 1;
  private const int MIDFIELDERSHOTCHANCE = 5;
  private const int ATTACKERSHOTCHANCE = 50;
  private const int DEFENDERASSISTCHANCE = 10;
  private const int MIDFIELDERASSISTCHANCE = 50;
  private const int ATTACKERASSISTCHANCE = 35;
  private const byte EQ_BIG_SCORE_WIN = 3;
  private const short EQ_CHANCE_RED = 330;
  private const byte EQ_CHANCE_YELLOW = 9;
  private const byte EQ_CHANCE_INJURY = 24;
  private const byte EQ_CHANCE_OWNGOAL = 240 /*0xF0*/;
  private const byte EQ_CHANCE_SUB = 2;
  private const byte EQ_RED_INCREASE = 20;
  private const byte EQ_YELLOW_INCREASE = 2;
  private const byte EQ_CHANCE_PENALTY_GOAL = 25;
  private const byte EQ_CHANCE_SETPIECE_GOAL = 10;
  private const short EQ_CHANCE_CORNER_GOAL = 4000;
  private const byte EQ_CHANCE_SETPIECE_ASSIST = 10;
  private const byte EQ_CHANCE_CORNER_ASSIST = 25;
  private const byte EQ_CAT_EVENT_RED = 1;
  private const byte EQ_CAT_EVENT_YELLOW = 2;
  private const byte EQ_CAT_EVENT_INJURY = 4;
  private const byte EQ_CAT_EVENT_GOAL = 8;
  private const byte EQ_CAT_EVENT_OWNGOAL = 16 /*0x10*/;
  private const byte EQ_CAT_EVENT_SUB = 32 /*0x20*/;
  private const byte EQ_MAX_EVENTS = 91;

  public static bool IsTimeUsed(int eq_event_type, int eventtype)
  {
    if (eq_event_type == 0)
      return false;
    if ((eq_event_type & 1) == 0 && (eq_event_type & 2) == 0)
      return true;
    return true;
  }

  public static bool IsPlyOnPitch(int teamix, int plyix, int time)
  {
    return EngineQuick.TeamStats[teamix].timestart[plyix] != (short) -1 && time >= (int) EngineQuick.TeamStats[teamix].timestart[plyix] && time <= (int) EngineQuick.TeamStats[teamix].timefinish[plyix];
  }

  public static int GetGoalScorer(Team tm, int time, int whichSide)
  {
    Span<int> span = stackalloc int[tm.lineup.Length];
    int num1 = 0;
    for (int plyix = 0; plyix < tm.lineup.Length; ++plyix)
    {
      int num2 = 0;
      if (EngineQuick.IsPlyOnPitch(whichSide, plyix, time))
      {
        switch (Game.playerData(tm.lineup[plyix]).PrimaryRole)
        {
          case ePlayerPosition.Defender:
            num2 = 1;
            break;
          case ePlayerPosition.Midfielder:
            num2 = 5;
            break;
          case ePlayerPosition.Attacker:
            num2 = 50;
            break;
        }
        num1 += (int) tm.plyrating[plyix] * num2;
        span[plyix] = num1;
      }
      else
        span[plyix] = -1;
    }
    int num3 = Game.instance.Random.GetRand() % num1;
    int goalScorer = 0;
    for (int index = 0; index < tm.lineup.Length; ++index)
    {
      if (num3 < span[index])
      {
        goalScorer = index;
        break;
      }
    }
    return goalScorer;
  }

  public static int GetGoalAssist(Team tm, int scorer, int time, int whichSide)
  {
    Span<int> span = stackalloc int[tm.lineup.Length];
    int num1 = 0;
    for (int plyix = 0; plyix < tm.lineup.Length; ++plyix)
    {
      int num2 = 0;
      if (plyix != scorer && EngineQuick.IsPlyOnPitch(whichSide, plyix, time))
      {
        switch (Game.playerData(tm.lineup[plyix]).PrimaryRole)
        {
          case ePlayerPosition.Defender:
            num2 = 10;
            break;
          case ePlayerPosition.Midfielder:
            num2 = 50;
            break;
          case ePlayerPosition.Attacker:
            num2 = 35;
            break;
        }
        num1 += (int) tm.plyrating[plyix] * num2;
        span[plyix] = num1;
      }
      else
        span[plyix] = -1;
    }
    int num3 = Game.instance.Random.GetRand() % num1;
    int goalAssist = 0;
    for (int index = 0; index < tm.lineup.Length; ++index)
    {
      if (num3 < span[index])
      {
        goalAssist = index;
        break;
      }
    }
    return goalAssist;
  }

  private static int GetOwnGoalScorer(Team tm)
  {
    Span<int> span = stackalloc int[18];
    int num = 0;
    for (int index = 0; index < 18 && num < span.Length; ++index)
    {
      if ((Game.playerData(tm.lineup[index]).Position & 1) != 0)
        span[num++] = index;
    }
    for (int index = 0; index < 18 && num < span.Length; ++index)
    {
      if ((Game.playerData(tm.lineup[index]).Position & 14) != 0)
        span[num++] = index;
    }
    for (int index = 0; index < 18 && num < span.Length; ++index)
    {
      if ((Game.playerData(tm.lineup[index]).Position & 8176) != 0)
        span[num++] = index;
    }
    for (int index = 0; index < 18 && num < span.Length; ++index)
    {
      if ((Game.playerData(tm.lineup[index]).Position & 57344 /*0xE000*/) != 0)
        span[num++] = index;
    }
    return span[Game.instance.Random.GetRand() % (Game.instance.Random.GetRand() % 18 + 1)];
  }

  public static int FindMoM()
  {
    int num1 = 18;
    int index1 = 0;
    int index2 = 0;
    int num2 = 0;
    int num3 = 0;
    for (int index3 = 0; index3 < 2; ++index3)
    {
      for (int index4 = 0; index4 < num1; ++index4)
      {
        int num4 = (int) EngineQuick.TeamStats[index3].timestart[index4];
        int num5 = (int) EngineQuick.TeamStats[index3].timefinish[index4] - num4;
        if (EngineQuick.TeamStats[index3].performance[index4] > num2 && num5 >= 45)
        {
          index1 = index4;
          index2 = index3;
          num2 = EngineQuick.TeamStats[index3].performance[index4];
          num3 = EngineQuick.TeamStats[index3].goal[index4];
        }
        else if (EngineQuick.TeamStats[index3].performance[index4] == num2 && num5 >= 45 && EngineQuick.TeamStats[index3].goal[index4] > num3)
        {
          index1 = index4;
          index2 = index3;
          num2 = EngineQuick.TeamStats[index3].performance[index4];
          num3 = EngineQuick.TeamStats[index3].goal[index4];
        }
      }
    }
    EngineQuick.TeamStats[index2].ismon[index1] = 1;
    return Game.instance.g_tm[index2].lineup[index1];
  }

  public static void PlayFixture(Fixture fixture, DateTime fixturetime)
  {
    FixtureHelper fixtureHelper = fixture.GetFixtureHelper();
    Game.instance.g_fixtureTime = fixturetime;
    for (int index = 0; index < 91; ++index)
    {
      EngineQuick.EventType[index] = 0;
      EngineQuick.EventGoalType[index] = 0;
      EngineQuick.EventAssistType[index] = 0;
    }
    Team[] gTm = Game.instance.g_tm;
    fixture.InitPreMatch();
    int num1 = 18;
    if (fixture.IsPlayed)
      return;
    EngineQuick.TeamStats[0].Initialise();
    EngineQuick.TeamStats[1].Initialise();
    Span<int> span = stackalloc int[2];
    if (gTm[0].lineup != null && gTm[1].lineup != null)
    {
      span[0] = 0;
      span[1] = 0;
      for (int index1 = 0; index1 < 2; ++index1)
      {
        fixture.fixtureClubs[index1].formationId = gTm[index1].formationid;
        EngineQuick.MatchPlayerSquads[index1] = !fixture.IsClubMode ? Game.GetInternationalTeam((int) gTm[index1].teamID).Squad : Game.instance.g_ClubData[(int) gTm[index1].teamID].squad;
        int count = EngineQuick.MatchPlayerSquads[index1].Count;
        for (int index2 = 0; index2 < 11; ++index2)
        {
          for (int index3 = 0; index3 < count; ++index3)
          {
            if (gTm[index1].lineup[index2] == EngineQuick.MatchPlayerSquads[index1][index3].Id)
            {
              span[index1] += (int) EngineQuick.MatchPlayerSquads[index1].MatchdayRatings(index3);
              break;
            }
          }
        }
      }
      fixture.HomeScore((byte) 0);
      fixture.AwayScore((byte) 0);
      if (span[0] > span[1])
      {
        if (span[0] - span[1] > 2)
        {
          fixture.HomeScore((byte) (Game.instance.Random.GetRand() % 100 * 7 / 130 | 0));
          fixture.AwayScore((byte) (Game.instance.Random.GetRand() % 100 * 3 / 140 | 0));
        }
        else
        {
          fixture.HomeScore((byte) (Game.instance.Random.GetRand() % 100 * 7 / 130 | 0));
          fixture.AwayScore((byte) (Game.instance.Random.GetRand() % 100 * 3 / 130 | 0));
        }
      }
      else if (span[1] > span[0])
      {
        if (span[1] - span[0] > 2)
        {
          fixture.AwayScore((byte) (Game.instance.Random.GetRand() % 100 * 7 / 130 | 0));
          fixture.HomeScore((byte) (Game.instance.Random.GetRand() % 100 * 3 / 140 | 0));
        }
        else
        {
          fixture.AwayScore((byte) (Game.instance.Random.GetRand() % 100 * 7 / 130 | 0));
          fixture.HomeScore((byte) (Game.instance.Random.GetRand() % 100 * 3 / 130 | 0));
        }
      }
      else
      {
        fixture.HomeScore((byte) (Game.instance.Random.GetRand() % 100 * 5 / 130 | 0));
        fixture.AwayScore(fixture.homeScore);
      }
      bool flag1 = false;
      if (fixtureHelper.GoesToPenaltiesIfTied())
      {
        if (fixtureHelper.IsRound2Legs())
        {
          Fixture2LegHelper fixture2LegHelper = new Fixture2LegHelper(fixture);
          flag1 = fixture2LegHelper.homeInLeg1OverallAggregate() == fixture2LegHelper.awayInLeg1OverallAggregate();
        }
        else
          flag1 = (int) fixture.homeScore == (int) fixture.awayScore;
      }
      if (flag1)
      {
        byte[] penScore = Helpers.GetPenScore(Game.instance.Random.GetRand() % 100, Game.instance.Random.GetRand() % 2 == 0);
        fixture.setPenalties((sbyte) penScore[0], (sbyte) penScore[1]);
      }
      Fixture.FixtureResult fixtureResult = (int) fixture.homeScore <= (int) fixture.awayScore ? ((int) fixture.homeScore >= (int) fixture.awayScore ? Fixture.FixtureResult.Draw : Fixture.FixtureResult.AwayWin) : Fixture.FixtureResult.HomeWin;
      int num2 = (int) fixture.homeScore >= (int) fixture.awayScore + (3 + Game.instance.Random.GetRand() % 2) || (int) fixture.awayScore >= (int) fixture.homeScore + (3 + Game.instance.Random.GetRand() % 2) ? 1 : 0;
      int num3 = 0;
      int num4 = 0;
      int num5 = 0;
      int index4 = 0;
      for (int index5 = 0; index5 < 2; ++index5)
      {
        int num6;
        int num7;
        if (num3 == 1 && Game.instance.Random.GetRand() % 4 == 0)
        {
          num6 = 165;
          num7 = 4;
        }
        else
        {
          num6 = 330;
          num7 = 9;
        }
        if (gTm[index5].tacklingstyle > (byte) 3)
        {
          int num8 = (int) gTm[index5].tacklingstyle - 3;
          num6 -= 20 * num8;
          num7 -= 2 * num8;
        }
        if (num7 <= 0)
          num7 = 1;
        if (num6 <= 0)
          num6 = 1;
        int num9 = 25;
        int num10 = 10;
        int num11 = 10;
        if (gTm[1 - index5].tacklingstyle > (byte) 3)
        {
          int num12 = (int) gTm[1 - index5].tacklingstyle - 3;
          num9 -= num12;
          num10 -= num12;
          num11 -= num12;
        }
        if (num9 <= 0)
          num9 = 1;
        if (num10 <= 0)
          num10 = 1;
        if (num11 <= 0)
          num11 = 1;
        for (int index6 = 0; index6 < EngineQuick.GetMaxSubs(); ++index6)
        {
          if (Game.instance.Random.GetRand() % 2 == 0)
          {
            short _time = (short) (Game.instance.Random.GetRand() % 51 + 30);
            while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) _time], 32 /*0x20*/))
              _time = (short) (Game.instance.Random.GetRand() % 51 + 30);
            int index7 = Game.instance.Random.GetRand() % 10 + 1;
            while (EngineQuick.TeamStats[index5].timefinish[index7] < (short) 90)
              index7 = Game.instance.Random.GetRand() % 10 + 1;
            int num13 = 0;
            int position1 = Game.playerData(gTm[index5].lineup[index7]).Position;
            if ((position1 & 14) != 0)
              num13 = 14;
            else if ((position1 & 8176) != 0)
              num13 = 8176;
            else if ((position1 & 57344 /*0xE000*/) != 0)
              num13 = 57344 /*0xE000*/;
            int num14 = 0;
            for (int index8 = 11; index8 < 18; ++index8)
            {
              index4 = index8;
              int position2 = Game.playerData(gTm[index5].lineup[index4]).Position;
              if ((position2 & 1) == 0 && (position2 & num13) != 0 && EngineQuick.TeamStats[index5].timestart[index4] == (short) -1)
              {
                num14 = 1;
                break;
              }
            }
            if (num14 == 0)
            {
              index4 = Game.instance.Random.GetRand() % EngineQuick.GetMaxSubs() + 11;
              bool flag2 = false;
              for (int index9 = 0; index9 < EngineQuick.GetMaxSubs() + 11; ++index9)
              {
                if (EngineQuick.TeamStats[index5].timestart[index9] == (short) -1 && Game.playerData(gTm[index5].lineup[index9]).Position != 1)
                  flag2 = true;
              }
              if (flag2)
              {
                while (EngineQuick.TeamStats[index5].timestart[index4] != (short) -1 || (Game.playerData(gTm[index5].lineup[index4]).Position & 1) != 0)
                  index4 = Game.instance.Random.GetRand() % EngineQuick.GetMaxSubs() + 11;
              }
              else
                break;
            }
            fixture.addSub(gTm[index5].lineup[index7], gTm[index5].lineup[index4], (int) _time);
            EngineQuick.TeamStats[index5].timefinish[index7] = _time;
            EngineQuick.TeamStats[index5].timestart[index4] = _time;
            EngineQuick.TeamStats[index5].timefinish[index4] = (short) 90;
            EngineQuick.EventType[(int) _time] |= 32 /*0x20*/;
          }
        }
        for (int index10 = 0; index10 < 6; ++index10)
        {
          if (Game.instance.Random.GetRand() % num6 == 0)
          {
            short index11 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) index11], 1))
              index11 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            int plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
            while (!EngineQuick.IsPlyOnPitch(index5, plyix, (int) index11))
              plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
            if (EngineQuick.TeamStats[index5].red[plyix] <= 0)
            {
              fixture.addRed(gTm[index5].lineup[plyix], (int) index11);
              EngineQuick.TeamStats[index5].red[plyix] = 1;
              EngineQuick.TeamStats[index5].timefinish[plyix] = index11;
              EngineQuick.EventType[(int) index11] |= 1;
            }
          }
        }
        for (int index12 = 0; index12 < 6; ++index12)
        {
          if (Game.instance.Random.GetRand() % num7 == 0)
          {
            short index13 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) index13], 2))
              index13 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            int plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
            while (!EngineQuick.IsPlyOnPitch(index5, plyix, (int) index13))
              plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
            if (EngineQuick.TeamStats[index5].red[plyix] <= 0)
            {
              if (EngineQuick.TeamStats[index5].yellow[plyix] == 0)
              {
                fixture.addYellow(gTm[index5].lineup[plyix], (int) index13);
                EngineQuick.TeamStats[index5].yellow[plyix] = 1;
                EngineQuick.EventType[(int) index13] |= 2;
              }
              else
              {
                fixture.addYellow(gTm[index5].lineup[plyix], (int) index13);
                ++EngineQuick.TeamStats[index5].yellow[plyix];
                EngineQuick.EventType[(int) index13] |= 2;
                fixture.addRed(gTm[index5].lineup[plyix], (int) index13);
                EngineQuick.TeamStats[index5].red[plyix] = 1;
                EngineQuick.TeamStats[index5].timefinish[plyix] = index13;
                EngineQuick.EventType[(int) index13] |= 1;
              }
            }
          }
        }
        bool flag3 = true;
        if (fixture.IsInternationalMode || fixture.competitiontype == eCompetitionType.Continental)
        {
          flag3 = false;
        }
        else
        {
          short currentUserClubId = Game.GetCurrentUserClubID();
          if (currentUserClubId != (short) -1)
          {
            CountryAssociationID associationId = Game.clubData(currentUserClubId).AssociationId;
            if (Game.clubData(fixture.HomeTeamID).AssociationId != associationId || Game.clubData(fixture.AwayTeamID).AssociationId != associationId)
              flag3 = false;
          }
        }
        if (flag3)
        {
          for (int index14 = 0; index14 < 6; ++index14)
          {
            if (Game.instance.Random.GetRand() % 24 == 0)
            {
              short index15 = (short) (Game.instance.Random.GetRand() % 90 + 1);
              while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) index15], 4))
                index15 = (short) (Game.instance.Random.GetRand() % 90 + 1);
              int plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
              while (!EngineQuick.IsPlyOnPitch(index5, plyix, (int) index15))
                plyix = Game.instance.Random.GetRand() % (num1 - 1) + 1;
              int num15 = Game.instance.Random.GetRand() % (Game.instance.Random.GetRand() % (Game.instance.Random.GetRand() % 83 + 1) + 1) + 2;
              List<int> injuryIdsFromLength = InjuriesData.GetInjuryIDsFromLength(num15);
              int _type = 0;
              if (injuryIdsFromLength.Count > 0)
                _type = injuryIdsFromLength[Game.instance.Random.GetRand() % injuryIdsFromLength.Count];
              fixture.addInjury(gTm[index5].lineup[plyix], (int) index15, num15, _type);
              EngineQuick.TeamStats[index5].injury[plyix] = 1;
              EngineQuick.TeamStats[index5].timefinish[plyix] = index15;
              EngineQuick.EventType[(int) index15] |= 4;
            }
          }
        }
        for (int index16 = 0; index16 < (int) fixture.score[index5]; ++index16)
        {
          if (Game.instance.Random.GetRand() % 240 /*0xF0*/ == 0)
          {
            short index17 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) index17], 16 /*0x10*/))
              index17 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            int ownGoalScorer = EngineQuick.GetOwnGoalScorer(gTm[1 - index5]);
            while (!EngineQuick.IsPlyOnPitch(1 - index5, ownGoalScorer, (int) index17))
              ownGoalScorer = EngineQuick.GetOwnGoalScorer(gTm[1 - index5]);
            EngineQuick.EventType[(int) index17] |= 16 /*0x10*/;
            EngineQuick.EventGoalType[(int) index17] = 4;
            EngineQuick.EventAssistType[(int) index17] = 0;
            fixture.addGoal(gTm[1 - index5].lineup[ownGoalScorer], (int) index17, EngineQuick.EventGoalType[(int) index17]);
            ++EngineQuick.TeamStats[1 - index5].owngoal[ownGoalScorer];
          }
          else
          {
            short index18 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            while (EngineQuick.IsTimeUsed(EngineQuick.EventType[(int) index18], 8))
              index18 = (short) (Game.instance.Random.GetRand() % 90 + 1);
            EngineQuick.EventType[(int) index18] |= 8;
            int scorer;
            if (Game.instance.Random.GetRand() % num9 == 0 && EngineQuick.IsPlyOnPitch(index5, (int) gTm[index5].penaltytaker, (int) index18))
            {
              scorer = (int) gTm[index5].penaltytaker;
              EngineQuick.EventGoalType[(int) index18] = 1;
              EngineQuick.EventAssistType[(int) index18] = 0;
            }
            else if (Game.instance.Random.GetRand() % num10 == 0 && EngineQuick.IsPlyOnPitch(index5, (int) gTm[index5].deadballtakerleft, (int) index18))
            {
              scorer = (int) gTm[index5].deadballtakerleft;
              EngineQuick.EventGoalType[(int) index18] = 2;
              EngineQuick.EventAssistType[(int) index18] = 0;
            }
            else if (Game.instance.Random.GetRand() % 4000 == 0 && EngineQuick.IsPlyOnPitch(index5, (int) gTm[index5].cornertakerleft, (int) index18))
            {
              scorer = (int) gTm[index5].cornertakerleft;
              EngineQuick.EventGoalType[(int) index18] = 3;
              EngineQuick.EventAssistType[(int) index18] = 0;
            }
            else
            {
              scorer = EngineQuick.GetGoalScorer(gTm[index5], (int) index18, index5);
              EngineQuick.EventGoalType[(int) index18] = 0;
              int index19;
              if (Game.instance.Random.GetRand() % num11 == 0 && EngineQuick.IsPlyOnPitch(index5, (int) gTm[index5].deadballtakerleft, (int) index18) && (int) gTm[index5].deadballtakerleft != scorer)
              {
                index19 = (int) gTm[index5].deadballtakerleft;
                EngineQuick.EventAssistType[(int) index18] = 1;
              }
              else if (Game.instance.Random.GetRand() % 25 == 0 && EngineQuick.IsPlyOnPitch(index5, (int) gTm[index5].cornertakerleft, (int) index18) && (int) gTm[index5].cornertakerleft != scorer)
              {
                index19 = (int) gTm[index5].cornertakerleft;
                EngineQuick.EventAssistType[(int) index18] = 2;
              }
              else
              {
                index19 = EngineQuick.GetGoalAssist(gTm[index5], scorer, (int) index18, index5);
                EngineQuick.EventAssistType[(int) index18] = 0;
              }
              fixture.addAssist(gTm[index5].lineup[index19], (int) index18, EngineQuick.EventAssistType[(int) index18]);
              ++EngineQuick.TeamStats[index5].assist[index19];
              ++num5;
            }
            num4 = fixture.addGoal(gTm[index5].lineup[scorer], (int) index18, EngineQuick.EventGoalType[(int) index18]);
            ++EngineQuick.TeamStats[index5].goal[scorer];
          }
          ++num4;
        }
      }
      int matchSkillAverage = (span[0] + span[1]) / 22;
      EngineQuick.CalculateTeamPlayerPerformance(0, fixture.tm1, matchSkillAverage, EngineQuick.MatchPlayerSquads[0]);
      EngineQuick.CalculateTeamPlayerPerformance(1, fixture.tm2, matchSkillAverage, EngineQuick.MatchPlayerSquads[1]);
      FixtureClub fixtureClub1 = fixture.fixtureClubs[0];
      FixtureClub fixtureClub2 = fixture.fixtureClubs[1];
      switch (fixtureResult)
      {
        case Fixture.FixtureResult.HomeWin:
          fixtureClub1.shotsongoal = (byte) (9 + (Game.instance.Random.GetRand() % 5 + Game.instance.Random.GetRand() % 5));
          if ((int) fixtureClub1.shotsongoal > (int) fixtureClub2.shotsongoal)
          {
            fixtureClub1.possession = (byte) (58 - Game.instance.Random.GetRand() % 15);
          }
          else
          {
            fixtureClub1.shotsongoal += (byte) 3;
            fixtureClub1.possession = (byte) (55 - Game.instance.Random.GetRand() % 10);
          }
          if (num2 == 1)
            fixtureClub1.possession = (byte) Math.Max(54, (int) fixtureClub1.possession + 10);
          fixtureClub2.shotsongoal = (byte) (4 + (Game.instance.Random.GetRand() % 6 + Game.instance.Random.GetRand() % 6));
          fixtureClub2.possession = (byte) (100U - (uint) fixtureClub1.possession);
          break;
        case Fixture.FixtureResult.AwayWin:
          fixtureClub2.shotsongoal = (byte) (9 + (Game.instance.Random.GetRand() % 5 + Game.instance.Random.GetRand() % 5));
          if ((int) fixtureClub2.shotsongoal > (int) fixtureClub1.shotsongoal)
          {
            fixtureClub2.possession = (byte) (60 - Game.instance.Random.GetRand() % 20);
          }
          else
          {
            fixtureClub2.shotsongoal += (byte) 3;
            fixtureClub2.possession = (byte) (55 - Game.instance.Random.GetRand() % 15);
          }
          if (num2 == 1)
          {
            fixtureClub1.shotsongoal = (byte) (4 + (Game.instance.Random.GetRand() % 6 + Game.instance.Random.GetRand() % 6));
            fixtureClub2.possession = (byte) Math.Max(54, (int) fixtureClub2.possession + 10);
          }
          fixtureClub1.shotsongoal = (byte) (4 + (Game.instance.Random.GetRand() % 6 + Game.instance.Random.GetRand() % 6));
          fixtureClub1.possession = (byte) (100U - (uint) fixtureClub2.possession);
          break;
        default:
          fixtureClub1.shotsongoal = (byte) (7 + (Game.instance.Random.GetRand() % 5 + Game.instance.Random.GetRand() % 5));
          fixtureClub2.shotsongoal = (byte) (7 + (Game.instance.Random.GetRand() % 5 + Game.instance.Random.GetRand() % 5));
          fixtureClub1.possession = (byte) (45 + Game.instance.Random.GetRand() % 10);
          fixtureClub2.possession = (byte) (100U - (uint) fixtureClub1.possession);
          break;
      }
      fixtureClub1.shotsontarget = (byte) ((uint) fixtureClub1.shotsongoal - (uint) (Game.instance.Random.GetRand() % (int) fixtureClub1.shotsongoal + 1));
      fixtureClub2.shotsontarget = (byte) ((uint) fixtureClub2.shotsongoal - (uint) (Game.instance.Random.GetRand() % (int) fixtureClub2.shotsongoal + 1));
      fixtureClub1.shotsongoal = Math.Max(fixtureClub1.shotsongoal, fixture.homeScore);
      fixtureClub2.shotsongoal = Math.Max(fixtureClub2.shotsongoal, fixture.awayScore);
      fixtureClub1.shotsontarget = Math.Max(fixtureClub1.shotsontarget, fixture.homeScore);
      fixtureClub2.shotsontarget = Math.Max(fixtureClub2.shotsontarget, fixture.awayScore);
      fixture.manofmatch = EngineQuick.FindMoM();
      fixtureClub1.managerId = (short) Game.clubData(fixture.HomeTeamID).GetManagerId();
      fixtureClub2.managerId = (short) Game.clubData(fixture.AwayTeamID).GetManagerId();
      fixtureClub1.corners = (byte) (3 + Game.instance.Random.GetRand() % 6);
      fixtureClub2.corners = (byte) (3 + Game.instance.Random.GetRand() % 6);
      if ((int) fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId || (int) fixture.AwayTeamID == (int) Game.instance.CurrentManagedClubId)
        Matchday.AddFixtureClubMessages(fixture, fixturetime);
      fixture.isPlayed = true;
    }
    else
    {
      DebugSM.LogError("ENGINEQUICK_playfixture - ERROR - one of the teams could not field a side - setting score to 0-0 for now");
      fixture.Score(0, (byte) 0);
      fixture.Score(1, (byte) 0);
    }
    if (Game.debugForceResults == Game.DebugForceResults.OFF)
      return;
    fixture.DebugForceResult();
  }

  private static int GetMaxSubs() => NumberOfSubs.GetMaxSubsInGame();

  private static void CalculateTeamPlayerPerformance(
    int WhichTeam,
    FixturePlayer[] fixturePlayers,
    int matchSkillAverage,
    PlayerSquad clubPlayers)
  {
    byte num1 = 0;
    Team[] gTm = Game.instance.g_tm;
    for (int index1 = 0; index1 < 18; ++index1)
    {
      int num2 = 0;
      if (clubPlayers[index1].Id == gTm[WhichTeam].lineup[index1])
      {
        num2 = (int) clubPlayers.MatchdayRatings(index1);
      }
      else
      {
        for (int index2 = 0; index2 < clubPlayers.Count; ++index2)
        {
          if (clubPlayers[index2].Id == gTm[WhichTeam].lineup[index1])
          {
            num2 = (int) clubPlayers.MatchdayRatings(index2);
            break;
          }
        }
      }
      if (EngineQuick.TeamStats[WhichTeam].timestart[index1] >= (short) 0 && EngineQuick.TeamStats[WhichTeam].timefinish[index1] > (short) 0)
      {
        int num3 = num2 - matchSkillAverage;
        if (num3 == 0)
          num1 = (byte) Game.instance.Random.GetRand(6, 7);
        else if (num3 > 0)
          num1 = num3 > 1 ? (byte) Game.instance.Random.GetRand(7, 8) : (byte) Game.instance.Random.GetRand(6, 8);
        else if (num3 < 0)
          num1 = num3 < -2 ? (num3 < -5 ? (byte) Game.instance.Random.GetRand(4, 6) : (byte) Game.instance.Random.GetRand(5, 6)) : (byte) Game.instance.Random.GetRand(5, 7);
        if (EngineQuick.TeamStats[WhichTeam].owngoal[index1] > 0)
          --num1;
        if (EngineQuick.TeamStats[WhichTeam].red[index1] > 0)
          num1 -= (byte) 2;
        else if (EngineQuick.TeamStats[WhichTeam].yellow[index1] > 0)
          --num1;
        byte val1 = Math.Max(num1, (byte) 3);
        int num4 = EngineQuick.TeamStats[WhichTeam].goal[index1] + EngineQuick.TeamStats[WhichTeam].assist[index1];
        if (num4 == 1)
          ++val1;
        if (num4 == 2)
          val1 += (byte) 2;
        if (num4 > 2)
          val1 = (byte) 10;
        num1 = Math.Min(val1, (byte) 10);
      }
      else
        num1 = (byte) 0;
      EngineQuick.TeamStats[WhichTeam].performance[index1] = (int) num1;
      fixturePlayers[index1].Update(gTm[WhichTeam].lineup[index1], EngineQuick.TeamStats[WhichTeam].timestart[index1], EngineQuick.TeamStats[WhichTeam].timefinish[index1], num1);
    }
  }
}
