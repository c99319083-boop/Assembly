// Decompiled with JetBrains decompiler
// Type: ChangeScreenInboxResponseCommand
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class ChangeScreenInboxResponseCommand : ChangeScreenCommand
{
  public override int ScreenID { get; } = 26;

  public int MessageID { get; }

  public ChangeScreenInboxResponseCommand(int messageID) => this.MessageID = messageID;

  public override void Execute()
  {
    UI.GetInstance().ChangeScreen(26, (object) this.MessageID);
    if (!((Object) UI.GetInstance().InboxScreen != (Object) null))
      return;
    UI.GetInstance().InboxScreen.RefreshMessage(this.MessageID);
  }
}
