// Decompiled with JetBrains decompiler
// Type: OnModalOpenedEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI;

#nullable disable
public class OnModalOpenedEvent : EventBase
{
  public Modal Modal { get; }

  public OnModalOpenedEvent(Modal modal) => this.Modal = modal;
}
