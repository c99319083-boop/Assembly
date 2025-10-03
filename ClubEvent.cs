// Decompiled with JetBrains decompiler
// Type: ClubEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ClubEvent : RandomGameEvent
{
  public virtual bool EventCriteria()
  {
    throw new NotImplementedException("EventCriteria should be implemented in classes derived from ClubEvent");
  }

  public override void DebugMessage()
  {
    DebugSM.LogError($"EVENT: {this.EventName} | CURRENT NODE: {this.CurrentNodeID} | START DATE: {this.EventStartDate}");
  }
}
