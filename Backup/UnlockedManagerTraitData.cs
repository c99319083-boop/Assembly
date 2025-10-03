// Decompiled with JetBrains decompiler
// Type: UnlockedManagerTraitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Diagnostics;

#nullable disable
[DebuggerDisplay("{TraitId} - Level: {currentTraitLevel}/{TraitData.MaxLevel}")]
[Serializable]
public class UnlockedManagerTraitData
{
  public int traitId;
  public int currentTraitLevel;

  public TraitId TraitId => (TraitId) this.traitId;

  public ManagerTraitData TraitData => ManagerTraitsController.Instance.GetTraitData(this.TraitId);

  public ManagerTraitLevelData CurrentLevelData
  {
    get => this.TraitData.GetLevelData(this.currentTraitLevel);
  }

  public int NextLevel
  {
    get => Math.Min(this.currentTraitLevel + 1, Math.Max(this.TraitData.MaxLevel, 0));
  }

  public bool AtMaxLevel => this.currentTraitLevel == this.TraitData.MaxLevel;

  public UnlockedManagerTraitData()
  {
  }

  public UnlockedManagerTraitData(ManagerTraitData baseTrait)
  {
    this.traitId = (int) baseTrait.TraitId;
    this.currentTraitLevel = 1;
  }

  public void IncreaseTraitLevel()
  {
    ++this.currentTraitLevel;
    AnalyticsController.TrackManagerTraitEvent(this.TraitId.ToString(), this.currentTraitLevel);
    CrashReportLogging.Log($"ManagerTraits - Level increased for trait added Id: {this.TraitId} | Level: {this.currentTraitLevel}");
    CustomerDataController.Instance.RequestSaveUserManagerProfile();
  }
}
