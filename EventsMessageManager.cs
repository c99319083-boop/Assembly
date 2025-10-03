// Decompiled with JetBrains decompiler
// Type: EventsMessageManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class EventsMessageManager
{
  internal static void PlayerEventContractWageEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ContractWage_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractwage-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractwage-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractwage-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventContractExtensionEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ContractExtension_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractextension-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractextension-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-contractextension-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventNeedRestEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_NeedRest_Entry);
    template.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    string name = Club.GetName((int) nextFixtureForTeam.fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? nextFixtureForTeam.fixture.AwayTeamID : nextFixtureForTeam.fixture.HomeTeamID);
    stringReplacements.Add("Opponent Club Name", name);
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-needrest-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-needrest-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-needrest-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    }, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventPlayNextMatchEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_PlayNextMatch_Entry);
    template.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    NextFixtureInfo nextFixtureForTeam = FixtureListHelpers.GetNextFixtureForTeam(Game.instance.CurrentManagedClubId);
    string name = Club.GetName((int) nextFixtureForTeam.fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? nextFixtureForTeam.fixture.AwayTeamID : nextFixtureForTeam.fixture.HomeTeamID);
    stringReplacements.Add("Opponent Club Name", name);
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-playnextmatch-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-playnextmatch-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-playnextmatch-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventFansTurnOnPlayerEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_FansTurnOnPlayer_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-fansturnonplayer-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-fansturnonplayer-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-fansturnonplayer-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventPreSeasonUnfitPlayerEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_PreSeasonUnfitPlayer_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-preseasonunfitplayer-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-preseasonunfitplayer-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-preseasonunfitplayer-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventForeignPlayerGoingHomeEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ForeignPlayerGoingHome_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-foreignplayervisithome-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-foreignplayervisithome-resp-2"), playerEvent.EventStringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventWantsTransferEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_WantsTransfer_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventNewSigningConcernEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_NewSigningConcern_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-concernnewsigning-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-concernnewsigning-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-concernnewsigning-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventSubbedOffAngryEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_SubbedOffAngry_Entry);
    template.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    NextFixtureInfo lastFixture = FixtureListHelpers.GetLastFixture(Game.instance.CurrentManagedClubId);
    string name = Club.GetName((int) lastFixture.fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? lastFixture.fixture.AwayTeamID : lastFixture.fixture.HomeTeamID);
    stringReplacements.Add("Last Match Opponent Name", name);
    stringReplacements.Add("Last Match Score", $"{lastFixture.fixture.score[0]}-{lastFixture.fixture.score[1]}");
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-subbedoffangry-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-subbedoffangry-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-subbedoffangry-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    }, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventDroppedLastMatchEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template1 = Messages.GetTemplate(MessageId.PlayerEvent_DroppedLastMatch_Entry);
    template1.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    NextFixtureInfo lastFixture = FixtureListHelpers.GetLastFixture(Game.instance.CurrentManagedClubId);
    if (lastFixture == null)
    {
      playerEvent.ConcludeEvent();
    }
    else
    {
      string name = Club.GetName((int) lastFixture.fixture.HomeTeamID == (int) Game.instance.CurrentManagedClubId ? lastFixture.fixture.AwayTeamID : lastFixture.fixture.HomeTeamID);
      stringReplacements.Add("Last Match Opponent Name", name);
      stringReplacements.Add("Last Match Score", $"{lastFixture.fixture.score[0]}-{lastFixture.fixture.score[1]}");
      ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
      {
        new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-droppedlastmatch-resp-1"), stringReplacements), 0),
        new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-droppedlastmatch-resp-2"), stringReplacements), 1),
        new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-droppedlastmatch-resp-3"), stringReplacements), 2)
      };
      MessageTemplate template2 = template1;
      PlayerMessage player = new PlayerMessage();
      player.PlayerId = playerID;
      player.IsEventType = true;
      player.PlayerEvent = playerEvent;
      player.EventID = playerEvent.EventID;
      Dictionary<string, string> replacements = stringReplacements;
      Message message = MessageFactory.Create(template2, player, replacements);
      EventsMessageManager.AddEntryTimeStamp(message.MessageId);
      playerEvent.EventMessageID = message.MessageId;
    }
  }

  internal static void PlayerEventSquadIllnessEntry(int playerID, PlayerEvent playerEvent)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_SquadIllness_Entry);
    template.StringToUse = 0;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventSquadIllnessEntryMultiple(
    List<int> playerIDs,
    PlayerEvent playerEvent)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_SquadIllness_Entry);
    template.StringToUse = 1;
    Message message = MessageFactory.Create(template, Messages.CreatePlayerList(playerIDs), true);
    message.EventId = playerEvent.EventID;
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventManagerFallOutEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ManagerFallOut_Entry);
    if (stringIndex == 0)
      template.StringToUse = Game.Rand.Next(template.TextStrings.Count);
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-managerfallout-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-managerfallout-resp-3"), playerEvent.EventStringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventNewChallengeEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_NewChallenge_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-newchallenge-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-newchallenge-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-newchallenge-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventPaternityLeaveEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_PaternityLeave_Entry);
    template.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Number Of Weeks", "2");
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-paternityleave-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-paternityleave-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-paternityleave-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    }, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventMediaPraisePlayerEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_MediaPraisePlayer_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-mediapraiseplayer-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-mediapraiseplayer-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-mediapraiseplayer-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventTrainingBustUpEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_TrainingBustUp_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingbustup-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingbustup-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingbustup-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventStressTestEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_StressTest_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventSpotlightPlayerEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_SpotlightPlayer_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-spotlightplayer-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-spotlightplayer-resp-2"), playerEvent.EventStringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventTrainingPerformanceEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_TrainingPerformance_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingperformance-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingperformance-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-trainingperformance-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventFreeScoutReportEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_FreeScoutReport_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-freescoutreport-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-freescoutreport-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-event-freescoutreport-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventBigGamePlayersEntry(
    List<int> playerIDs,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_BigGamePlayers_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, Messages.CreatePlayerList(playerIDs), true);
    message.EventId = playerEvent.EventID;
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernGameTimeEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-gametime-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-gametime-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-gametime-resp-5"), playerEvent.EventStringReplacements), 3)
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernGameTime_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernGameTimeNextSeasonEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-gametime-resp-4"), playerEvent.EventStringReplacements), 2),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-gametime-resp-5"), playerEvent.EventStringReplacements), 3)
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernGameTime_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernGameTimeTransferRequestEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-3"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-2"), playerEvent.EventStringReplacements), 1)
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernGameTimeTransferRequest_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernClubStatusEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernClubStatus_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-clubstatus-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-clubstatus-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-clubstatus-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernClubStatusTransferRequestEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.Concern_ClubStatus_TransferRequest);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-3"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-2"), playerEvent.EventStringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernContractWageEntry(
    int playerID,
    PlayerEvent playerEvent,
    int expectedWage,
    int stringIndex = 0)
  {
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Wage", MonetaryHelpers.GetLongValueText((double) expectedWage));
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernContractWage_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-contractwage-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-contractwage-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-contractwage-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    }, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernNotNeededEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernNotNeeded_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-notneeded-resp-1"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-notneeded-resp-2"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-notneeded-resp-3"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernSquadStatusTooLowEntry(
    int playerID,
    PlayerEvent playerEvent,
    ePlayerSquadStatus requestedStatus,
    ePlayerSquadStatus compromiseStatus,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernSquadStatusTooLow_Entry);
    template.StringToUse = stringIndex;
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Requested Squad Status", PlayerSquadStatus.GetStatusString(requestedStatus));
    stringReplacements.Add("Compromise Squad Status", PlayerSquadStatus.GetStatusString(compromiseStatus));
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-3"), stringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    message.Text = Translation.TemplateReplace(message.Text, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernSquadStatusTooLowNoCompromiseEntry(
    int playerID,
    PlayerEvent playerEvent,
    ePlayerSquadStatus requestedStatus,
    int stringIndex = 0)
  {
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Requested Squad Status", PlayerSquadStatus.GetStatusString(requestedStatus));
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernSquadStatusTooLow_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-2"), stringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    message.Text = Translation.TemplateReplace(message.Text, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernGameTimeTooHighEntry(
    int playerID,
    PlayerEvent playerEvent,
    ePlayerSquadStatus requestedStatus,
    int stringIndex = 0)
  {
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Requested Squad Status", PlayerSquadStatus.GetStatusString(requestedStatus));
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernGameTimeTooHigh_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-2"), stringReplacements), 1)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    message.Text = Translation.TemplateReplace(message.Text, stringReplacements);
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernSquadStatusBelowExpectedEntry(
    int playerID,
    PlayerEvent playerEvent,
    ePlayerSquadStatus requestedStatus,
    ePlayerSquadStatus compromiseStatus,
    int stringIndex = 0)
  {
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Requested Squad Status", PlayerSquadStatus.GetStatusString(requestedStatus));
    stringReplacements.Add("Compromise Squad Status", PlayerSquadStatus.GetStatusString(compromiseStatus));
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-2"), stringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-3"), stringReplacements), 2)
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernSquadStatusBelowExpected_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernSquadStatusBelowExpectedNoCompromiseEntry(
    int playerID,
    PlayerEvent playerEvent,
    ePlayerSquadStatus requestedStatus,
    int stringIndex = 0)
  {
    Dictionary<string, string> stringReplacements = playerEvent.EventStringReplacements;
    stringReplacements.Add("Requested Squad Status", PlayerSquadStatus.GetStatusString(requestedStatus));
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-1"), stringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-squadstatus-resp-2"), stringReplacements), 2)
    };
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernSquadStatusBelowExpected_NoCompromise_Entry);
    template.StringToUse = stringIndex;
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  internal static void PlayerEventConcernTransferRequestEntry(
    int playerID,
    PlayerEvent playerEvent,
    int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.PlayerEvent_ConcernTransferRequest_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) playerEvent.Nodes[playerEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-3"), playerEvent.EventStringReplacements), 0),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-1"), playerEvent.EventStringReplacements), 1),
      new NodeOption(Translation.TemplateReplace(Translation.GetText("msg-concern-transferrequest-resp-2"), playerEvent.EventStringReplacements), 2)
    };
    Message message = MessageFactory.Create(template, new PlayerMessage()
    {
      PlayerId = playerID,
      IsEventType = true,
      PlayerEvent = playerEvent,
      EventID = playerEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    playerEvent.EventMessageID = message.MessageId;
  }

  private static void AddEntryTimeStamp(int messageID)
  {
    string str1 = $"{(ValueType) '⫬'} {"￢"} {TimeDateHelpers.FormatShortDateForVersion(Game.instance.CurrentDate)}";
    Message message = Game.instance.CurrentManagedClub.messages.Where<Message>((Func<Message, bool>) (x => x.MessageId == messageID)).FirstOrDefault<Message>();
    if (message == null)
      return;
    string str2 = $"{(ValueType) '⫬'} {"⌙"} {message.Text}";
    message.Text = str1 + str2;
  }

  internal static void ClubEventManagerPoachRumourEntry(ClubEvent clubEvent, int stringIndex = 0)
  {
    MessageTemplate template = Messages.GetTemplate(MessageId.ClubEvent_ManagerPoach_Entry);
    template.StringToUse = stringIndex;
    ((OptionsNode) clubEvent.Nodes[clubEvent.CurrentNodeID]).Options = new List<NodeOption>()
    {
      new NodeOption("I love the  club and have no intention of leaving", 0),
      new NodeOption("First I have heard but I am open to it", 1)
    };
    Message message = MessageFactory.Create(template, new ClubMessage()
    {
      IsEventType = true,
      ClubEvent = clubEvent,
      EventID = clubEvent.EventID
    });
    EventsMessageManager.AddEntryTimeStamp(message.MessageId);
    clubEvent.EventMessageID = message.MessageId;
  }
}
