// Decompiled with JetBrains decompiler
// Type: PlayerConcernsScheduler
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
public class PlayerConcernsScheduler
{
  public ConcernsTriggerSquadStatus concernsTriggerSquadStatus = new ConcernsTriggerSquadStatus();
  public ConcernsTriggerGameTime concernsTriggerGameTime = new ConcernsTriggerGameTime();
  public ConcernsTriggerClubStatus concernsTriggerClubStatus = new ConcernsTriggerClubStatus();
  public ConcernsTriggerContractWage concernsTriggerContractWage = new ConcernsTriggerContractWage();
  public ConcernsTriggerClubResults concernsTriggerClubResults = new ConcernsTriggerClubResults();
  public ConcernsTriggerPlayerForm concernsTriggerPlayerForm = new ConcernsTriggerPlayerForm();
  public ConcernsTriggerColourCode concernsTriggerColourCode = new ConcernsTriggerColourCode();
  public ConcernsTriggerManagerRelationship ConcernsTriggerManagerRelationship = new ConcernsTriggerManagerRelationship();
  public Dictionary<ConcernType, ConcernsTrigger> triggers;

  public static PlayerConcernsScheduler Instance => Game.instance.playerConcernsScheduler;

  public PlayerConcernsScheduler() => this.SetupTriggers();

  public void SetupTriggers()
  {
    this.triggers = new Dictionary<ConcernType, ConcernsTrigger>()
    {
      {
        ConcernType.SquadStatus,
        (ConcernsTrigger) this.concernsTriggerSquadStatus
      },
      {
        ConcernType.GameTime,
        (ConcernsTrigger) this.concernsTriggerGameTime
      },
      {
        ConcernType.ClubStatus,
        (ConcernsTrigger) this.concernsTriggerClubStatus
      },
      {
        ConcernType.ContractWage,
        (ConcernsTrigger) this.concernsTriggerContractWage
      },
      {
        ConcernType.ClubResults,
        (ConcernsTrigger) this.concernsTriggerClubResults
      },
      {
        ConcernType.PlayerForm,
        (ConcernsTrigger) this.concernsTriggerPlayerForm
      },
      {
        ConcernType.ColourCode,
        (ConcernsTrigger) this.concernsTriggerColourCode
      },
      {
        ConcernType.ManagerRelationship,
        (ConcernsTrigger) this.ConcernsTriggerManagerRelationship
      }
    };
  }

  public void Process()
  {
    foreach (ConcernsTrigger concernsTrigger in this.triggers.Values)
      concernsTrigger.IfTriggerPointThenProcess();
    foreach (ConcernsTrigger concernsTrigger in this.triggers.Values)
    {
      concernsTrigger.ProcessPriorityQueue();
      concernsTrigger.ProcessQueue();
    }
  }

  public void ForceConcernCheckForClub(ConcernType concernTrigger, short clubId)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this.triggers[concernTrigger], "ForceConcernCheckForClub() for club: " + clubId.ToString());
    if (!this.triggers.ContainsKey(concernTrigger))
      throw new Exception("PlayerConcernsManager.InstantConcernTrigger() does not support " + concernTrigger.ToString());
    this.triggers[concernTrigger].RunConcernChecks(clubId);
  }

  public void ForceConcernCheckForPlayer(ConcernType concernTrigger, int playerId)
  {
    this.triggers[concernTrigger].RunConcernCheckForPlayer(playerId);
  }

  public void ForceFullConcernsCheckNow(ConcernType concernTrigger)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this.triggers[concernTrigger], "TriggerFullConcernsCheckNow() for all clubs");
    if (!this.triggers.ContainsKey(concernTrigger))
      throw new Exception("PlayerConcernsManager.InstantConcernTrigger() does not support " + concernTrigger.ToString());
    this.triggers[concernTrigger].ForceConcernsCheck();
  }

  public void AddToPriorityQueue(
    ConcernType concernTrigger,
    List<short> clubIDs,
    DateTime? runDate = null)
  {
    PlayerConcernsDebugger.Log((IPlayerConcernDebug) this.triggers[concernTrigger], "AddToPriorityQueue() for " + JsonConvert.SerializeObject((object) clubIDs));
    for (int index = 0; index < clubIDs.Count; ++index)
      this.AddToPriorityQueue(concernTrigger, clubIDs[index], runDate);
  }

  public void AddToPriorityQueue(ConcernType concernTrigger, short clubID, DateTime? runDate = null)
  {
    if (!this.triggers.ContainsKey(concernTrigger))
      throw new Exception("PlayerConcernsManager.AddToPriorityQueue() does not support " + concernTrigger.ToString());
    this.triggers[concernTrigger].AddToPriorityQueue(clubID, runDate ?? DateTime.MinValue);
  }
}
