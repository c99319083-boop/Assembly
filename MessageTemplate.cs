// Decompiled with JetBrains decompiler
// Type: MessageTemplate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
[Serializable]
public class MessageTemplate
{
  public string TemplateID { get; set; } = "";

  public eMessageType Type { get; set; }

  public MessageSubType SubType { get; set; }

  public List<TextStringDictionary> TitleStrings { get; set; } = new List<TextStringDictionary>();

  public List<TextStringDictionary> TextStrings { get; set; } = new List<TextStringDictionary>();

  public bool HasResponses { get; set; }

  public List<MessageResponse> Responses { get; set; } = new List<MessageResponse>();

  public bool HasSponsor { get; set; }

  public int SponsorID { get; set; } = -1;

  public List<ButtonInfo> ButtonTypes { get; set; } = new List<ButtonInfo>();

  public int StringToUse { get; set; } = -1;

  public MessageFilterType FilterType { get; set; }

  public MessageTemplate DeepCopy()
  {
    MessageTemplate messageTemplate = (MessageTemplate) this.MemberwiseClone();
    messageTemplate.TitleStrings = this.TitleStrings.Select<TextStringDictionary, TextStringDictionary>((Func<TextStringDictionary, TextStringDictionary>) (m => m)).ToList<TextStringDictionary>();
    messageTemplate.TextStrings = this.TextStrings.Select<TextStringDictionary, TextStringDictionary>((Func<TextStringDictionary, TextStringDictionary>) (m => m)).ToList<TextStringDictionary>();
    messageTemplate.ButtonTypes = this.ButtonTypes.Select<ButtonInfo, ButtonInfo>((Func<ButtonInfo, ButtonInfo>) (m => m)).ToList<ButtonInfo>();
    if (this.Responses != null)
      messageTemplate.Responses = this.Responses.Select<MessageResponse, MessageResponse>((Func<MessageResponse, MessageResponse>) (m => m.DeepCopy())).ToList<MessageResponse>();
    return messageTemplate;
  }
}
