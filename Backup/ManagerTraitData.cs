// Decompiled with JetBrains decompiler
// Type: ManagerTraitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "ManagerTraitData", menuName = "Data/Manager/Traits/Create Manager Trait Data")]
public class ManagerTraitData : ScriptableObject
{
  [SerializeField]
  private TraitId traitId;
  [SerializeField]
  private Sprite icon;
  [SerializeField]
  private ManagerTraitData.TraitModifierType modifierType;
  [SerializeField]
  private List<ManagerTraitLevelData> levels;

  public TraitId TraitId => this.traitId;

  public Sprite Icon => this.icon;

  public ManagerTraitData.TraitModifierType ModifierType => this.modifierType;

  public int MaxLevel => this.levels.Count;

  public virtual string GetBenefitText(int level)
  {
    float affectAmount = this.GetLevelData(level).AffectAmount;
    string benefitText;
    switch (this.modifierType)
    {
      case ManagerTraitData.TraitModifierType.None:
        benefitText = $"{affectAmount}";
        break;
      case ManagerTraitData.TraitModifierType.Flat:
        benefitText = (double) affectAmount > 0.0 ? $"+{affectAmount}" : $"{affectAmount}";
        break;
      case ManagerTraitData.TraitModifierType.Multiplier:
        benefitText = $"x{affectAmount}";
        break;
      case ManagerTraitData.TraitModifierType.Percentage:
        benefitText = (double) affectAmount > 0.0 ? $"+{affectAmount}%" : $"{affectAmount}%";
        break;
      default:
        benefitText = "-";
        break;
    }
    return benefitText;
  }

  public ManagerTraitLevelData GetLevelData(int level) => this.levels[level - 1];

  public enum TraitModifierType
  {
    None,
    Flat,
    Multiplier,
    Percentage,
  }
}
