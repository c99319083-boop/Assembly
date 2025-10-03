// Decompiled with JetBrains decompiler
// Type: MessageResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
[Serializable]
public class MessageResponse
{
  public string Text { get; set; } = "";

  public ResponseEffectID EffectID { get; set; }

  public MessageResponse DeepCopy()
  {
    return new MessageResponse()
    {
      Text = this.Text,
      EffectID = this.EffectID
    };
  }
}
