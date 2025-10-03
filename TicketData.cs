// Decompiled with JetBrains decompiler
// Type: TicketData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class TicketData
{
  [JsonProperty("Comments")]
  public List<SupportMessage> Comments = new List<SupportMessage>();
  [JsonProperty("CustomerDeviceData")]
  public CustomerDeviceData CustomerDeviceData = new CustomerDeviceData();
  [JsonProperty("Date")]
  public long Date;
  [JsonProperty("TicketID")]
  public string TicketID;
  [JsonProperty("CustomerUid")]
  public string CustomerUid;
  [JsonProperty("PurchaseTotal")]
  public double PurchaseTotal;
  [JsonProperty("SaveFile")]
  public string SaveFile;
  [JsonProperty("Status")]
  public int Status;
}
