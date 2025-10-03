// Decompiled with JetBrains decompiler
// Type: OnCareerHistoryUpdatedEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class OnCareerHistoryUpdatedEvent : EventBase
{
  public CareerEntry CareerEntry { get; }

  public SeasonHistory CurrentSeasonHistory
  {
    get => this.CareerEntry.seasonHistory[Game.instance.g_season.SeasonID];
  }

  public OnCareerHistoryUpdatedEvent(CareerEntry careerEntry) => this.CareerEntry = careerEntry;
}
