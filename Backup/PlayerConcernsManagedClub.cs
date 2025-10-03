// Decompiled with JetBrains decompiler
// Type: PlayerConcernsManagedClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class PlayerConcernsManagedClub
{
  public PlayerConcernPlayerFormExtra PlayerFormExtra { get; set; } = new PlayerConcernPlayerFormExtra();

  public PlayerConcernSquadStatusExtra ContractSquadStatusExtra { get; set; } = new PlayerConcernSquadStatusExtra();

  public PlayerConcernGameTime PlayerGameTime { get; set; } = new PlayerConcernGameTime();

  public PlayerConcernManagerRelationship ManagerRelationship { get; set; } = new PlayerConcernManagerRelationship();

  public Dictionary<int, DateTime> ConcernUnpauseDate { get; set; } = new Dictionary<int, DateTime>();

  public List<EventMoraleModifier> MoraleModifiers { get; set; } = new List<EventMoraleModifier>();

  public PlayerMemory PlayerMemory { get; set; } = new PlayerMemory();

  public int CalculateMoraleEffect(PlayerData playerData)
  {
    int moraleEffect = this.PlayerFormExtra.GetMoraleEffect(playerData) + this.ContractSquadStatusExtra.GetMoraleEffect(playerData) + this.PlayerGameTime.GetMoraleEffect(playerData) + this.ManagerRelationship.GetMoraleEffect(playerData);
    foreach (EventMoraleModifier moraleModifier in this.MoraleModifiers)
      moraleEffect += moraleModifier.GetMoraleEffect(playerData);
    return moraleEffect;
  }

  public DateTime GetConcernUnpauseDate(ConcernType concernType)
  {
    DateTime concernUnpauseDate;
    this.ConcernUnpauseDate.TryGetValue((int) concernType, out concernUnpauseDate);
    return concernUnpauseDate;
  }

  public void PauseConcernUntil(ConcernType concernType, DateTime pauseUntil)
  {
    this.ConcernUnpauseDate[(int) concernType] = pauseUntil;
  }

  public void AddMoraleModifier(EventMoraleModifier moraleModifier)
  {
    this.MoraleModifiers.Add(moraleModifier);
  }

  public void RemoveMoraleModifier(EventMoraleModifier.MoraleModifierID modifierID)
  {
    this.MoraleModifiers.RemoveAll((Predicate<EventMoraleModifier>) (x => x.EventID == modifierID));
  }

  public List<IMoraleHandler> GetAll()
  {
    List<IMoraleHandler> allConcerns = new List<IMoraleHandler>()
    {
      (IMoraleHandler) this.PlayerFormExtra,
      (IMoraleHandler) this.ContractSquadStatusExtra,
      (IMoraleHandler) this.PlayerGameTime,
      (IMoraleHandler) this.ManagerRelationship
    };
    this.MoraleModifiers.ForEach((Action<EventMoraleModifier>) (x => allConcerns.Add((IMoraleHandler) x)));
    return allConcerns;
  }
}
