// Decompiled with JetBrains decompiler
// Type: MessageFactory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class MessageFactory
{
  public static Message Create(MessageTemplate template, Dictionary<string, string> replacements)
  {
    Message msg = Messages.SetupMessage(template, replacements);
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    PlayerMessage player,
    Dictionary<string, string> replacements = null)
  {
    if (replacements == null)
      replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(player, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Player = player;
    if ((template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Transfer_Bid_Sent) || template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Transfer_Contract_Accepted)) && (byte) Game.playerData(msg.Player.PlayerId).DisplayRating >= (byte) 90)
      msg.Type = eMessageType.Both;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    List<PlayerMessage> players,
    bool isEventType = false)
  {
    return MessageFactory.Create(template, players, (Dictionary<string, string>) null, isEventType);
  }

  public static Message Create(
    MessageTemplate template,
    List<PlayerMessage> players,
    Dictionary<string, string> replacements,
    bool isEventType = false)
  {
    if (replacements == null)
      replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(players[0], replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Players = players;
    msg.IsEventType = isEventType;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template, ClubMessage club)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(club, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    if (club.ClubId == (short) -1)
      club.ClubId = Game.instance.managedClub[Game.instance.g_currUser].ClubID;
    if (club.IsEventType)
      msg.Club.ClubEvent = club.ClubEvent;
    msg.Club = club;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    ClubMessage club,
    Dictionary<string, string> replacements)
  {
    Message msg = Messages.SetupMessage(template, replacements);
    if (club.ClubId == (short) -1)
      club.ClubId = Game.instance.managedClub[Game.instance.g_currUser].ClubID;
    if (club.IsEventType)
      msg.Club.ClubEvent = club.ClubEvent;
    msg.Club = club;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template, ClubMessage club, PlayerMessage player)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(club, replacements);
    Messages.SetUpReplacementDictionary(player, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Club = club;
    msg.Player = player;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    ClubMessage club,
    List<PlayerMessage> players)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(club, replacements);
    Messages.SetUpReplacementDictionary(players[0], replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Club = club;
    msg.Players = players;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template, MatchMessage match, PlayerMessage player)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(match, replacements, template);
    Messages.SetUpReplacementDictionary(player, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Player = player;
    msg.Match = match;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    PlayerMessage player,
    List<MatchMessage> matches)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(player, replacements);
    if (matches.Count<MatchMessage>() > 0)
      Messages.SetUpReplacementDictionary(matches[0], replacements, template);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Player = player;
    msg.Matches = matches;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template, MatchMessage match)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(match, replacements, template);
    if (template.TemplateID == Enum.GetName(typeof (MessageId), (object) MessageId.Cup_Knocked_Out))
    {
      replacements.Remove("Club From Name");
      if ((int) match.FixtureMessage.homeScore > (int) match.FixtureMessage.awayScore)
        replacements.Add("Club From Name", $"<color=#EFAD41>{Club.GetName(match.FixtureMessage.awayClubId)}</color>");
      else if ((int) match.FixtureMessage.awayScore > (int) match.FixtureMessage.homeScore)
        replacements.Add("Club From Name", $"<color=#EFAD41>{Club.GetName(match.FixtureMessage.homeClubId)}</color>");
      else if ((int) match.FixtureMessage.homePenalties > (int) match.FixtureMessage.awayPenalties)
        replacements.Add("Club From Name", $"<color=#EFAD41>{Club.GetName(match.FixtureMessage.awayClubId)}</color>");
      else if ((int) match.FixtureMessage.awayPenalties > (int) match.FixtureMessage.homePenalties)
        replacements.Add("Club From Name", $"<color=#EFAD41>{Club.GetName(match.FixtureMessage.homeClubId)}</color>");
    }
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Match = match;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(
    MessageTemplate template,
    ClubMessage club,
    List<MatchMessage> matches)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(club, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Club = club;
    msg.Matches = matches;
    Messages.AddMessage(msg);
    return msg;
  }

  public static Message Create(MessageTemplate template, ClubMessage club, MatchMessage match)
  {
    Dictionary<string, string> replacements = new Dictionary<string, string>();
    Messages.SetUpReplacementDictionary(match, replacements, template);
    Messages.SetUpReplacementDictionary(club, replacements);
    Message msg = Messages.SetupMessage(template, replacements);
    msg.Club = club;
    int num = template.HasSponsor ? 1 : 0;
    msg.Match = match;
    Messages.AddMessage(msg);
    return msg;
  }
}
