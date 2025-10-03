// Decompiled with JetBrains decompiler
// Type: FacilityLevel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
[Serializable]
public class FacilityLevel
{
  public byte Level;
  public int Cost;
  public int DaysToComplete;
  public int ManagerLevelRequired;
  public Dictionary<byte, float> Benefits;

  public FacilityLevel()
  {
  }

  public FacilityLevel(
    byte Level,
    int Cost,
    int DaysToComplete,
    int ManagerLevelRequired,
    Dictionary<byte, float> Benefits)
  {
    this.Level = Level;
    this.Cost = Cost;
    this.DaysToComplete = DaysToComplete;
    this.ManagerLevelRequired = ManagerLevelRequired;
    this.Benefits = Benefits;
  }

  public int GetDaysToComplete()
  {
    int originalValue = 14 + 14 * (int) this.Level;
    UnlockedManagerTraitData trait;
    if (ManagerTraitsController.Instance.TryGetTrait(TraitId.QuickDryCement, out trait))
      originalValue = (int) Helpers.ApplyPercentageModifier((float) originalValue, trait.CurrentLevelData.AffectAmount);
    return originalValue;
  }
}
