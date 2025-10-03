// Decompiled with JetBrains decompiler
// Type: RandomEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class RandomEvent
{
  public const int LOW_BALANCE_PROMPT_CHANCE = 500;
  public static bool MEDIA_QUESTIONS_ON = true;
  public static bool MEDIA_QUESTION_SENT_TODAY = false;

  public static bool SendMediaQuestion(RandomEvent.QuestionType type, Fixture fix)
  {
    if (!RandomEvent.MEDIA_QUESTION_SENT_TODAY)
    {
      switch (type)
      {
        case RandomEvent.QuestionType.LowBalance:
          RandomEvent.isLowBalanceEvent();
          break;
        case RandomEvent.QuestionType.NextFixture:
          RandomEvent.MEDIA_QUESTION_SENT_TODAY = RandomEvent.IsNextFixtureEvent(fix);
          break;
      }
    }
    return RandomEvent.MEDIA_QUESTION_SENT_TODAY;
  }

  public static void isLowBalanceEvent()
  {
    if (!RandomEvent.MEDIA_QUESTIONS_ON || Game.instance.Random.GetRand(500) >= 5 || Game.instance.CurrentManagedClub.Balance >= (double) (Economy.CalcStartBalance(Game.CurrentUserClubData) / 2))
      return;
    MessageManager.RandevLowBalance();
    RandomEvent.MEDIA_QUESTION_SENT_TODAY = true;
    if (TasklistManager.ContainsType(TaskType.LowFinances))
      return;
    TasklistManager.CreateTask(TaskType.LowFinances, true, 96 /*0x60*/);
  }

  public static bool IsNextFixtureEvent(Fixture fixture)
  {
    if (!RandomEvent.MEDIA_QUESTIONS_ON)
      return false;
    short currentManagedClubId = Game.instance.CurrentManagedClubId;
    short clubid2 = (int) fixture.HomeTeamID == (int) currentManagedClubId ? fixture.AwayTeamID : fixture.HomeTeamID;
    List<byte> byteList = new List<byte>()
    {
      (byte) 0,
      (byte) 1,
      (byte) 2,
      (byte) 3,
      (byte) 4,
      (byte) 5,
      (byte) 6,
      (byte) 7,
      (byte) 8
    };
    bool flag = false;
    List<int> intList = new List<int>();
    int playerID = -1;
    if (!fixture.IsForSpecificTeam(currentManagedClubId))
      return false;
    List<int> performingPlayer = Game.instance.CurrentManagedClub.GetUnderPerformingPlayer();
    if (performingPlayer != null)
      playerID = performingPlayer[Game.instance.Random.GetRand(performingPlayer.Count - 1)];
    Game.instance.CurrentManagedClub.GetKeyPlayer();
    int num = (int) byteList[Game.instance.Random.GetRand(byteList.Count - 1)];
    if (Club.AreRivals(currentManagedClubId, clubid2) && fixture.competitiontype != eCompetitionType.Friendly)
    {
      Messages.GetNewestMessage();
      switch (num)
      {
        case 0:
          MessageManager.RandevBigGameRivalsA(fixture);
          flag = true;
          break;
        case 1:
          MessageManager.RandevBigGameRivalsB(fixture);
          flag = true;
          break;
        case 4:
          if (playerID > -1)
          {
            MessageManager.RandevBigGameRivalsD(fixture, playerID);
            flag = true;
            break;
          }
          break;
        case 5:
          if (playerID > -1)
          {
            MessageManager.RandevBigGameRivalsD(fixture, playerID);
            flag = true;
            break;
          }
          break;
      }
    }
    else
    {
      switch (fixture.competitiontype)
      {
        case eCompetitionType.Cup:
        case eCompetitionType.Continental:
          if (Club.IsKeyGame(currentManagedClubId, clubid2))
          {
            Messages.GetNewestMessage();
            switch (num)
            {
              case 2:
                MessageManager.RandevBigGameGenericA(fixture);
                flag = true;
                break;
              case 3:
                MessageManager.RandevBigGameGenericB(fixture);
                flag = true;
                break;
            }
          }
          else if (Game.clubData(currentManagedClubId).AreSimilarRatedTeams(clubid2))
          {
            Messages.GetNewestMessage();
            switch (num)
            {
              case 7:
                MessageManager.RandevBigGameSimilarA(fixture);
                flag = true;
                break;
              case 8:
                MessageManager.RandevBigGameSimilarB(fixture);
                flag = true;
                break;
            }
          }
          else
            break;
          break;
      }
    }
    return flag;
  }

  public static void ClearOldMessages()
  {
    List<Message> messages = Game.instance.CurrentManagedClub.messages;
    List<int> intList = new List<int>();
    for (int index = 0; index < messages.Count; ++index)
    {
      if (RandomEvent.IsPreMatchMessage(messages[index]))
        intList.Add(index);
    }
    int num1 = 0;
    foreach (int num2 in intList)
    {
      messages.Splice<Message>(num2 - num1, 1);
      ++num1;
    }
  }

  private static bool IsPreMatchMessage(Message message)
  {
    if (!RandomEvent.MEDIA_QUESTIONS_ON)
      return false;
    eMessageType type = message.Type;
    int num;
    switch (type)
    {
      case eMessageType.RandomEventRivalGameGeneral:
      case eMessageType.RandomEventRivalGameChallenge:
      case eMessageType.RandomEventRivalGameFavourites:
      case eMessageType.RandomEventRivalGameUnderPerformingPlayer:
      case eMessageType.RandomEventRivalGameKeyPlayer:
      case eMessageType.RandomEventRivalGameDropPlayer:
      case eMessageType.RandomEventRivalGamePerformance:
      case eMessageType.RandomEventRivalGameInterestingResults:
        num = 0;
        break;
      default:
        num = type != eMessageType.RandomEventCupDraw ? 1 : 0;
        break;
    }
    return num == 0;
  }

  public enum QuestionType
  {
    LowBalance,
    Cup,
    NextFixture,
    Goal,
  }
}
