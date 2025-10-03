// Decompiled with JetBrains decompiler
// Type: SMSeries.Publishing.PromoEvents.EventMilestoneProgress
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
namespace SMSeries.Publishing.PromoEvents;

public class EventMilestoneProgress
{
  [JsonProperty("Claimed")]
  public bool Claimed { get; set; }

  [JsonProperty("Earned")]
  public bool Earned { get; set; }

  [JsonProperty("Milestone")]
  public int Milestone { get; set; }

  [JsonProperty("Rewards")]
  public EventReward Rewards { get; set; }

  public MilestoneState MilestoneState
  {
    get
    {
      if (this.Claimed)
        return MilestoneState.Claimed;
      return this.Earned ? MilestoneState.Available : MilestoneState.Unavailable;
    }
  }
}
