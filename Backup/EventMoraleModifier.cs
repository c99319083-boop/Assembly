// Decompiled with JetBrains decompiler
// Type: EventMoraleModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class EventMoraleModifier : IMoraleHandler
{
  public EventMoraleModifier.MoraleModifierID EventID { get; set; }

  public string MoraleText { get; set; }

  public int MoraleModifier { get; set; }

  public DateTime ExpiryDate { get; set; }

  public EventMoraleModifier()
  {
  }

  public EventMoraleModifier(
    EventMoraleModifier.MoraleModifierID moraleModifierID,
    string moraleText,
    int moraleModifier,
    DateTime expiryDate)
  {
    this.EventID = moraleModifierID;
    this.MoraleText = moraleText;
    this.MoraleModifier = moraleModifier;
    this.ExpiryDate = expiryDate;
  }

  public int GetMoraleEffect(PlayerData playerData) => this.MoraleModifier;

  public static EventMoraleModifier CreateMoraleModifier(
    EventMoraleModifier.MoraleModifierID modifierID,
    int moraleChange,
    DateTime expiry)
  {
    return modifierID == EventMoraleModifier.MoraleModifierID.ConcernedAtSigning ? new EventMoraleModifier(EventMoraleModifier.MoraleModifierID.ConcernedAtSigning, Translation.GetText("event-morale-concernedatsigning"), moraleChange, expiry) : (EventMoraleModifier) null;
  }

  public enum MoraleModifierID
  {
    None = -1, // 0xFFFFFFFF
    ConcernedAtSigning = 0,
    AngryAtBeingSubbedOff = 1,
    AngryAtBeingDropped = 2,
    UpsetAtBeingLeftOut = 3,
    WantsNewChallenge = 4,
    BrokenPromise = 5,
    RefuseRequest = 6,
  }
}
