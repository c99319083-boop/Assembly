// Decompiled with JetBrains decompiler
// Type: Messages
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public class Messages
{
  public const string ManagerMessageSymbol = "⌐";
  public const string PlayerMessageSymbol = "⌙";
  public const string NeutralMessageSymbol = "⫭";
  public const string TimeStampMessageSymbol = "￢";
  public const char MessageSymbol = '⫬';
  private const int MinWorldNewsMessages = 5;
  private const int MaxDaysSinceMessageCreation = 28;

  public static List<MessageTemplate> MessageTemplatesList { get; private set; }

  public static System.Action OnDeleteMessage { get; set; }

  public static int UnreadMessageCount
  {
    get
    {
      int unreadMessageCount = 0;
      for (int index = 0; index < Game.instance.CurrentManagedClub.messages.Count; ++index)
      {
        if (!Game.instance.CurrentManagedClub.messages[index].Read)
          ++unreadMessageCount;
      }
      return unreadMessageCount;
    }
  }

  public static void CleanupInbox()
  {
    Game.instance.CurrentManagedClub.messages.RemoveAll((Predicate<Message>) (x => x.Type != eMessageType.Event && (Game.instance.CurrentDate - x.Date).Days > 14));
  }

  public static void DeleteAllWorldNewsMessages()
  {
    Game.instance.CurrentManagedClub.newsMessages.Clear();
  }

  public static void CleanWorldNewsMessages()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    if (currentManagedClub.newsMessages.Count <= 0)
      return;
    for (int index = currentManagedClub.newsMessages.Count - 1; index >= 0; --index)
    {
      if (!Messages.MessageWithinLastMonth(currentManagedClub.newsMessages[index].Date) && currentManagedClub.newsMessages.Count > 5)
        currentManagedClub.newsMessages.RemoveAt(index);
    }
  }

  private static bool MessageWithinLastMonth(DateTime dateTime)
  {
    return (Game.instance.CurrentDate - dateTime).Days <= 28;
  }

  public static void RefreshMessages()
  {
    if (!((UnityEngine.Object) UI.GetInstance().InboxScreen != (UnityEngine.Object) null) || UI.GetInstance().g_currentscreen != 26)
      return;
    UI.GetInstance().InboxScreen.RefreshInboxScreen();
    UI.GetInstance().InboxScreen.UpdateMessageBlobs();
  }

  public static Message GetNewestMessage()
  {
    ManagedClub currentUserClub = Game.CurrentUserClub;
    if (currentUserClub == null || currentUserClub.messages.Count <= 0)
      return (Message) null;
    List<Message> messages = currentUserClub.messages;
    return messages[messages.Count - 1];
  }

  public static bool CheckIfAwardMessage(MessageId ID)
  {
    bool flag;
    switch (ID)
    {
      case MessageId.Team_Month:
      case MessageId.League_Player_Month:
      case MessageId.League_Team_Month:
      case MessageId.League_Player_Year:
      case MessageId.League_Young_Player_Year:
      case MessageId.League_Team_Year:
      case MessageId.World_Player_Year:
      case MessageId.World_Goalkeeper_Year:
      case MessageId.Goal50:
      case MessageId.NxGn_Best_U19:
      case MessageId.League_Manager_Month:
      case MessageId.League_Manager_Year:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public static void SetupMessageTemplateList()
  {
    Messages.MessageTemplatesList = JObject.Parse(((TextAsset) Resources.Load("MessageTemplate", typeof (TextAsset))).text).SelectToken("templates").ToObject<List<MessageTemplate>>();
  }

  public static Message SetupMessage(
    MessageTemplate template,
    Dictionary<string, string> replacements)
  {
    Message message1 = new Message();
    MessageId result;
    Enum.TryParse<MessageId>(template.TemplateID, out result);
    message1.TemplateID = result;
    message1.Type = template.Type;
    message1.SubType = template.SubType;
    message1.Date = Game.instance.CurrentDate;
    message1.HasResponses = template.HasResponses;
    message1.FilterType = template.FilterType;
    message1.MessageId = Game.instance.CurrentManagedClub.MessageCounter;
    ++Game.instance.CurrentManagedClub.MessageCounter;
    if (template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Transfer_Bid_Recieved))
      TasklistManager.CreateTask(TaskType.TransferOffer, false, 26, message1.MessageId);
    else if (template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Loan_Bid_Recieved))
      TasklistManager.CreateTask(TaskType.LoanOffer, false, 26, message1.MessageId);
    if (template.Responses != null)
      message1.MessageResponses = template.Responses;
    if (template.ButtonTypes != null)
      message1.ButtonTypes = template.ButtonTypes;
    if (!Messages.IsFullMatch(message1.TemplateID))
      message1.IsFullMatch = false;
    if (replacements == null)
      replacements = new Dictionary<string, string>();
    if (replacements != null)
    {
      replacements.Add("Manager Media Quote", Messages.GetRandomManagerQuote(message1.TemplateID));
      if (template.HasSponsor)
      {
        if (template.SponsorID > -1)
          Messages.SetupSponsorContent(replacements, template.SponsorID);
        else
          Messages.SetupSponsorContent(replacements);
      }
      if (replacements.ContainsKey("Sponsor Name"))
      {
        string replacement = replacements["Sponsor Name"];
        Message message2 = message1;
        int num;
        switch (replacement)
        {
          case "FIFPro":
            num = 2;
            break;
          case "GOAL":
            num = 1;
            break;
          case "Xaya":
            num = 3;
            break;
          case "SpecialEffect":
            num = 4;
            break;
          default:
            num = message1.SponsorId;
            break;
        }
        message2.SponsorId = num;
      }
    }
    string str1 = "";
    if (template.StringToUse == -1)
      template.StringToUse = 0;
    string originalString1 = str1 + Translation.GetText(template.TitleStrings[template.StringToUse >= template.TitleStrings.Count ? 0 : template.StringToUse].value[0]);
    if (template.StringToUse >= template.TextStrings.Count)
      template.StringToUse = template.TextStrings.Count - 1;
    string originalString2 = "";
    for (int index = 0; index < template.TextStrings[template.StringToUse].value.Count<string>(); ++index)
    {
      switch (template.TextStrings[template.StringToUse].value[index])
      {
        case "":
          if (index < template.TextStrings[template.StringToUse].value.Count<string>() - 1)
          {
            originalString2 += Environment.NewLine;
            continue;
          }
          continue;
        case "{Competition Name}":
        case "{Date}":
        case "{Home Club ID} {vs} {Away Club ID}":
        case "{Stadium Name}":
        case "{Transfer details}":
          originalString2 += template.TextStrings[template.StringToUse].value[index];
          goto case "";
        case "{Random Negative Player Report}":
          originalString2 = originalString2 + Messages.RandomNegativePlayerReport(message1.Player.PlayerId) + Environment.NewLine;
          goto case "";
        case "{Random Positive Player Report}":
          originalString2 = originalString2 + Messages.RandomPositivePlayerReport(message1.Player.PlayerId) + Environment.NewLine;
          goto case "";
        default:
          originalString2 = !(template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Not_In_CWC_Schedule)) ? originalString2 + Translation.GetText(template.TextStrings[template.StringToUse].value[index]) + Environment.NewLine : originalString2 + Translation.GetText(template.TextStrings[template.StringToUse].value[index]);
          goto case "";
      }
    }
    if (replacements != null)
    {
      if (replacements.Count > 0)
      {
        message1.title = Translation.TemplateReplace(originalString1, replacements);
        message1.Text = Translation.TemplateReplace(originalString2, replacements);
        if (template.Responses != null && template.Responses.Count > 0)
        {
          for (int index = 0; index < template.Responses.Count; ++index)
          {
            string text = template.Responses[index].Text;
            string str2 = Translation.TemplateReplace(Translation.GetText(template.Responses[index].Text), replacements);
            message1.MessageResponses[index].Text = str2;
          }
        }
      }
      else
      {
        message1.title = originalString1;
        message1.Text = originalString2;
      }
    }
    else
    {
      message1.title = originalString1;
      message1.Text = originalString2;
    }
    return message1;
  }

  public static void SetUpReplacementDictionary(Dictionary<string, string> replacements)
  {
    if (!replacements.ContainsKey("League Position"))
    {
      ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.instance.CurrentManagedClubId));
      replacements.TryAdd("League Position", leagueFromSeason.LeaguePositionOfClub(Game.instance.CurrentManagedClubId).ToString());
    }
    replacements.TryAdd("club name", Club.GetName(Game.GetCurrentUserClubID()));
    replacements.TryAdd("Club Name", Club.GetName(Game.GetCurrentUserClubID()));
    if (!App.instance.IsCreateClubSave)
      return;
    replacements.TryAdd("Months", 6.ToString());
    replacements.TryAdd("number", ((Game.instance.CurrentDate - Game.instance.CaCGameOverManager.StartDate).Days / 30).ToString());
  }

  public static void SetUpReplacementDictionary(
    MatchMessage match,
    Dictionary<string, string> replacements,
    MessageTemplate template = null)
  {
    replacements.TryAdd("Country Nationality", Game.CurrentUserClubAssociation.Name);
    if (match.Formation > byte.MaxValue)
      replacements.TryAdd("Formation", Messages.HighlightReplacement(FormationData.Formations[(int) match.Formation].Name));
    if (match.PrizeMoney > -1)
    {
      replacements.TryAdd("Amount", MonetaryHelpers.GetValueText(Convert.ToDouble(match.PrizeMoney)));
      replacements.TryAdd("Number", MonetaryHelpers.GetValueText(Convert.ToDouble(match.PrizeMoney)));
    }
    replacements.TryAdd("Manager Name", Messages.HighlightReplacement(ManagerList.GetName(0)));
    replacements.TryAdd("Manager Surname", Messages.HighlightReplacement(ManagerList.GetName(0)));
    replacements.TryAdd("day name", match.FixtureMessage.Date.DayName());
    if (match.FixtureMessage != null)
    {
      if (match.FixtureMessage.countryid != CountryAssociationID.NoAssociation)
        replacements.TryAdd("Country", Game.instance.g_CountryData[(int) match.FixtureMessage.countryid].Name);
      replacements.TryAdd("Date", TimeDateHelpers.FormatShortDateForVersion(match.FixtureMessage.Date).ToUpper());
      replacements.TryAdd("date", TimeDateHelpers.FormatShortDateForVersion(match.FixtureMessage.Date).ToUpper());
      replacements.TryAdd("Competition Name", Helpers.GetCompetitionName(match.FixtureMessage.competitiontype, match.FixtureMessage.competitionid));
      replacements.TryAdd("Comp Name", Helpers.GetCompetitionName(match.FixtureMessage.competitiontype, match.FixtureMessage.competitionid));
      if ((int) match.FixtureMessage.homeClubId == (int) Game.instance.CurrentManagedClubId)
      {
        replacements.TryAdd("Team", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
        replacements.TryAdd("Opponent Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
        replacements.TryAdd("Opposition Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
        replacements.TryAdd("Opposite Conference", Messages.HighlightReplacement(Game.clubData(match.FixtureMessage.awayClubId).Conference.ToString()));
      }
      else
      {
        replacements.TryAdd("Team", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
        replacements.TryAdd("Opponent Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
        replacements.TryAdd("Opposition Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
      }
      short num = -1;
      short id = -1;
      if ((int) match.FixtureMessage.homeScore > (int) match.FixtureMessage.awayScore)
      {
        replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
        num = match.FixtureMessage.homeClubId;
        id = match.FixtureMessage.awayClubId;
      }
      else if ((int) match.FixtureMessage.awayScore > (int) match.FixtureMessage.homeScore)
      {
        replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
        num = match.FixtureMessage.awayClubId;
        id = match.FixtureMessage.homeClubId;
      }
      else if ((int) match.FixtureMessage.homePenalties > (int) match.FixtureMessage.awayPenalties)
      {
        replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
        num = match.FixtureMessage.homeClubId;
        id = match.FixtureMessage.awayClubId;
      }
      else if ((int) match.FixtureMessage.awayPenalties > (int) match.FixtureMessage.homePenalties)
      {
        replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
        num = match.FixtureMessage.awayClubId;
        id = match.FixtureMessage.homeClubId;
      }
      if (num == (short) -1 && id == (short) -1)
      {
        num = match.FixtureMessage.homeClubId;
        id = match.FixtureMessage.awayClubId;
      }
      replacements.TryAdd("Home Stadium", Messages.HighlightReplacement(StadiumData.GetName(Club.GetStadiumDataID(num))));
      replacements.TryAdd("Club1Name", Messages.HighlightReplacement(Club.GetName(num)));
      replacements.TryAdd("Club Name 1", Messages.HighlightReplacement(Club.GetName(num)));
      replacements.TryAdd("Club Name 2", Messages.HighlightReplacement(Club.GetName(id)));
      replacements.TryAdd("Club From Name", Messages.HighlightReplacement(Club.GetName(num)));
      replacements.TryAdd("Club", Messages.HighlightReplacement(Club.GetName(num)));
      replacements.TryAdd("Winning Club Name", Messages.HighlightReplacement(Club.GetName(num)));
      replacements.TryAdd("Losing Club Name", Messages.HighlightReplacement(Club.GetName(id)));
      replacements.TryAdd("Score", $"{match.FixtureMessage.homeScore.ToString()}-{match.FixtureMessage.awayScore.ToString()}");
      replacements.TryAdd("Home Club ID", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.homeClubId)));
      replacements.TryAdd("Away Club ID", Messages.HighlightReplacement(Club.GetName(match.FixtureMessage.awayClubId)));
      if (match.FixtureMessage.competitiontype != eCompetitionType.None && match.FixtureMessage.competitionid != CompetitionID.None)
      {
        replacements.TryAdd("Cup Name", Helpers.GetCompetitionName(match.FixtureMessage.competitiontype, match.FixtureMessage.competitionid));
        replacements.TryAdd("Competition Name", Helpers.GetCompetitionName(match.FixtureMessage.competitiontype, match.FixtureMessage.competitionid));
        replacements.TryAdd("CompetitionName", Helpers.GetCompetitionName(match.FixtureMessage.competitiontype, match.FixtureMessage.competitionid));
      }
      if (match.PrizeMoney > -1)
        replacements.TryAdd("Prize Money", MonetaryHelpers.GetValueText((double) match.PrizeMoney));
      replacements.TryAdd("vs", Translation.GetText("Versus"));
      replacements.TryAdd("Stadium Name", Messages.HighlightReplacement(StadiumData.GetName(match.FixtureMessage.stadiumid)));
      replacements.TryAdd("StadiumName", Messages.HighlightReplacement(StadiumData.GetName(match.FixtureMessage.stadiumid)));
      replacements.TryAdd("Nationality", Game.CurrentUserClubData.Country.Nationality);
      replacements.TryAdd("Managed Club Name", Messages.HighlightReplacement(Club.GetName(Game.instance.managedClub[Game.instance.g_currUser].ClubID)));
    }
    if (match.MessageCup == null)
      return;
    if (template != null && template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Cup_Bye_Recieved))
    {
      replacements.Remove("Cup Name");
      replacements.TryAdd("Cup Name", Messages.HighlightReplacement(CupData.GetName(match.MessageCup.CupDataID)));
    }
    replacements.TryAdd("Cup Round Number", (match.MessageCup.CurrentRound + 1).ToString());
    replacements.TryAdd("Round Number", (match.MessageCup.CurrentRound + 1).ToString());
  }

  public static void SetUpReplacementDictionary(
    PlayerMessage player,
    Dictionary<string, string> replacements)
  {
    replacements.TryAdd("Club Player of the Month", Translation.GetText("club-player-month"));
    replacements.TryAdd("Club Player of the Year", Translation.GetText("club-player-year"));
    string name = Club.GetName(Game.GetCurrentUserClubID());
    if (player.PlayerId != -1)
    {
      PlayerData playerData = Game.playerData(player.PlayerId);
      replacements.TryAdd("Player Name", Messages.HighlightReplacement(playerData.GetSurname()));
      if (player.EventID == 16 /*0x10*/ && !replacements.ContainsKey("Second Player Name"))
      {
        TrainingBustUpEvent trainingBustUpEvent = Game.instance.eventSystemController.PooledEvents.OfType<TrainingBustUpEvent>().Where<TrainingBustUpEvent>((Func<TrainingBustUpEvent, bool>) (x => x.PlayerID == player.PlayerId)).ToList<TrainingBustUpEvent>().FirstOrDefault<TrainingBustUpEvent>((Func<TrainingBustUpEvent, bool>) (x => x.PlayerID == player.PlayerId));
        replacements.Add("Second Player Name", trainingBustUpEvent.SecondPlayer.GetSurname());
      }
      replacements.TryAdd("Player Name 1", playerData.GetSurname());
      replacements.TryAdd("Player", playerData.GetSurname());
      replacements.TryAdd("Player Surname", playerData.GetSurname());
      replacements.TryAdd("Squad Status", PlayerSquadStatus.GetStatusString(playerData.SquadStatus));
      replacements.TryAdd("Transfer details", Messages.TransferKeyPoints(player.PlayerId));
      if (!playerData.IsFreeAgent)
        replacements.TryAdd("PlayerClubName", Messages.HighlightReplacement(playerData.ClubName));
    }
    replacements.TryAdd("World Player of the Year", Translation.GetText("world-player-year"));
    replacements.TryAdd("World Goalkeeper of the Year", Translation.GetText("world-goalkeeper-year"));
    replacements.TryAdd("Managed Club Name", Messages.HighlightReplacement(name));
    if (player.PlayerInjury != null && player.PlayerInjury.type > -1)
    {
      int type = player.PlayerInjury.type;
      replacements.TryAdd("Injury Name", InjuriesData.g_newInjuries == null || !InjuriesData.g_newInjuries.ContainsKey(type) || InjuriesData.g_newInjuries[type].Length == 0 ? "UNKNOWN INJURY " + type.ToString() : Translation.GetText(InjuriesData.g_newInjuries[type][0]));
    }
    replacements.TryAdd("Age", "23");
    replacements.TryAdd("Number of Months", "6");
    if (player.ClubID != (short) -1)
    {
      replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(player.ClubID)));
      replacements.TryAdd("Club Name 1", Messages.HighlightReplacement(Club.GetName(player.ClubID)));
    }
    if (player.ClubID2 != (short) -1)
    {
      replacements.TryAdd("Club Name 2", Messages.HighlightReplacement(Club.GetName(player.ClubID2)));
      replacements.TryAdd("Parent Club Name", Messages.HighlightReplacement(Club.GetName(player.ClubID2)));
      replacements.TryAdd("Opponent Club Name", Messages.HighlightReplacement(Club.GetName(player.ClubID2)));
    }
    if (player.ClubFromID != (short) -1)
    {
      replacements.TryAdd("Club From Name", Messages.HighlightReplacement(Club.GetName(player.ClubFromID)));
      replacements.TryAdd("Bidding Club Name", Messages.HighlightReplacement(Club.GetName(player.ClubFromID)));
    }
    if (player.ClubToID != (short) -1)
      replacements.TryAdd("Club To Name", Messages.HighlightReplacement(Club.GetName(player.ClubToID)));
    if (player.Contract != null)
      replacements.TryAdd("Value", MonetaryHelpers.GetValueText(player.Contract.DemandedWages));
    else if (player.MessageTransfer != null)
    {
      if (player.MessageTransfer.Processed == eBidStatus.ClubRejectedBidTooLow)
      {
        replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(player.ClubID2)));
        replacements.TryAdd("Value", MonetaryHelpers.GetLongValueText((double) player.MessageTransfer.SuggestedAmount));
      }
      else
        replacements.TryAdd("Value", MonetaryHelpers.GetLongValueText((double) player.MessageTransfer.Amount));
      replacements.TryAdd("Amount", MonetaryHelpers.GetLongValueText((double) player.MessageTransfer.Amount));
      replacements.TryAdd("Value", MonetaryHelpers.GetLongValueText((double) player.MessageTransfer.Amount));
    }
    if (player.MessageBan != null)
      replacements.TryAdd("Number", player.MessageBan.BanLength.ToString());
    if (Game.playerData(player.PlayerId).OptionToBuyFee > 0)
    {
      if (player.ClubFromID != (short) -1)
        replacements.TryAdd("Loaned From Club Name", Club.GetName(player.ClubFromID));
      replacements.TryAdd("Option To Buy Fee", MonetaryHelpers.GetLongValueText((double) Game.playerData(player.PlayerId).OptionToBuyFee));
      replacements.TryAdd("Cost", MonetaryHelpers.GetLongValueText((double) Game.playerData(player.PlayerId).OptionToBuyFee));
    }
    if (player.ClubID == (short) -1 && player.ClubID2 == (short) -1)
      replacements.TryAdd("Club Name", Messages.HighlightReplacement(name));
    DateTime messageDate = player.MessageDate;
    replacements.TryAdd("Date", TimeDateHelpers.FormatShortDateForVersion(player.MessageDate).ToUpper());
    replacements.TryAdd("Month Name", player.MessageDate.MonthName());
    DateTime loanReturnDate = Game.playerData(player.PlayerId).LoanReturnDate;
    replacements.TryAdd("Date", TimeDateHelpers.FormatShortDateForVersion(Game.playerData(player.PlayerId).LoanReturnDate).ToUpper());
    replacements.TryAdd("Nationality", Game.CurrentUserClubData.Country.Nationality);
  }

  public static void SetUpReplacementDictionary(
    ClubMessage club,
    Dictionary<string, string> replacements)
  {
    replacements.TryAdd("Your Conference", Messages.HighlightReplacement(Game.clubData(Game.instance.CurrentManagedClubId).Conference.ToString() + " Conference"));
    LeagueConference leagueConference = Game.clubData(Game.instance.CurrentManagedClubId).Conference == LeagueConference.Eastern ? LeagueConference.Western : LeagueConference.Eastern;
    replacements.TryAdd("Opposite Conference", Messages.HighlightReplacement(leagueConference.ToString() + " Conference"));
    if (club.SeedNumber > 0)
      replacements.TryAdd("Seed Number", Messages.HighlightReplacement(club.SeedNumber.ToString()));
    replacements.TryAdd("League Name", Messages.HighlightReplacement(LeagueData.GetName(club.LeagueID)));
    replacements.TryAdd("LeagueName", Messages.HighlightReplacement(LeagueData.GetName(club.LeagueID)));
    if (club.CompetitionID != CompetitionID.None && club.CompetitionType != eCompetitionType.None)
    {
      string competitionName = Helpers.GetCompetitionName(club.CompetitionType, club.CompetitionID);
      replacements.TryAdd("CompetitionName", competitionName);
      replacements.TryAdd("Competition Name", competitionName);
      replacements.TryAdd("Comp Name", competitionName);
    }
    if (club.PrizeMoney > -1)
      replacements.TryAdd("Prize Money", MonetaryHelpers.GetValueText((double) club.PrizeMoney));
    if (club.SponsorID > -1)
      Messages.SetupSponsorContent(replacements, club.SponsorID);
    replacements.TryAdd("Club Player of the Month", Translation.GetText("club-player-month"));
    replacements.TryAdd("Club Player of the Year", Translation.GetText("club-player-year"));
    replacements.TryAdd("Country Name", Game.CurrentUserClubAssociation.Name);
    if (club.ManagerId != -1)
    {
      replacements.TryAdd("Manager Name", Messages.HighlightReplacement(ManagerList.GetName(club.ManagerId)));
      replacements.TryAdd("Manager Surname", ManagerList.GetSurname(club.ManagerId));
    }
    replacements.TryAdd("Stadium Name", Messages.HighlightReplacement(StadiumData.GetName(club.StadiumID)));
    Association userClubAssociation = Game.CurrentUserClubAssociation;
    string str1 = Season.GetStartYear(userClubAssociation.GetCurrentSeasonID()).ToString();
    int num = Season.GetEndYear(userClubAssociation.GetCurrentSeasonID());
    string str2 = num.ToString();
    if (str1 != str2)
      str1 = $"{str1}/{str2}";
    replacements.TryAdd("Season Name", str1);
    replacements.TryAdd("Season ID", str1);
    replacements.TryAdd("Year/Year", str1);
    if (club.ClubIDs.Count<short>() > 0)
    {
      replacements.TryAdd("Team Name 1", Messages.HighlightReplacement(Club.GetName(club.ClubIDs[0])));
      replacements.TryAdd("Team Name 2", Messages.HighlightReplacement(Club.GetName(club.ClubIDs[1])));
      if (club.ClubIDs.Count<short>() > 2)
      {
        replacements.TryAdd("Team Name 3", Messages.HighlightReplacement(Club.GetName(club.ClubIDs[2])));
        replacements.TryAdd("Team Name 4", Messages.HighlightReplacement(Club.GetName(club.ClubIDs[3])));
      }
    }
    replacements.TryAdd("Goal", "Crosshair");
    replacements.TryAdd("Goal 50", Translation.GetText("top50"));
    replacements.TryAdd("NxGn", Translation.GetText("wonderkids"));
    if (club.ClubId != (short) -1)
    {
      replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(club.ClubId)));
      replacements.TryAdd("Club", Messages.HighlightReplacement(Club.GetName(club.ClubId)));
      replacements.TryAdd("Club From Name", Messages.HighlightReplacement(Club.GetName(club.ClubId)));
    }
    else
    {
      short clubId = Game.instance.managedClub[Game.instance.g_currUser].ClubID;
      replacements.TryAdd("Club Name", Messages.HighlightReplacement(Club.GetName(clubId)));
      replacements.TryAdd("Club From Name", Messages.HighlightReplacement(Club.GetName(clubId)));
      replacements.TryAdd("Club", Messages.HighlightReplacement(Club.GetName(clubId)));
    }
    if (club.ClubId2 != (short) -1)
      replacements.TryAdd("Opponent Club Name", Messages.HighlightReplacement(Club.GetName(club.ClubId2)));
    if (club.LeaguePosition > (byte) 0)
      replacements.TryAdd("Position", Helpers.GetOrdinalString(Convert.ToInt32(club.LeaguePosition)));
    if (club.PrizeMoney > -1)
      replacements.TryAdd("Amount", MonetaryHelpers.GetValueText(Convert.ToDouble(club.PrizeMoney)));
    if (club.Balance > 0)
    {
      replacements.TryAdd("value", MonetaryHelpers.GetValueText(Convert.ToDouble(club.Balance)));
      replacements.TryAdd("number", MonetaryHelpers.GetValueText(Convert.ToDouble(club.Balance)));
    }
    replacements.TryAdd("number", MonetaryHelpers.GetValueText((double) Economy.GetStartBalanceManagerIncrease(Game.CurrentUserClubData)));
    replacements.TryAdd("yourConference", Game.clubData(Game.instance.CurrentManagedClubId).Conference.ToString());
    if (club.BudgetData != null)
    {
      if (club.BudgetData.SeasonTicketRevenue > -1.0)
        replacements.TryAdd("season ticket revenue", MonetaryHelpers.GetValueText(club.BudgetData.SeasonTicketRevenue));
      if (club.BudgetData.TVRevenue > -1)
        replacements.TryAdd("tv revenue", MonetaryHelpers.GetValueText((double) club.BudgetData.TVRevenue));
    }
    DateTime messageDate = club.MessageDate;
    replacements.TryAdd("date", TimeDateHelpers.FormatShortDateForVersion(club.MessageDate).ToUpper());
    replacements.TryAdd("Date", TimeDateHelpers.FormatShortDateForVersion(club.MessageDate).ToUpper());
    replacements.TryAdd("Semi-Final Date", TimeDateHelpers.FormatShortDateForVersion(club.MessageDate).ToUpper());
    replacements.TryAdd("Month Name", club.MessageDate.MonthName());
    if (club.MonthsRemaining > -1)
    {
      Dictionary<string, string> dictionary = replacements;
      num = club.MonthsRemaining;
      string str3 = num.ToString();
      dictionary.TryAdd("months remaining", str3);
    }
    DateTime extraMessageDate = club.ExtraMessageDate;
    replacements.TryAdd("Final Date", TimeDateHelpers.FormatShortDateForVersion(club.ExtraMessageDate).ToUpper());
    replacements.TryAdd("Next Payment Date", TimeDateHelpers.FormatShortDateForVersion(club.ExtraMessageDate).ToUpper());
    if (club.FacilityID.HasValue)
      replacements.TryAdd("Facility Name", Facilities.GetFacilityName(club.FacilityID.Value));
    if (Game.instance.ManagedClubProfile != null)
      replacements.TryAdd("Board Expectations", ClubAmbition.GetExpectedLeagueObjective((int) LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.GetCurrentUserClubID())).NumClubs, (int) Game.instance.CurrentManagedClub.expectedLeaguePos));
    replacements.TryAdd("Continental Team of the Year", Translation.GetText("conti-team-year"));
    replacements.TryAdd("Nationality", Game.CurrentUserClubData.Country.Nationality);
    replacements.TryAdd("day of the month", Messages.FormatDayDate(club.ExtraMessageDate.Day));
    ChosenLeague leagueFromSeason = LeagueList.GetLeagueFromSeason(Club.GetLeagueDataId(Game.instance.CurrentManagedClubId));
    Dictionary<string, string> dictionary1 = replacements;
    num = leagueFromSeason.LeaguePositionOfClub(Game.instance.CurrentManagedClubId);
    string str4 = num.ToString();
    dictionary1.TryAdd("League Position", str4);
  }

  public static string HighlightReplacement(string text) => $"<color=#EFAD41>{text}</color>";

  public static Message AddMessage(Message msg)
  {
    msg.Date = Game.instance.CurrentDate;
    Game.instance.CurrentManagedClub.AddMessage(msg);
    return msg;
  }

  public static MessageTemplate GetTemplate(MessageId ID)
  {
    return Messages.ReturnTemplate(Enum.GetName(typeof (MessageId), (object) ID));
  }

  public static MessageTemplate ReturnTemplate(string messageName)
  {
    for (int index = 0; index < Messages.MessageTemplatesList.Count; ++index)
    {
      if (Messages.MessageTemplatesList[index].TemplateID == messageName)
        return Messages.MessageTemplatesList[index].DeepCopy();
    }
    return (MessageTemplate) null;
  }

  public static int ChoseCupRoundMessageIndex(Cup messageCup)
  {
    int num = 0;
    if (messageCup != null)
    {
      int numRounds = (int) messageCup.NumRounds;
      num = numRounds - 1 != (int) messageCup.CurrentRound ? (numRounds - 2 != (int) messageCup.CurrentRound ? (numRounds - 3 != (int) messageCup.CurrentRound ? 3 : 2) : 1) : 0;
    }
    return num;
  }

  public static List<PlayerMessage> CreatePlayerList(List<int> IdList)
  {
    List<PlayerMessage> playerList = new List<PlayerMessage>();
    for (int index = 0; index < IdList.Count<int>(); ++index)
    {
      PlayerMessage playerMessage = new PlayerMessage()
      {
        PlayerId = IdList[index]
      };
      playerList.Add(playerMessage);
    }
    return playerList;
  }

  public static List<PlayerMessage> CreatePlayerList(List<LoanReturn> IdList)
  {
    List<PlayerMessage> playerList = new List<PlayerMessage>();
    for (int index = 0; index < IdList.Count<LoanReturn>(); ++index)
    {
      PlayerMessage playerMessage = new PlayerMessage()
      {
        PlayerId = IdList[index].PlayerId
      };
      playerList.Add(playerMessage);
    }
    return playerList;
  }

  public static List<MatchMessage> CreateMatchList(List<FirstFixtureDetails> fixtures)
  {
    List<MatchMessage> matchList = new List<MatchMessage>();
    for (int index = 0; index < fixtures.Count<FirstFixtureDetails>(); ++index)
      matchList.Add(new MatchMessage()
      {
        MessageImportantFixture = fixtures[index]
      });
    return matchList;
  }

  public static int ChoseCupRoundMessage(Cup cup)
  {
    int num = 3;
    switch ((int) cup.NumRounds - (int) cup.CurrentRound)
    {
      case 2:
        num = 0;
        break;
      case 3:
        num = 1;
        break;
      case 4:
        num = 2;
        break;
    }
    return num;
  }

  public static void SetupSponsorContent(
    Dictionary<string, string> replacements,
    int specificSponsorId = -1)
  {
    string name;
    if (specificSponsorId > -1)
    {
      name = SponsorUIData.GetName(specificSponsorId);
    }
    else
    {
      List<int> availableSponsors = Sponsor.GetAvailableSponsors();
      List<string> stringList;
      if (Messages.Newspapers.TryGetValue(Game.CurrentUserClubData.Country.ID, out stringList))
      {
        int index = Game.instance.Random.Range(0, stringList.Count - 1);
        name = stringList[index];
      }
      else
      {
        int index = Game.instance.Random.Range(0, availableSponsors.Count - 1);
        name = SponsorUIData.GetName(availableSponsors[index]);
      }
    }
    replacements.TryAdd("Newspaper", name);
    replacements.TryAdd("Media Name", name);
    replacements.TryAdd("Sponsor Name", name);
  }

  public static Dictionary<CountryAssociationID, List<string>> Newspapers { get; set; } = new Dictionary<CountryAssociationID, List<string>>()
  {
    {
      CountryAssociationID.England,
      new List<string>()
      {
        "The Sun",
        "The Daily Mail",
        "The Independent",
        "The Evening Standard",
        "The Guardian"
      }
    },
    {
      CountryAssociationID.Ireland,
      new List<string>() { "The Irish Times" }
    },
    {
      CountryAssociationID.France,
      new List<string>()
      {
        "L'Equipe",
        "France Football",
        "Le Monde"
      }
    },
    {
      CountryAssociationID.Spain,
      new List<string>()
      {
        "Mundo Deportivo",
        "Marca",
        "Sport",
        "AS"
      }
    },
    {
      CountryAssociationID.Germany,
      new List<string>()
      {
        "Süddeutsche Zeitung",
        "Bild",
        "Kicker"
      }
    },
    {
      CountryAssociationID.USA,
      new List<string>()
      {
        "Wall Street Journal",
        "USA Today",
        "The New York Times"
      }
    },
    {
      CountryAssociationID.Italy,
      new List<string>()
      {
        "La Gazzetta dello Sport",
        "Corriere dello Sport",
        "la Repubblica"
      }
    },
    {
      CountryAssociationID.Netherlands,
      new List<string>()
      {
        "Voetbal international",
        "De Volkskrant"
      }
    },
    {
      CountryAssociationID.Portugal,
      new List<string>() { "A Bola", "Record", "O Jogo" }
    },
    {
      CountryAssociationID.Russia,
      new List<string>()
      {
        "Sovetsky Sport",
        "Gazeta",
        "Championat"
      }
    },
    {
      CountryAssociationID.Scotland,
      new List<string>()
      {
        "Herald Scotland",
        "Daily Record",
        "The Scotsman"
      }
    },
    {
      CountryAssociationID.Turkey,
      new List<string>() { "Fanatik", "Zaman", "Hürriyet" }
    },
    {
      CountryAssociationID.Greece,
      new List<string>() { "Sport 24", "Gazzetta" }
    },
    {
      CountryAssociationID.Belgium,
      new List<string>()
      {
        "Het Nieuwsblad + De Gentenaar",
        "Het Laatste Nieuws",
        "Sud Presse"
      }
    },
    {
      CountryAssociationID.Switzerland,
      new List<string>() { "Blick", "Le Matin" }
    },
    {
      CountryAssociationID.Austria,
      new List<string>()
      {
        "Osterreich",
        "Die Presse",
        "Der Standard"
      }
    },
    {
      CountryAssociationID.Ukraine,
      new List<string>() { "Vysoky Zamok", "Sevodnya", "Ekspres" }
    },
    {
      CountryAssociationID.Romania,
      new List<string>() { "Gazeta Sporturilor", "ProSport" }
    },
    {
      CountryAssociationID.Croatia,
      new List<string>() { "Sportske novosti", "24sata" }
    },
    {
      CountryAssociationID.Poland,
      new List<string>()
      {
        "Fakt",
        "Super Express",
        "Gazeta Wyborcza"
      }
    },
    {
      CountryAssociationID.CzechRepublic,
      new List<string>() { "Sport", "Blesk", "Metro" }
    },
    {
      CountryAssociationID.Serbia,
      new List<string>() { "Sportski žurnal", "Sport" }
    },
    {
      CountryAssociationID.Denmark,
      new List<string>() { "Ekstrabladet", "Berlingske" }
    },
    {
      CountryAssociationID.Sweden,
      new List<string>() { "Svenska Dagbladet", "Dagens Nyheter" }
    },
    {
      CountryAssociationID.Norway,
      new List<string>() { "Aftenposten", "Dagbladet" }
    },
    {
      CountryAssociationID.Mexico,
      new List<string>() { "mediotiempo", "La Crónica de Hoy" }
    },
    {
      CountryAssociationID.Brazil,
      new List<string>() { "Globoesporte", "O Dia", "Placar" }
    },
    {
      CountryAssociationID.Argentina,
      new List<string>() { "Olé", "El Día", "La Razón" }
    },
    {
      CountryAssociationID.Colombia,
      new List<string>()
      {
        "El Tiempo",
        "El Mundo",
        "El Colombiano"
      }
    },
    {
      CountryAssociationID.Chile,
      new List<string>() { "La Tercera", "El Mercurio" }
    },
    {
      CountryAssociationID.Uruguay,
      new List<string>() { "El Pais", "El Observador" }
    },
    {
      CountryAssociationID.Japan,
      new List<string>()
      {
        "Nikkan Sports",
        "Chunichi Shimbun",
        "Kobe Shimbun"
      }
    },
    {
      CountryAssociationID.KoreaRepublic,
      new List<string>() { "Chosun Ilbo", "JoongAng Ilbo" }
    },
    {
      CountryAssociationID.China,
      new List<string>() { "Global Times", "People's Daily" }
    },
    {
      CountryAssociationID.Australia,
      new List<string>()
      {
        "The Australian",
        "The Sydney Morning Herald"
      }
    },
    {
      CountryAssociationID.Qatar,
      new List<string>() { "Gulf Times", "Al Sharq" }
    },
    {
      CountryAssociationID.SaudiArabia,
      new List<string>() { "Saudi Times", "Saudi Times" }
    }
  };

  public static void DeleteByID(int ID)
  {
    Game.instance.CurrentManagedClub.messages.RemoveAll((Predicate<Message>) (x => x.MessageId == ID));
    System.Action onDeleteMessage = Messages.OnDeleteMessage;
    if (onDeleteMessage == null)
      return;
    onDeleteMessage();
  }

  public static void DeleteByTemplateID(MessageId ID)
  {
    Game.instance.CurrentManagedClub.messages.RemoveAll((Predicate<Message>) (x => x.TemplateID == ID));
  }

  public static void DeleteAllMessages()
  {
    for (int index = Game.instance.CurrentManagedClub.messages.Count - 1; index >= 0; --index)
      Messages.DeleteByID(Game.instance.CurrentManagedClub.messages[index].MessageId);
  }

  public static void DeleteMessage(int messageID, bool refreshInboxScreen = false)
  {
    if ((UnityEngine.Object) UI.GetInstance().InboxScreen == (UnityEngine.Object) null)
      Messages.DeleteByID(messageID);
    else
      UI.GetInstance().InboxScreen.DeleteMessage(messageID);
    if (!refreshInboxScreen)
      return;
    Messages.RefreshMessages();
  }

  public static void DeleteLoanBidReceivedForPlayer(int playerid, short clubidfrom)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.TemplateID == MessageId.Loan_Bid_Recieved && x.Player.PlayerId == playerid && (int) x.Player.ClubID == (int) clubidfrom)).ToList<Message>();
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      Messages.DeleteMessage(list[index].MessageId);
  }

  public static void DeleteLoanToBuyNegotiationsMessages(int playerid)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.TemplateID == MessageId.Loan_Expiring_Confirm_Purchase && x.Player.PlayerId == playerid)).ToList<Message>();
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      Messages.DeleteMessage(list[index].MessageId);
  }

  public static void DeleteJobOfferMessagesForClub(int clubId)
  {
    Message message = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.TemplateID == MessageId.Job_Offer && (int) x.Club.ClubId == clubId)).FirstOrDefault<Message>();
    if (message == null)
      return;
    Messages.DeleteMessage(message.MessageId);
  }

  public static void DeleteTransferBidReceivedForPlayerFromClub(int playerId, short clubIdFrom)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.TemplateID == MessageId.Transfer_Bid_Recieved && x.Player.PlayerId == playerId && (int) x.Player.ClubID == (int) clubIdFrom)).ToList<Message>();
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      Messages.DeleteMessage(list[index].MessageId);
  }

  public static void DeleteOffersReceivedForPlayer(int playerID, bool refresh = false)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x =>
    {
      if (x.TemplateID == MessageId.Loan_Bid_Recieved && x.Player.PlayerId == playerID)
        return true;
      return x.TemplateID == MessageId.Transfer_Bid_Recieved && x.Player.PlayerId == playerID;
    })).ToList<Message>();
    if (list != null)
    {
      for (int index = 0; index < list.Count; ++index)
        Messages.DeleteMessage(list[index].MessageId);
    }
    if (!refresh)
      return;
    Messages.RefreshMessages();
  }

  public static void DeleteEventMessagesForPlayer(int playerId)
  {
    List<Message> messages = Game.instance.CurrentManagedClub.messages;
    for (int index = messages.Count - 1; index >= 0; --index)
    {
      Message message = messages[index];
      if (message.Type == eMessageType.Event && message.SubType == MessageSubType.Player)
      {
        PlayerMessage player = message.Player;
        if ((player != null ? (player.PlayerId == playerId ? 1 : 0) : 0) != 0)
          messages.RemoveAt(index);
      }
    }
    Messages.RefreshMessages();
  }

  public static void DeleteOldLoanReports()
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.TemplateID == MessageId.Loan_Report)).ToList<Message>();
    if (list != null)
    {
      for (int index = 0; index < list.Count; ++index)
        Messages.DeleteMessage(list[index].MessageId);
    }
    Messages.RefreshMessages();
  }

  public static void DeleteAcceptedMessage(int playerID)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x =>
    {
      if (x.TemplateID == MessageId.Transfer_Bid_Accepted && x.Player.PlayerId == playerID)
        return true;
      return x.TemplateID == MessageId.Transfer_Contract_Negotiations && x.Player.PlayerId == playerID;
    })).ToList<Message>();
    if (list != null)
    {
      for (int index = 0; index < list.Count; ++index)
        Messages.DeleteMessage(list[index].MessageId);
    }
    Messages.RefreshMessages();
  }

  public static void DeleteMessagesForWithdrawnBid(int playerId)
  {
    List<Message> list = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x =>
    {
      if (x.TemplateID == MessageId.Transfer_Contract_Negotiations || x.TemplateID == MessageId.Transfer_Contract_Rejected || x.TemplateID == MessageId.Transfer_Bid_Rejected || x.TemplateID == MessageId.Loan_End_Option_To_Buy)
        return true;
      return x.TemplateID == MessageId.Transfer_Bid_Sent && x.Player.PlayerId == playerId;
    })).ToList<Message>();
    if (list == null)
      return;
    for (int index = 0; index < list.Count; ++index)
      Messages.DeleteMessage(list[index].MessageId);
  }

  public static bool BidWithdrawnMessageAlreadySent(int playerID)
  {
    return Game.instance.CurrentManagedClub.messages.Exists((Predicate<Message>) (x => x.TemplateID == MessageId.Transfer_Bid_Withdrawn && x.Player.PlayerId == playerID));
  }

  public static void DeleteContractMessagesForPlayer(int playerID)
  {
    Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => expiryCondition(x))).Select<Message, int>((Func<Message, int>) (x => x.MessageId)).ToList<int>().ForEach((Action<int>) (messageID => Messages.DeleteMessage(messageID)));

    bool expiryCondition(Message x)
    {
      return (x.TemplateID == MessageId.Transfer_Contract_Negotiations || x.TemplateID == MessageId.Transfer_Contract_Received || x.TemplateID == MessageId.Transfer_Contract_Rejected) && x.Player.PlayerId == playerID;
    }
  }

  public static void DeleteAllMessagesForPlayer(int playerId)
  {
    Messages.DeleteOffersReceivedForPlayer(playerId);
    Messages.DeleteEventMessagesForPlayer(playerId);
  }

  public static bool CheckIfValidCountry(Continent continentID, CountryAssociationID countryID)
  {
    if (countryID == Game.instance.managedClub[Game.instance.g_currUser].AssociationID)
      return true;
    if (continentID != Continent.Europe)
      return false;
    bool flag;
    switch (countryID)
    {
      case CountryAssociationID.England:
        flag = true;
        break;
      case CountryAssociationID.Spain:
        flag = true;
        break;
      case CountryAssociationID.France:
        flag = true;
        break;
      case CountryAssociationID.Germany:
        flag = true;
        break;
      case CountryAssociationID.Italy:
        flag = true;
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  public static string GetRandomManagerQuote(MessageId templateID)
  {
    string randomManagerQuote = "";
    switch (templateID)
    {
      case MessageId.Randev_BigGame_1_RivalsA:
      case MessageId.Randev_BigGame_2_RivalsB:
      case MessageId.Randev_BigGame_3_RivalsC:
      case MessageId.Randev_BigGame_4_RivalsD:
        List<string> stringList1 = new List<string>()
        {
          "randev-manager-quote-00",
          "randev-manager-quote-01",
          "randev-manager-quote-02",
          "randev-manager-quote-03",
          "randev-manager-quote-04",
          "randev-manager-quote-05",
          "randev-manager-quote-06",
          "randev-manager-quote-07",
          "randev-manager-quote-08",
          "randev-manager-quote-09",
          "randev-manager-quote-10",
          "randev-manager-quote-11",
          "randev-manager-quote-12",
          "randev-manager-quote-13",
          "randev-manager-quote-14",
          "randev-manager-quote-15",
          "randev-manager-quote-16",
          "randev-manager-quote-17"
        };
        int index1 = Game.instance.Random.Range(0, stringList1.Count - 1);
        randomManagerQuote = Translation.GetText(stringList1[index1]);
        break;
      case MessageId.Randev_BigGame_5_SimilarA:
        List<string> stringList2 = new List<string>()
        {
          "randev-manager-quote-00",
          "randev-manager-quote-01",
          "randev-manager-quote-08",
          "randev-manager-quote-09",
          "randev-manager-quote-14",
          "randev-manager-quote-15",
          "randev-manager-quote-17"
        };
        int index2 = Game.instance.Random.Range(0, stringList2.Count - 1);
        randomManagerQuote = Translation.GetText(stringList2[index2]);
        break;
      case MessageId.Randev_BigGame_6_SimilarB:
        List<string> stringList3 = new List<string>()
        {
          "randev-manager-quote-03",
          "randev-manager-quote-12",
          "randev-manager-quote-16",
          "randev-manager-quote-18",
          "randev-manager-quote-19",
          "randev-manager-quote-20"
        };
        int index3 = Game.instance.Random.Range(0, stringList3.Count - 1);
        randomManagerQuote = Translation.GetText(stringList3[index3]);
        break;
      case MessageId.Randev_BigGame_7_GenericA:
      case MessageId.Randev_BigGame_8_GenericB:
        List<string> stringList4 = new List<string>()
        {
          "randev-manager-quote-02",
          "randev-manager-quote-04",
          "randev-manager-quote-05",
          "randev-manager-quote-06",
          "randev-manager-quote-07",
          "randev-manager-quote-10",
          "randev-manager-quote-13",
          "randev-manager-quote-15",
          "randev-manager-quote-17"
        };
        int index4 = Game.instance.Random.Range(0, stringList4.Count - 1);
        randomManagerQuote = Translation.GetText(stringList4[index4]);
        break;
    }
    return randomManagerQuote;
  }

  public static string RandomNegativePlayerReport(int playerID)
  {
    List<string> source = new List<string>()
    {
      "randev-negative-player-report-2-A",
      "randev-negative-player-report-2-B",
      "randev-negative-player-report-2-C",
      "randev-negative-player-report-2-D"
    };
    int index = Game.instance.Random.Range(0, source.Count<string>() - 1);
    return Translation.GetText(source[index]);
  }

  public static string RandomPositivePlayerReport(int playerID)
  {
    List<string> source = new List<string>()
    {
      "randev-positive-player-report-2-A",
      "randev-positive-player-report-2-B",
      "randev-positive-player-report-2-C",
      "randev-positive-player-report-2-D"
    };
    int index = Game.instance.Random.Range(0, source.Count<string>() - 1);
    return Translation.GetText(source[index]);
  }

  public static bool IsFullMatch(MessageId ID)
  {
    List<MessageId> messageIdList = new List<MessageId>()
    {
      MessageId.Scout_Next_Opposition,
      MessageId.Cup_Drawn,
      MessageId.Randev_Cup_Draw,
      MessageId.Conti_Cup_Round_Drawn,
      MessageId.Randev_BigGame_1_RivalsA,
      MessageId.Randev_BigGame_2_RivalsB,
      MessageId.Randev_BigGame_3_RivalsC,
      MessageId.Randev_BigGame_4_RivalsD,
      MessageId.Randev_BigGame_5_SimilarA,
      MessageId.Randev_BigGame_6_SimilarB,
      MessageId.Randev_BigGame_7_GenericA,
      MessageId.Randev_BigGame_8_GenericB
    };
    for (int index = 0; index < messageIdList.Count; ++index)
    {
      if (ID == messageIdList[index])
        return false;
    }
    return true;
  }

  public static List<FirstFixtureDetails> GetInjuryFixtures(int playerID)
  {
    List<FirstFixtureDetails> injuryFixtures = new List<FirstFixtureDetails>();
    List<FixtureScheduleInfo> schedule = Game.CurrentUserClubData.Schedule;
    DateTime returnDate = Game.playerData(playerID).InjuryReturnDate;
    List<FixtureScheduleInfo> list = schedule.Where<FixtureScheduleInfo>((Func<FixtureScheduleInfo, bool>) (x => x.Date > Game.instance.CurrentDate && x.Date < returnDate)).ToList<FixtureScheduleInfo>();
    for (int index = 0; index < 3; ++index)
    {
      if (index < list.Count<FixtureScheduleInfo>())
      {
        short num = (int) list[index].Fixture.HomeTeamID == (int) Game.GetCurrentUserClubID() ? list[index].Fixture.AwayTeamID : list[index].Fixture.HomeTeamID;
        FirstFixtureDetails firstFixtureDetails = new FirstFixtureDetails()
        {
          Date = list[index].Date,
          Opponent = num,
          Venue = list[index].LocSymbol(Game.GetCurrentUserClubID()),
          CompetitionID = list[index].Fixture.CompetitionID,
          CompetitionType = list[index].Fixture.competitiontype
        };
        injuryFixtures.Add(firstFixtureDetails);
      }
    }
    return injuryFixtures;
  }

  public static string FormatDayDate(int day)
  {
    string str;
    switch (day)
    {
      case 1:
      case 21:
      case 31 /*0x1F*/:
        str = day.ToString() + "st";
        break;
      case 2:
      case 22:
        str = day.ToString() + "nd";
        break;
      case 3:
      case 23:
        str = day.ToString() + "rd";
        break;
      default:
        str = day.ToString() + "th";
        break;
    }
    return str;
  }

  public static string TransferKeyPoints(int playerID)
  {
    PlayerData playerData = Game.playerData(playerID);
    string str = "";
    switch (playerData.SquadStatus)
    {
      case ePlayerSquadStatus.None:
      case ePlayerSquadStatus.NotNeeded:
        str = str + Translation.GetText("tranreport-fringe-player") + Environment.NewLine;
        break;
      case ePlayerSquadStatus.KeyPlayer:
        str = str + Translation.GetText("tranreport-star-player") + Environment.NewLine;
        break;
      case ePlayerSquadStatus.FirstTeam:
        str = str + Translation.GetText("tranreport-firstteam-player") + Environment.NewLine;
        break;
      case ePlayerSquadStatus.Rotation:
      case ePlayerSquadStatus.Backup:
        str = !playerData.IsGoalKeeper ? str + Translation.GetText("tranreport-squad-player") + Environment.NewLine : str + Translation.GetText("tranreport-backup-keeper") + Environment.NewLine;
        break;
      case ePlayerSquadStatus.HotProspect:
        str = str + Translation.GetText("tranreport-prospect-player") + Environment.NewLine;
        break;
      case ePlayerSquadStatus.Youngster:
        str = str + Translation.GetText("tranreport-youngster-player") + Environment.NewLine;
        break;
    }
    string originalString = str + Environment.NewLine;
    if (!playerData.IsFreeAgent)
    {
      if (playerData.IsOnTransferList)
        originalString = (!Game.CurrentUserClubData.squad.SquadTopPlayers.Contains(playerID, 5) ? originalString + Translation.GetText("transfer-listed") + Environment.NewLine : originalString + Translation.GetText("moral-transfer-listed") + Environment.NewLine) + Environment.NewLine;
      originalString = $"{originalString}{Translation.GetText("contract-expiry")}: {TimeDateHelpers.FormatShortDateForVersion(playerData.Contract.ExpiryDate)}";
    }
    return Translation.TemplateReplace(originalString, new Dictionary<string, string>()
    {
      {
        "Player Name",
        Messages.HighlightReplacement(playerData.ShortName)
      },
      {
        "Club Name",
        Messages.HighlightReplacement(Club.GetName(playerData.ClubId))
      }
    });
  }

  internal static int GetInboxMessageByTemplateId(MessageId templateId, bool unreadOnly = false)
  {
    int messageByTemplateId = 0;
    foreach (Message message in Game.instance.CurrentManagedClub.messages)
    {
      if (message.TemplateID == templateId && (!unreadOnly || !message.Read))
      {
        messageByTemplateId = message.MessageId;
        break;
      }
    }
    return messageByTemplateId;
  }

  internal static int GetRandomEventMessageUnreadId()
  {
    int eventMessageUnreadId = 0;
    foreach (Message message in Game.instance.CurrentManagedClub.messages)
    {
      if (message.HasResponses && message.Player.IsEventType)
      {
        eventMessageUnreadId = message.MessageId;
        break;
      }
    }
    return eventMessageUnreadId;
  }
}
