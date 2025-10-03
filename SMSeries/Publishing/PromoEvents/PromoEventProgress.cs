// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.PromoEventProgress
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class PromoEventProgress
{
  [JsonProperty("Uid")]
  public string UserID { get; set; }

  [JsonProperty("EventID")]
  public string EventID { get; set; }

  [JsonProperty("Milestones")]
  public List<EventMilestoneProgress> Milestones { get; set; } = new List<EventMilestoneProgress>();

  [JsonProperty("Value")]
  public int Value { get; set; }

  public static PromoEventProgress CurrentEventProgress
  {
    get => CustomerDataController.Instance.CustomerDataHolder.Userdata.CurrentEventProgress;
  }

  public bool UserHasProgress => !string.IsNullOrEmpty(this.UserID);

  public bool HasUnclaimedRewards
  {
    get
    {
      for (int index = 0; index < this.Milestones.Count; ++index)
      {
        EventMilestoneProgress milestone = this.Milestones[index];
        if (milestone.Earned && !milestone.Claimed)
          return true;
      }
      return false;
    }
  }
}
