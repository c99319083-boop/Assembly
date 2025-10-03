// Decompiled with JetBrains decompiler
// Type: MessageManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

#nullable disable
public class MessageManager
{
  internal static void BoardHappyWithResult(Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Board_Happy_With_Result), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void BoardStatement(int stringIndex)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Board_Statement);
    template.StringToUse = stringIndex;
    MessageFactory.Create(template, new ClubMessage()
    {
      StringToUse = stringIndex
    });
  }

  internal static void BoardUnhappyWithResult(Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Board_Unhappy_With_Result), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void BudgetAllocatedForSeason(
    DateTime date,
    int tvRevenue,
    int seasonTicketRevenue,
    DateTime messageDate,
    int stringToUse)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Budget_Allocated_For_Season);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new ClubMessage()
    {
      BudgetData = new BudgetMessageData()
      {
        TVRevenue = tvRevenue,
        SeasonTicketRevenue = (double) seasonTicketRevenue
      },
      MessageDate = messageDate
    });
  }

  internal static void ChairmanSignsPlayer(int playerId)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Chairman_Signs_Player), new PlayerMessage()
    {
      PlayerId = playerId
    });
  }

  internal static void ClubPlayerMonth(List<int> playerIds)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Club_Player_Month);
    ClubMessage club = new ClubMessage();
    club.AwardType = AwardType.ClubPlayerMonth;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(playerIds);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void ClubPlayerYear(List<int> playerIds)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Club_Player_Year);
    ClubMessage club = new ClubMessage();
    club.AwardType = AwardType.ClubPlayerYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(playerIds);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void CompsPromoted()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Comps_Promoted), new ClubMessage()
    {
      ClubId = (short) -1
    });
  }

  internal static void CompsRelegated()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Comps_Relegated), new ClubMessage()
    {
      ClubId = (short) -1
    });
  }

  internal static void CompsWonLeague(short topClub, eLeagueDataId leagueId)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.League, (CompetitionID) leagueId)
      },
      {
        "TeamName",
        Club.GetName(topClub)
      },
      {
        "Year",
        Game.instance.CurrentDate.Year.ToString()
      }
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.Comps_Won_League);
    ClubMessage club = new ClubMessage();
    club.ClubId = topClub;
    club.LeagueID = leagueId;
    Dictionary<string, string> replacements = dictionary;
    MessageFactory.Create(template, club, replacements);
  }

  internal static void ConcernSquadStatusBrokenPromise(int playerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Concern_SquadStatus_BrokenPromise), new PlayerMessage()
    {
      PlayerId = playerID,
      IsConcernType = true
    });
  }

  internal static void ContiCupFinalResult(CompetitionID compid, Fixture fix)
  {
    if (((fix.CompetitionID != CompetitionID.ClubWorldCup ? 1 : 0) & (compid != CompetitionID.ScottishLeagueCup ? (true ? 1 : 0) : (Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland ? 1 : 0))) == 0)
      return;
    MatchMessage match = new MatchMessage()
    {
      CompetitionId = compid,
      FixtureMessage = new FixtureMessage(fix)
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Conti_Cup_Final_Result), match);
  }

  internal static void ContiCupFinalWon(CompetitionID compid, Fixture fix, int prizeMoney)
  {
    if ((compid != CompetitionID.ScottishLeagueCup ? 1 : (Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland ? 1 : 0)) == 0)
      return;
    MatchMessage match = new MatchMessage()
    {
      CompetitionId = compid,
      FixtureMessage = new FixtureMessage(fix),
      PrizeMoney = prizeMoney
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Conti_Cup_Final_Won), match);
  }

  internal static void ContiCupRoundDrawn(CompetitionID competitionid)
  {
    if ((competitionid != CompetitionID.ScottishLeagueCup ? 1 : (Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland ? 1 : 0)) == 0)
      return;
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionid,
      CompetitionType = eCompetitionType.Continental
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Conti_Cup_Round_Drawn), club);
  }

  internal static void ContiTeamYear(int ownPlayerCount, CompetitionID competitionid)
  {
    if ((competitionid != CompetitionID.ScottishLeagueCup ? 1 : (Game.CurrentUserClubAssociationID == CountryAssociationID.Scotland ? 1 : 0)) == 0)
      return;
    ClubMessage club = new ClubMessage()
    {
      OwnPlayerCount = ownPlayerCount,
      CompetitionID = competitionid,
      CompetitionType = eCompetitionType.Continental
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Conti_Team_Year), club);
  }

  internal static void ContractExpiry(List<int> Players)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Contract_Expiry), Messages.CreatePlayerList(Players));
  }

  internal static void CupByeRecieved(Cup cup)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Bye_Recieved), new MatchMessage()
    {
      MessageCup = new MessageCup(cup)
    });
  }

  internal static void CupDrawn(Fixture fixture, Cup cup)
  {
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    MessageTemplate template = Messages.GetTemplate(MessageId.Cup_Drawn);
    if ((int) fixture.HomeTeamID == currentUserClubId || (int) fixture.AwayTeamID == currentUserClubId)
      template.Type = eMessageType.Club;
    template.StringToUse = Messages.ChoseCupRoundMessageIndex(cup);
    if (!(fixture != (Fixture) null) || fixture.isPlayed)
      return;
    MessageFactory.Create(template, new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      MessageCup = new MessageCup(cup)
    });
  }

  internal static void CupFinalLost(Fixture fix)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Final_Lost), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fix)
    });
  }

  internal static void CupFinalResult(Fixture fix)
  {
    if (!Messages.CheckIfValidCountry(fix.Country.ContinentId, fix.countryid))
      return;
    MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Final_Result), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fix)
    });
  }

  internal static void CupFinalWon(Fixture fix, int prizemoney)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Final_Won), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fix),
      PrizeMoney = prizemoney
    });
  }

  internal static void CupKnockedOut(Fixture fix)
  {
    EventSystemController.TriggerEvents(RandomGameEvent.TriggerPoint.CupKnockedOut);
    MessageFactory.Create(Messages.GetTemplate(MessageId.Cup_Knocked_Out), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fix)
    });
  }

  internal static void CupProgress(Fixture fix, int prizeMoney, Cup cup, int stringToUse)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Cup_Progress);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fix),
      PrizeMoney = prizeMoney,
      MessageCup = new MessageCup(cup)
    });
  }

  internal static void CWCDraw(DateTime semiFinalDate, DateTime finalDate, short oppositionClubID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Draw), new ClubMessage()
    {
      ClubId2 = oppositionClubID,
      CompetitionID = CompetitionID.ClubWorldCup,
      CompetitionType = eCompetitionType.Continental,
      MessageDate = semiFinalDate,
      ExtraMessageDate = finalDate
    });
  }

  internal static void CWCSchedule(DateTime semiFinalDate, DateTime finalDate)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Schedule), new ClubMessage()
    {
      CompetitionID = CompetitionID.ClubWorldCup,
      CompetitionType = eCompetitionType.Continental,
      MessageDate = semiFinalDate,
      ExtraMessageDate = finalDate
    });
  }

  internal static void CWCSemiFinalWon(Fixture managedClubSemiFinalFixture, Fixture finalFixture)
  {
    short num = (int) managedClubSemiFinalFixture.homeScore > (int) managedClubSemiFinalFixture.awayScore || (int) managedClubSemiFinalFixture.homePenalties > (int) managedClubSemiFinalFixture.awayPenalties ? managedClubSemiFinalFixture.AwayTeamID : managedClubSemiFinalFixture.HomeTeamID;
    ClubMessage club = new ClubMessage()
    {
      ClubId2 = num,
      ExtraMessageDate = finalFixture.Time,
      StadiumID = finalFixture.stadiumid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Semi_Final_Won), club, new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(managedClubSemiFinalFixture)
    });
  }

  internal static void CWCSemiFinalLost(
    Fixture managedClubSemiFinalFixture,
    Fixture finalFixture,
    int prizeMoney)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(managedClubSemiFinalFixture)
    };
    ClubMessage club = new ClubMessage()
    {
      ExtraMessageDate = finalFixture.Time,
      StadiumID = finalFixture.stadiumid,
      PrizeMoney = prizeMoney
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Semi_Final_Lost), club, match);
  }

  internal static void CWCFinalWon(Fixture fixture, int prizeMoney)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      PrizeMoney = prizeMoney
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Final_Won), match);
  }

  internal static void CWCFinalLost(Fixture fixture, int prizeMoney)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      PrizeMoney = prizeMoney
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.CWC_Final_Lost), match);
  }

  internal static void FixtureListPublished(
    string seasonID,
    List<FirstFixtureDetails> importantFixtures)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Fixture_List_Published);
    ClubMessage club = new ClubMessage();
    club.SeasonID = seasonID;
    List<MatchMessage> matchList = Messages.CreateMatchList(importantFixtures);
    MessageFactory.Create(template, club, matchList);
  }

  internal static void Goal50()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Goal50), new ClubMessage());
  }

  internal static void IncomingPendingTransferCreated(TransferBase transfer)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Incoming_Pending_Transfer_Created), new PlayerMessage()
    {
      PlayerId = transfer.PlayerId,
      ClubID = transfer.ClubBidToId,
      ClubFromID = Game.instance.CurrentManagedClubId,
      ClubToID = transfer.ClubBidToId,
      MessageDate = transfer.Date
    });
  }

  internal static void JobApplicationOffer(short clubID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Job_Offer), new ClubMessage()
    {
      ClubId = clubID
    });
  }

  internal static void JobApplicationRejected(short ClubID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Job_Application_Rejected), new ClubMessage()
    {
      ClubId = ClubID
    });
  }

  internal static void JobOfferRejected(short ClubID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Job_Offer_Rejected), new ClubMessage()
    {
      ClubId2 = ClubID
    });
  }

  internal static void LeagueGoldenBoot(eLeagueDataId LeagueDataID, int winnerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.League_Golden_Boot), new ClubMessage()
    {
      LeagueID = LeagueDataID
    }, new PlayerMessage() { PlayerId = winnerID });
  }

  internal static void LeagueGoldenGlove(eLeagueDataId LeagueDataID, int winnerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.League_Golden_Glove), new ClubMessage()
    {
      LeagueID = LeagueDataID
    }, new PlayerMessage() { PlayerId = winnerID });
  }

  internal static void LeaguePlaymaker(eLeagueDataId LeagueDataID, int winnerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.League_Playmaker), new ClubMessage()
    {
      LeagueID = LeagueDataID
    }, new PlayerMessage() { PlayerId = winnerID });
  }

  internal static void LeaguePlayerMonth(
    eLeagueDataId LeagueDataID,
    List<int> top3,
    AwardType type)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.League_Player_Month);
    ClubMessage club = new ClubMessage();
    club.LeagueID = LeagueDataID;
    club.AwardType = type;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(top3);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void LeaguePlayerYear(eLeagueDataId LeagueDataID, List<int> top3)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.League_Player_Year);
    ClubMessage club = new ClubMessage();
    club.LeagueID = LeagueDataID;
    club.AwardType = AwardType.LeaguePlayerYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(top3);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void LeagueTeamMonth(eLeagueDataId LeagueDataID, int ownPlayerCount)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.League_Team_Month), new ClubMessage()
    {
      LeagueID = LeagueDataID,
      OwnPlayerCount = ownPlayerCount,
      SeasonID = Game.instance.g_season.SeasonID
    });
  }

  internal static void LeagueTeamYear(eLeagueDataId LeagueDataID, int ownPlayerCount)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.League_Team_Year), new ClubMessage()
    {
      LeagueID = LeagueDataID,
      OwnPlayerCount = ownPlayerCount
    });
  }

  internal static void LeagueYoungPlayerYear(eLeagueDataId LeagueDataID, List<int> top3)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.League_Young_Player_Year);
    ClubMessage club = new ClubMessage();
    club.LeagueID = LeagueDataID;
    club.AwardType = AwardType.LeagueYoungPlayerYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(top3);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void LeagueManagerMonth(
    eLeagueDataId LeagueDataID,
    List<int> top3,
    AwardType type)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.League_Manager_Month);
    ClubMessage club = new ClubMessage();
    club.LeagueID = LeagueDataID;
    club.AwardType = type;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(top3);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void LeagueManagerYear(eLeagueDataId LeagueDataID, List<int> top3)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.League_Manager_Year);
    ClubMessage club = new ClubMessage();
    club.LeagueID = LeagueDataID;
    club.AwardType = AwardType.LeagueManagerYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(top3);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void NewAppointment(short clubID, int balance)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.New_Appointment);
    if (template.TextStrings[0].value.Count >= 3)
      template.TextStrings[0].value.RemoveAt(2);
    MessageFactory.Create(template, new ClubMessage()
    {
      ClubId = clubID,
      Balance = balance
    });
  }

  internal static void NewJobsAvailable()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.New_Jobs_Available));
  }

  internal static void NewSeasonWorldNewsMessage(DateTime date)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.World_News_Season_Starting), new ClubMessage()
    {
      MessageDate = date,
      LeagueID = LeagueData.GetLeague(Club.GetLeagueDataId(Game.GetCurrentUserClubID())).Id,
      CompetitionType = eCompetitionType.League
    });
  }

  internal static void NotInCWCDraw(List<short> clubs, DateTime semiFinalDate, DateTime finalDate)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Not_In_CWC_Draw), new ClubMessage()
    {
      ClubIDs = clubs,
      CompetitionID = CompetitionID.ClubWorldCup,
      CompetitionType = eCompetitionType.Continental,
      MessageDate = semiFinalDate,
      ExtraMessageDate = finalDate
    });
  }

  internal static void NotInCWCSchedule(DateTime semiFinalDate, DateTime finalDate)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Not_In_CWC_Schedule), new ClubMessage()
    {
      CompetitionID = CompetitionID.ClubWorldCup,
      CompetitionType = eCompetitionType.Continental,
      MessageDate = semiFinalDate,
      ExtraMessageDate = finalDate
    });
  }

  internal static void NotInCWCSemiFinal(Fixture fixture)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Not_In_CWC_Semi_Final);
    MatchMessage matchMessage = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    ClubMessage club = new ClubMessage()
    {
      ExtraMessageDate = fixture.Time
    };
    MatchMessage match = matchMessage;
    MessageFactory.Create(template, club, match);
  }

  internal static void NotInCWCFinal(Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Not_In_CWC_Final), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void NxGnBestU19()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.NxGn_Best_U19), new ClubMessage());
  }

  internal static void PlayerBannedFromLastMatch(
    int playerid,
    int banLength,
    CompetitionID competitionid,
    eCompetitionType competitiontype,
    short oppClubID)
  {
    MessageFactory.Create(Messages.GetTemplate(banLength > 1 ? MessageId.Player_Banned_From_Last_Match : MessageId.Player_Banned_From_Last_Match_Single), new PlayerMessage()
    {
      PlayerId = playerid,
      ClubID2 = oppClubID,
      ClubID = oppClubID,
      MessageBan = new BanMessage()
      {
        BanLength = banLength,
        CompetitionId = competitionid,
        CompetitionType = competitiontype
      }
    });
  }

  internal static void PlayerInjuredFromLastMatch(int playerid, Injury injury, short ClubId)
  {
    List<FirstFixtureDetails> injuryFixtures = Messages.GetInjuryFixtures(playerid);
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = playerid,
      PlayerInjury = injury,
      ClubID2 = ClubId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Injured_From_Last_Match), player, Messages.CreateMatchList(injuryFixtures));
  }

  internal static void PlayerInjuredFromTraining(int chosenPlayer, int injLen, int injID)
  {
    List<FirstFixtureDetails> injuryFixtures = Messages.GetInjuryFixtures(chosenPlayer);
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = chosenPlayer,
      PlayerInjury = new Injury()
      {
        length = injLen,
        type = injID
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Injured_From_Training), player, Messages.CreateMatchList(injuryFixtures));
  }

  internal static void PlayerLeavesFreeAgent(int playerId)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Leaves_Free_Agent), new PlayerMessage()
    {
      PlayerId = playerId,
      MessageDate = Game.instance.CurrentDate
    });
  }

  internal static void PlayerLongTermInjured(int chosenPlayer, int injLen, int injID)
  {
    List<FirstFixtureDetails> injuryFixtures = Messages.GetInjuryFixtures(chosenPlayer);
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = chosenPlayer,
      PlayerInjury = new Injury()
      {
        length = injLen,
        type = injID
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Long_Term_Injured), player, Messages.CreateMatchList(injuryFixtures));
  }

  internal static void PlayersLowFitness(List<int> unfitPlayers)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Players_Low_Fitness);
    template.StringToUse = unfitPlayers.Count < 2 ? 1 : 0;
    MessageFactory.Create(template, Messages.CreatePlayerList(unfitPlayers));
  }

  internal static void PlayersOnInternationalDuty(List<int> players, DateTime returnDate)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.PlayerInternationalDuty), Messages.CreatePlayerList(players), new Dictionary<string, string>()
    {
      {
        "Date",
        TimeDateHelpers.FormatShortDateForVersion(returnDate).ToUpper()
      }
    });
  }

  internal static void RandevLowBalance()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_Low_Balance));
  }

  internal static Message RandevBigGameRivalsA(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_1_RivalsA), match);
  }

  internal static Message RandevBigGameRivalsB(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_2_RivalsB), match);
  }

  internal static Message RandevBigGameRivalsC(Fixture fixture, int playerID)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = playerID
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_3_RivalsC), match, player);
  }

  internal static Message RandevBigGameRivalsD(Fixture fixture, int playerID)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = playerID
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_4_RivalsD), match, player);
  }

  internal static Message RandevBigGameSimilarA(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_5_SimilarA), match);
  }

  internal static Message RandevBigGameSimilarB(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_6_SimilarB), match);
  }

  internal static Message RandevBigGameGenericA(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_7_GenericA), match);
  }

  internal static Message RandevBigGameGenericB(Fixture fixture)
  {
    MatchMessage match = new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    };
    return MessageFactory.Create(Messages.GetTemplate(MessageId.Randev_BigGame_8_GenericB), match);
  }

  internal static void ScoutNextOpposition(Fixture nextFix, byte TeamFormation)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Scout_Next_Opposition), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(nextFix),
      Formation = TeamFormation
    });
  }

  internal static void SeasonFinished(
    string seasonid,
    int prizeMoney,
    byte clubleagueposition,
    DateTime nextSeasonAnnouncementDate)
  {
    ClubMessage club = new ClubMessage()
    {
      SeasonID = seasonid,
      PrizeMoney = prizeMoney,
      LeaguePosition = clubleagueposition,
      MessageDate = nextSeasonAnnouncementDate
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Season_Finished), club);
  }

  internal static void StadiumExpansionCompletion()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Stadium_Expansion_Completion), new ClubMessage());
  }

  internal static void TraitBudgetAllocated(int tvRevenue, int seasonTicketRevenue)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Trait_Budget_Allocated), new ClubMessage()
    {
      BudgetData = new BudgetMessageData()
      {
        TVRevenue = tvRevenue,
        SeasonTicketRevenue = (double) seasonTicketRevenue
      }
    });
  }

  internal static void WorldGoalkeeperYear(List<int> players)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.World_Goalkeeper_Year);
    ClubMessage club = new ClubMessage();
    club.AwardType = AwardType.WorldGKYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(players);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void WorldPlayerYear(List<int> players)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.World_Player_Year);
    ClubMessage club = new ClubMessage();
    club.AwardType = AwardType.WorldPlayerYear;
    List<PlayerMessage> playerList = Messages.CreatePlayerList(players);
    MessageFactory.Create(template, club, playerList);
  }

  internal static void YouthPromotion(int playerId)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Youth_Promotion), new PlayerMessage()
    {
      PlayerId = playerId
    });
  }

  internal static void SponsorDealSingleSeasonLumpSum(
    int sponsorID,
    DateTime contractEndDate,
    int lumpSum)
  {
    ClubMessage club = new ClubMessage()
    {
      SponsorID = sponsorID,
      MessageDate = contractEndDate,
      Balance = lumpSum
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Sponsor_Deal_Single_Season_Lump_Sum), club);
  }

  internal static void SponsorDealSingleSeasonMonthly(
    int sponsorID,
    DateTime contractEndDate,
    int remainingMonths,
    int monthlySum,
    DateTime monthlyPaymentDate)
  {
    ClubMessage club = new ClubMessage()
    {
      SponsorID = sponsorID,
      MessageDate = contractEndDate,
      ExtraMessageDate = monthlyPaymentDate,
      Balance = monthlySum,
      MonthsRemaining = remainingMonths
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Sponsor_Deal_Single_Season_Monthly), club);
  }

  internal static void SponsorDealMultiSeasonLumpSum(
    int sponsorID,
    DateTime contractEndDate,
    int lumpSum,
    DateTime NextPaymentDate)
  {
    ClubMessage club = new ClubMessage()
    {
      SponsorID = sponsorID,
      MessageDate = contractEndDate,
      Balance = lumpSum,
      ExtraMessageDate = NextPaymentDate
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Sponsor_Deal_Multi_Season_Lump_Sum), club);
  }

  internal static void SponsorDealMultiSeasonMonthly(
    int sponsorID,
    DateTime contractEndDate,
    int monthlySum,
    int monthsRemaining)
  {
    ClubMessage club = new ClubMessage()
    {
      SponsorID = sponsorID,
      MessageDate = contractEndDate,
      Balance = monthlySum,
      MonthsRemaining = monthsRemaining
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Sponsor_Deal_Multi_Season_Monthly), club);
  }

  internal static void SponsorDealSecondSeason(int sponsorID, int lumpSum)
  {
    ClubMessage club = new ClubMessage()
    {
      SponsorID = sponsorID,
      Balance = lumpSum
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Second_Season_Sponsor_Msg), club);
  }

  internal static void ManagerRetireAnnouncement(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_RetireAnnouncement), club);
  }

  internal static void ManagerRetireFinal(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_RetireFinal), club);
  }

  internal static void ManagerResignRumour(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_ResignRumour), club);
  }

  internal static void ManagerResignDenyRumour(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_ResignDenyRumour), club);
  }

  internal static void ManagerResignAnnouncement(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_ResignAnnouncement), club);
  }

  internal static void ManagerResignFinal(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_ResignFinal), club);
  }

  internal static void ManagerOnShortlist(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_Shortlist), club);
  }

  internal static void ManagerHired(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_Hired), club);
  }

  internal static void ClubLookingForManager(short clubId)
  {
    ClubMessage club = new ClubMessage() { ClubId = clubId };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_ClubLooking), club);
  }

  internal static void ManagerRespawnHire(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_RespawnHire), club);
  }

  internal static void ManagerLowHiring(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_HireLowRating), club);
  }

  internal static void ManagerHighHiring(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_HireHighRating), club);
  }

  internal static void ManagerInTrouble(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId,
      StadiumID = Club.GetStadiumDataID(clubId)
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_InTrouble), club);
  }

  internal static void ManagerPassedReview(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_PassedReview), club);
  }

  internal static void ManagerFailedReview(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_FailedReview), club);
  }

  internal static void ManagerStillInTrouble(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_StillInTrouble), club);
  }

  internal static void ManagerSacked(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_Sacked), club);
  }

  internal static void ManagerImproved(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_Improved), club);
  }

  internal static void ManagerLowConfidence(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_LowConfidence), club);
  }

  internal static void ManagerHighConfidence(int managerId, short clubId)
  {
    ClubMessage club = new ClubMessage()
    {
      ClubId = clubId,
      ManagerId = managerId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_HighConfidence), club);
  }

  internal static void ManagerUnemployedRandom(int managerId)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Manager_UnemployedRandom));
  }

  internal static void PlayoffsFailedToQualify()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoffs_Failed_To_Qualify));
  }

  internal static void QualifiedForPlayoff(int seedNumber)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Qualified_For_Playoffs), new ClubMessage()
    {
      SeedNumber = seedNumber
    });
  }

  internal static void QualifiedForPlayoffAsFirstSeed(int seedNumber)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Qualified_For_Playoffs), new ClubMessage()
    {
      SeedNumber = seedNumber,
      StringToUse = 1
    });
  }

  internal static void PlayoffsRoundCompleteBye()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoffs_Round_Complete_Bye));
  }

  internal static void PlayoffsRoundCompleteWin(Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoffs_Round_Complete_Win), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void PlayoffsRoundCompleteLost(short opponentClubID, Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoffs_Round_Complete_Lost), new ClubMessage()
    {
      ClubId2 = opponentClubID
    }, new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void PlayoffsRound3Won(Fixture fixture, DateTime finalDate, int prizeMoney)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoffs_Round_3_Won), new ClubMessage()
    {
      MessageDate = finalDate
    }, new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      PrizeMoney = prizeMoney
    });
  }

  internal static void PlayoffsFinalWon(Fixture fixture, int prizeMoney)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoff_Final_Won), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture),
      PrizeMoney = prizeMoney
    });
  }

  internal static void PlayoffsFinalNotInvolved(Fixture fixture)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Playoff_Final_Results_Non_User), new MatchMessage()
    {
      FixtureMessage = new FixtureMessage(fixture)
    });
  }

  internal static void LoanReport()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Report));
  }

  internal static void CACFinancialWarning()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.CAC_Financial_Warning));
  }

  internal static void CACFinancialDeadline()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.CAC_Financial_Deadline));
  }

  internal static void CACFinancialLifted()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.CAC_Financial_Lifted));
  }

  internal static void InternationalManagementFirstAdvisory()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.IntManagementFirstAdvisory));
  }

  internal static void InternationalManagementJobOffers()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.IntManagementJobOffers));
  }

  internal static void InternationalHostConfirmedNews(Competition competition)
  {
    string str = string.Empty;
    List<int> list = competition.StadiumIDs.Take<int>(3).ToList<int>();
    for (int index = 0; index < list.Count; ++index)
      str = $"{str}, {StadiumData.GetName(list[index])}";
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        competition.PackName
      },
      {
        "Year",
        competition.GetStartDateForFutureCompetition().Year.ToString()
      },
      {
        "CountryName",
        Game.instance.g_CountryData[(int) competition.HostAssociationID].Name
      },
      {
        "TopStadiums",
        $"<color=#EFAD41>{str.Trim(',')}</color>"
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competition.ID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalHostConfirmed), club, replacements);
  }

  internal static void WorldCupPointToProveNews(DateTime currentDate)
  {
    Competition gCompetition = Game.instance.g_competitions[CompetitionID.FifaWorldCup];
    if ((!(currentDate < gCompetition.StartDate) ? 0 : (gCompetition.StartDate < currentDate.AddYears(1) ? 1 : 0)) == 0)
      return;
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    replacements.Add("CompetitionName", Helpers.GetCompetitionName(eCompetitionType.International, gCompetition.ID));
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = gCompetition.ID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.WorldCupPointToProveNews), club, replacements);
  }

  internal static void InternationalOpeningCeremonyMatch(Fixture firstFixture)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    dictionary.Add("CompetitionName", Helpers.GetCompetitionName(eCompetitionType.International, firstFixture.CompetitionID));
    dictionary.Add("Year", firstFixture.Time.Year.ToString());
    dictionary.Add("StadiumName", $"<color=#EFAD41>{StadiumData.GetName(firstFixture.stadiumid)}</color>");
    dictionary.Add("Host", $"<color=#EFAD41>{Game.instance.g_CountryData[(int) firstFixture.InternationalHomeTeamID].Name}</color>");
    dictionary.Add("AwayTeam", $"<color=#EFAD41>{Game.instance.g_CountryData[(int) firstFixture.InternationalAwayTeamID].Name}</color>");
    byte num = firstFixture.homeScore;
    string str1 = num.ToString();
    num = firstFixture.awayScore;
    string str2 = num.ToString();
    dictionary.Add("Score", $"{str1}-{str2}");
    Dictionary<string, string> replacements = dictionary;
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = firstFixture.CompetitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalOpeningCeremonyMatchNews), club, replacements);
  }

  internal static void InternationalSquadsNamed(CompetitionID competitionID)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalSquadsNamedNews), club, replacements);
  }

  internal static void InternationalGroupDrawn(
    CompetitionID competitionID,
    char groupLetter,
    string countryName)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      },
      {
        "CountryName",
        countryName
      },
      {
        "Letter",
        groupLetter.ToString()
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalGroupDrawn), club, replacements);
  }

  internal static void InternationalGroupsFinished(CompetitionID competitionID)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalGroupsFinished), club, replacements);
  }

  internal static void InternationalYouWin(CompetitionID competitionID)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalYouWin), club, replacements);
  }

  internal static void InternationalYouProgressToNextRound(
    CompetitionID competitionID,
    string countryName)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      },
      {
        "CountryName",
        countryName
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalYouProgressToNextRound), club, replacements);
  }

  internal static void InternationalYouGotKnockedOut(
    CompetitionID competitionID,
    string countryName)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      },
      {
        "CountryName",
        countryName
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalYouGotKnockedOut), club, replacements);
  }

  internal static void PickYourInternationalSquad(CompetitionID competitionID)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.PickYourInternationalSquad), club, replacements);
  }

  internal static void InternationalSquadConfirmed(CompetitionID competitionID, string countryName)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.International, competitionID)
      },
      {
        "CountryName",
        countryName
      }
    };
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.InternationalSquadConfirmed), club, replacements);
  }

  internal static void BoardConfidence(MessageId msgID)
  {
    MessageFactory.Create(Messages.GetTemplate(msgID));
  }

  internal static void FirstChampionsLeagueGroupStage(CompetitionID competitionID, char letter)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.FirstChampionsLeagueGroupStage), club, replacements);
  }

  internal static void FirstEuropaOrUECLGroupStage(CompetitionID competitionID, char letter)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.FirstEuropaOrUECLGroupStage), club, replacements);
  }

  internal static void SecondChampsLeagueGroupStage(CompetitionID competitionID, char letter)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.SecondChampsLeagueGroupStage), club, replacements);
  }

  internal static void SecondEuropaOrUECLGroupStage(
    CompetitionID competitionID,
    char letter,
    string competitionAbove)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "CompetitionNameTwo",
        competitionAbove
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.SecondEuropaOrUECLGroupStage), club, replacements);
  }

  internal static void ThirdChampsLeagueOrEuropaGroupStage(
    CompetitionID competitionID,
    char letter,
    string competitionBelow)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "CompetitionNameTwo",
        competitionBelow
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.ThirdChampsLeagueOrEuropaGroupStage), club, replacements);
  }

  internal static void BottomEuropeanGroupStage(CompetitionID competitionID, char letter)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.BottomEuropeanGroupStage), club, replacements);
  }

  internal static void ThirdUECLGroupStage(CompetitionID competitionID, char letter)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      },
      {
        "Letter",
        letter.ToString()
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.ThirdUECLGroupStage), club, replacements);
  }

  internal static void PlayOffElimination(CompetitionID competitionID)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.PlayOffElimination), club, replacements);
  }

  internal static void LeaguePhaseQualifyRoundSixteen(CompetitionID competitionID)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Round",
        Translation.GetText("round-of-16")
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.LeaguePhaseQualifyRoundSixteen), club, replacements);
  }

  internal static void LeaguePhaseQualifyPlayOffs(CompetitionID competitionID)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Round",
        Translation.GetText("round-of-16")
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.LeaguePhaseQualifyPlayOffs), club, replacements);
  }

  internal static void LeaguePhaseElimination(CompetitionID competitionID)
  {
    ClubMessage club = new ClubMessage()
    {
      CompetitionID = competitionID
    };
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "CompetitionName",
        Helpers.GetCompetitionName(eCompetitionType.Continental, competitionID)
      }
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.LeaguePhaseElimination), club, replacements);
  }

  internal static void ScoutNetworkReminder()
  {
    if (!(Game.instance.g_scoutManager.g_lastScoutSearch.datestart < Game.instance.CurrentDate.AddMonths(-4)))
      return;
    ClubMessage club = new ClubMessage();
    MessageFactory.Create(Messages.GetTemplate(MessageId.ScoutNetworkReminder), club);
  }

  internal static void ScoutReportReady()
  {
    Messages.DeleteByTemplateID(MessageId.ScoutReportReady);
    ClubMessage club = new ClubMessage();
    MessageFactory.Create(Messages.GetTemplate(MessageId.ScoutReportReady), club);
  }

  internal static void ConcernShortlistedPlayer(int playerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Concern_Shortlisted_Player), new PlayerMessage()
    {
      PlayerId = playerID
    });
  }

  internal static void SeasonObjectivesAnnounced()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.NewSeasonObjectives));
  }

  internal static void SeasonObjectivesReview()
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.SeasonObjectivesReview));
  }

  internal static void LoanBidAccepted(LoanBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageDate = bid.Date,
      MessageLoan = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Accepted), player);
  }

  internal static void LoanToBuyBidAccepted(LoanBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidToId,
      ClubToID = bid.ClubBidFromId,
      MessageDate = bid.Date,
      MessageLoan = bid
    };
    if (bid.IsLoanToBuyBid)
      MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_With_Obligation_To_Buy_Accepted), player);
    else
      MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Accepted), player);
  }

  internal static void LoanBidAcceptedPlayerDeciding(LoanBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageLoan = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Accepted_Player_Deciding), player);
  }

  internal static void LoanBidRecieved(short clubIdFrom, int playerId, LoanBid loanBid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Recieved), new PlayerMessage()
    {
      ClubID = clubIdFrom,
      ClubFromID = clubIdFrom,
      PlayerId = playerId,
      MessageLoan = loanBid
    });
  }

  internal static void LoanBidRejected(LoanBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      MessageLoan = bid,
      Status = bid.Processed,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.Loan_Bid_Rejected);
    switch (bid.Processed)
    {
      case eBidStatus.RejectedClubRating:
        template.StringToUse = 3;
        break;
      case eBidStatus.ClubRejectedSellToRivals:
        template.StringToUse = 2;
        break;
      case eBidStatus.PlayerRejectedUpset:
        template.StringToUse = 1;
        break;
      default:
        template.StringToUse = 0;
        break;
    }
    MessageFactory.Create(template, player);
  }

  internal static void LoanBidSent(int playerId, LoanBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = playerId,
      ClubID = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageLoan = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Sent), player);
  }

  internal static void LoanedOutPlayers(List<LoanReturn> loanedOutPlayers)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loaned_Out_Players), Messages.CreatePlayerList(loanedOutPlayers));
  }

  internal static void LoanBidWithdrawn(LoanBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Bid_Withdrawn), new PlayerMessage()
    {
      MessageLoan = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void LoanContractAccepted(LoanBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Contract_Accepted), new PlayerMessage()
    {
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageLoan = bid,
      MessageDate = bid.playerData.LoanReturnDate
    });
  }

  internal static void LoanContractCancelled(LoanBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Cancelled), new PlayerMessage()
    {
      MessageLoan = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void LoanContractWithdrawn(LoanBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Withdrawn), new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void LoanToBuyRejected(LoanBid loanBid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_To_Buy_Rejected), new PlayerMessage()
    {
      ClubID = loanBid.ClubBidToId,
      ClubFromID = loanBid.ClubBidToId,
      PlayerId = loanBid.PlayerId
    });
  }

  internal static void LoanExpiringConfirmPurchase(TransferBase loanBid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Loan_Expiring_Confirm_Purchase), new PlayerMessage()
    {
      PlayerId = loanBid.PlayerId,
      ClubID = loanBid.ClubBidFromId,
      ClubFromID = loanBid.ClubBidFromId,
      ClubToID = loanBid.ClubBidToId
    });
  }

  internal static void LoanToBuyFailedLackOfFunds(TransferBase loanBid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Failed_Lack_Of_Funds), new PlayerMessage()
    {
      PlayerId = loanBid.PlayerId,
      ClubID = loanBid.ClubBidFromId,
      ClubFromID = loanBid.ClubBidFromId,
      ClubToID = loanBid.ClubBidToId
    });
  }

  internal static void PlayerRecalledFromLoan(int playerID, LoanReturn transfer)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = playerID,
      ClubID = transfer.ClubBidToId,
      ClubID2 = transfer.ClubBidFromId,
      ClubFromID = transfer.ClubBidToId,
      ClubToID = transfer.ClubBidFromId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Recalled_From_Loan), player);
  }

  internal static void OutgoingPendingTransferCreated(TransferBase transfer)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Outgoing_Pending_Transfer_Created), new PlayerMessage()
    {
      PlayerId = transfer.PlayerId,
      ClubID = transfer.ClubBidFromId,
      ClubToID = Game.instance.CurrentManagedClubId,
      ClubFromID = transfer.ClubBidFromId,
      MessageDate = transfer.Date
    });
  }

  internal static void PendingTransferCompleted(PendingTransfer pending)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Pending_Transfer_Completed), new PlayerMessage()
    {
      PlayerId = pending.PlayerId,
      MessagePendingTransfer = pending,
      ClubFromID = pending.ClubBidToId,
      ClubToID = pending.ClubBidFromId
    });
  }

  internal static void PendingTransferFallenThrough(PendingTransfer pending)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Pending_Transfer_Fallen_Through), new PlayerMessage()
    {
      PlayerId = pending.PlayerId,
      MessagePendingTransfer = pending,
      ClubFromID = pending.ClubBidToId,
      ClubToID = pending.ClubBidFromId
    });
  }

  internal static void TransferBidAccepted(TransferBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Bid_Accepted), player);
  }

  internal static void TransferBidAcceptedPlayerRejected(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Accepted_Player_Rejected);
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    };
    switch (bid.Processed)
    {
      case eBidStatus.RejectedClubRating:
        template.StringToUse = 1;
        break;
      case eBidStatus.PlayerRejectedUpset:
        template.StringToUse = 2;
        break;
      case eBidStatus.PlayerRejectedRetiringSoon:
        template.StringToUse = 3;
        break;
      default:
        template.StringToUse = 0;
        break;
    }
    MessageFactory.Create(template, player);
  }

  internal static void TransferBidAcceptedManagedPlayerRejected(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Accepted_Managed_Player_Rejected);
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    };
    MessageTemplate messageTemplate = template;
    int num;
    switch (bid.Processed)
    {
      case eBidStatus.RejectedHappyAtClub:
        num = 9;
        break;
      case eBidStatus.RejectedClubRating:
        num = 1;
        break;
      case eBidStatus.PlayerRejectedRetiringSoon:
        num = 3;
        break;
      case eBidStatus.PlayerRejectedSeeingOutCareer:
        num = 5;
        break;
      case eBidStatus.PlayerRejectedSquadStatus:
        num = 2;
        break;
      case eBidStatus.PlayerRejectedHotProspect:
        num = 4;
        break;
      case eBidStatus.PlayerRejectedLoyalToClub:
        num = 6;
        break;
      case eBidStatus.PlayerRejectedFeelsPressure:
        num = 7;
        break;
      case eBidStatus.PlayerRejectedLeavingAsFreeAgent:
        num = 8;
        break;
      case eBidStatus.PlayerRejectedAmbitious:
        num = 10;
        break;
      default:
        num = 0;
        break;
    }
    messageTemplate.StringToUse = num;
    MessageFactory.Create(template, player);
  }

  internal static void TransferBidRecieved(TransferBid bid, int stringToUse)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Recieved);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    });
  }

  internal static void TransferBidRejected(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Rejected);
    switch (bid.Processed)
    {
      case eBidStatus.PlayerRejectedNoReplacement:
        template.StringToUse = 3;
        break;
      case eBidStatus.ClubRejectedHadBetterOffer:
        template.StringToUse = 5;
        break;
      case eBidStatus.ClubRejectedSellToRivals:
        template.StringToUse = 2;
        break;
      default:
        template.StringToUse = 0;
        break;
    }
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    };
    MessageFactory.Create(template, player);
  }

  internal static void TransferBidRejected(TransferBid bid, float suggestedAmount)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Rejected);
    template.StringToUse = (double) suggestedAmount != 0.0 ? ((int) bid.ClubBidToId != (int) Game.instance.CurrentManagedClubId ? 4 : 1) : 0;
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    };
    MessageFactory.Create(template, player);
  }

  internal static void TransferBidSent(TransferBid bid, int stringToUse)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Sent);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageTransfer = bid
    });
  }

  internal static void TransferBidWithdrawn(TransferBid bid, bool isManagedClub)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Withdrawn);
    if (isManagedClub)
      template.StringToUse = 3;
    PlayerMessage player = new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    };
    MessageFactory.Create(template, player);
  }

  internal static void TransferBidWithdrawn(TransferBid bid, eBidStatus bidStatus)
  {
    if (bidStatus == eBidStatus.ClubRejectedDeadlinePassed && Messages.BidWithdrawnMessageAlreadySent(bid.PlayerId))
      return;
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Bid_Withdrawn);
    if (!Messages.BidWithdrawnMessageAlreadySent(bid.PlayerId))
      template.StringToUse = 4;
    PlayerMessage player = new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    };
    MessageFactory.Create(template, player);
  }

  internal static void TransferCausedLineupChange(int playerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Caused_Lineup_Change), new PlayerMessage()
    {
      PlayerId = playerID
    });
  }

  internal static void TransferContractReceived(TransferBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageTransfer = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Received), player);
    Messages.DeleteLoanToBuyNegotiationsMessages(bid.PlayerId);
  }

  internal static void TransferContractAccepted(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Contract_Accepted);
    PlayerMessage player = new PlayerMessage()
    {
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageTransfer = bid
    };
    int currentUserClubId = (int) Game.GetCurrentUserClubID();
    if ((int) bid.ClubBidToId == currentUserClubId)
    {
      template.ButtonTypes.Clear();
      List<ButtonInfo> buttonTypes1 = template.ButtonTypes;
      ButtonInfo buttonInfo1 = new ButtonInfo();
      buttonInfo1.TextKey = "faq-5-t";
      buttonInfo1.Type = MessageButtonType.Squad_List_Screen;
      ButtonInfo buttonInfo2 = buttonInfo1;
      buttonTypes1.Add(buttonInfo2);
      List<ButtonInfo> buttonTypes2 = template.ButtonTypes;
      buttonInfo1 = new ButtonInfo();
      buttonInfo1.TextKey = "finances";
      buttonInfo1.Type = MessageButtonType.Finances_Screen;
      ButtonInfo buttonInfo3 = buttonInfo1;
      buttonTypes2.Add(buttonInfo3);
    }
    MessageFactory.Create(template, player);
  }

  internal static void TransferContractRejected(
    TransferBid bid,
    int demandedWages,
    eContractRejectReason reason,
    short preferredClub = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Contract_Rejected);
    switch (reason)
    {
      case eContractRejectReason.Wages:
        template.StringToUse = 0;
        break;
      case eContractRejectReason.SquadStatus:
        template.StringToUse = 1;
        break;
      case eContractRejectReason.Negotiations:
        template.StringToUse = 2;
        template.ButtonTypes.Clear();
        break;
      case eContractRejectReason.Insulted:
        template.StringToUse = 3;
        template.ButtonTypes.Clear();
        break;
      case eContractRejectReason.OtherOffer:
        template.StringToUse = 4;
        template.ButtonTypes.Clear();
        break;
      case eContractRejectReason.TookTooLong:
        template.StringToUse = 5;
        template.ButtonTypes.Clear();
        Messages.DeleteLoanToBuyNegotiationsMessages(bid.PlayerId);
        break;
    }
    Messages.DeleteContractMessagesForPlayer(bid.PlayerId);
    PlayerMessage player = new PlayerMessage()
    {
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageTransfer = bid,
      Contract = new ContractMessage()
      {
        DemandedWages = (double) demandedWages,
        RejectReason = reason,
        PreferredClub = preferredClub
      }
    };
    MessageFactory.Create(template, player);
  }

  internal static void TransferContractCancelled(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Cancelled), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferContractNegotiations(int playerid, TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Negotiations), new PlayerMessage()
    {
      PlayerId = playerid,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferContractWithdrawn(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Contract_Withdrawn), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferFailedLackOfFunds(TransferBase transfer)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Failed_Lack_Of_Funds), new PlayerMessage()
    {
      PlayerId = transfer.PlayerId,
      ClubID = transfer.ClubBidFromId,
      ClubFromID = transfer.ClubBidFromId,
      ClubToID = transfer.ClubBidToId
    });
  }

  internal static void TransferFailedLackOfFunds(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Failed_Lack_Of_Funds), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferRenewedContractAccepted(TransferBid bid)
  {
    Messages.DeleteContractMessagesForPlayer(bid.PlayerId);
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Renewed_Contract_Accepted), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      MessageDate = Game.playerData(bid.PlayerId).Contract.ExpiryDate
    });
  }

  internal static void TransferRenewedContractFailedFunds(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Renewed_Contract_Failed_Funds), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferRenewedContractWithdrawn(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Renewed_Contract_Withdrawn), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void TransferWindowClosingSoon(DateTime windowEndDate, int stringToUse = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Window_Closing_Soon);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new ClubMessage()
    {
      MessageDate = windowEndDate
    });
  }

  internal static void TransferWindowOpenSoon(DateTime windowStartDate, int stringToUse)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Window_Open_Soon);
    template.StringToUse = stringToUse;
    MessageFactory.Create(template, new ClubMessage()
    {
      MessageDate = windowStartDate
    });
  }

  internal static void UnmanagedTransferBidPlaced(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Unmanaged_Transfer_Bid_Placed);
    int index = !bid.IsUndisclosed ? Game.instance.Random.Range(0, template.TextStrings.Count - 2) : template.TextStrings.Count - 1;
    PlayerMessage player = new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidToId,
      ClubToID = bid.ClubBidFromId,
      Value = (float) bid.Amount
    };
    MessageFactory.Create(template, player).Text = Translation.GetText(template.TextStrings[index].value[0]);
  }

  internal static void FreeAgentTransfer(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Free_Agent_Transfer_Bid);
    int index = Game.instance.Random.Range(0, template.TextStrings.Count);
    MessageFactory.Create(template, new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidToId,
      ClubToID = bid.ClubBidFromId,
      Value = (float) bid.Amount
    }).Text = Translation.GetText(template.TextStrings[index].value[0]);
  }

  internal static void TransferShortlistBidReceived(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Transfer_Shortlist_Bid_Recieved);
    template.StringToUse = !Game.playerData(bid.PlayerId).IsFreeAgent ? 1 : 0;
    MessageFactory.Create(template, new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void UnmanagedTransferBidRejected(LoanBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Unmanaged_Transfer_Bid_Rejected), new PlayerMessage()
    {
      MessageLoan = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      Value = (float) bid.Amount
    });
  }

  internal static void UnmanagedTransferBidRejected(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Unmanaged_Transfer_Bid_Rejected), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      Value = (float) bid.Amount
    });
  }

  internal static void TransferShortlistBidRejected(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Shortlist_Bid_Rejected), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void UnmanagedTransferCompleted(TransferBid bid)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Unmanaged_Transfer_Completed);
    int index = Game.instance.Random.Range(0, template.TextStrings.Count);
    MessageFactory.Create(Messages.GetTemplate(MessageId.Unmanaged_Transfer_Completed), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidToId,
      ClubToID = bid.ClubBidFromId,
      Value = (float) bid.Amount
    }).Text = Translation.GetText(template.TextStrings[index].value[0]);
  }

  internal static void TransferShortlistBidCompleted(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Shortlist_Bid_Completed), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidToId,
      ClubID2 = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void UnmanagedTransferCancelled(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Unmanaged_Transfer_Cancelled), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      Value = (float) bid.Amount
    });
  }

  internal static void TransferShortlistBidCancelled(TransferBid bid)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Transfer_Shortlist_Bid_Cancelled), new PlayerMessage()
    {
      MessageTransfer = bid,
      PlayerId = bid.PlayerId,
      ClubID = bid.ClubBidFromId,
      ClubID2 = bid.ClubBidToId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId
    });
  }

  internal static void Contract6MonthWarning(List<int> players)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Contract_6_Month_Warning), Messages.CreatePlayerList(players));
  }

  internal static void PlayersAvailableForPreContractTalks(List<int> players)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Players_Available_For_PreContract), Messages.CreatePlayerList(players));
  }

  internal static void PlayerInPreContractNegotiation(TransferBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      ClubID = bid.ClubBidFromId,
      ClubFromID = bid.ClubBidFromId,
      ClubToID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageTransfer = bid
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_PreContract_Received), player);
  }

  internal static void PreContractAgreed(int playerID, short clubIdTo)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_PreContract_Agreed), new PlayerMessage()
    {
      PlayerId = playerID,
      ClubToID = clubIdTo
    });
  }

  internal static void PreContractBrokenDown(int playerID, short clubIdTo)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_PreContract_Brokendown), new PlayerMessage()
    {
      PlayerId = playerID,
      ClubToID = clubIdTo
    });
  }

  internal static void ShortlistedPlayerPreContractReceived(int playerID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Shortlisted_Player_PreContract_Received), new PlayerMessage()
    {
      PlayerId = playerID
    });
  }

  internal static void ShortlistedPlayerPreContractAgreed(TransferBid bid)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = bid.PlayerId,
      MessageDate = bid.Date,
      ClubToID = bid.ClubBidToId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Shortlisted_Player_PreContract_Agreed), player);
  }

  internal static void HighValuePlayerPreContractAvailable(PlayerData data)
  {
    PlayerMessage player = new PlayerMessage()
    {
      PlayerId = data.Id,
      ClubID = data.ClubId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.High_Value_Player_PreContract_Available), player);
  }

  internal static void HighValuePlayerPreContractReceived(TransferBid bid)
  {
    if (Game.instance.Random.Range(1, 100) < 70)
      return;
    PlayerMessage player = new PlayerMessage()
    {
      ClubFromID = bid.ClubBidFromId,
      ClubID = bid.ClubBidToId,
      PlayerId = bid.PlayerId,
      MessageDate = bid.Date
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.High_Value_Player_PreContract_Received), player);
  }

  internal static void PlayerSeeingOutContract(PlayerData data)
  {
    PlayerMessage playerMessage = new PlayerMessage()
    {
      PlayerId = data.Id,
      ClubID = data.ClubId
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_To_See_Out_Contract));
  }

  internal static void PlayerSuitedToClub(PlayerData data)
  {
    PlayerMessage playerMessage = new PlayerMessage()
    {
      ClubID = Game.GetCurrentUserClubID(),
      PlayerId = data.Id
    };
    MessageFactory.Create(Messages.GetTemplate(MessageId.PreContract_Player_Suited_To_Club));
  }

  internal static void RegionalFreeAgents(List<int> players)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Regional_Free_Agents), Messages.CreatePlayerList(players));
  }

  internal static void PlayerReleased(int playerID)
  {
    if (App.instance.IsCreateClubSave && Game.instance.CurrentDate == Game.instance.StartDate)
      return;
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Released), new PlayerMessage()
    {
      PlayerId = playerID
    });
  }

  internal static void PlayerRetired(int playerID, short clubID)
  {
    MessageFactory.Create(Messages.GetTemplate(MessageId.Player_Retired), new PlayerMessage()
    {
      PlayerId = playerID,
      ClubID = clubID
    });
  }

  internal static void PlayerRetiringSoon(List<int> IDs)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Player_Retiring_Soon);
    template.StringToUse = IDs.Count > 1 ? 1 : 0;
    MessageFactory.Create(template, Messages.CreatePlayerList(IDs));
  }

  [StructLayout(LayoutKind.Sequential, Size = 1)]
  private struct Placeholder
  {
    public const string AwayTeam = "AwayTeam";
    public const string CompetitionName = "CompetitionName";
    public const string CompetitionNameTwo = "CompetitionNameTwo";
    public const string CountryName = "CountryName";
    public const string HomeTeam = "HomeTeam";
    public const string Host = "Host";
    public const string Letter = "Letter";
    public const string Round = "Round";
    public const string Score = "Score";
    public const string StadiumName = "StadiumName";
    public const string TeamName = "TeamName";
    public const string TopStadiums = "TopStadiums";
    public const string Year = "Year";
  }
}
