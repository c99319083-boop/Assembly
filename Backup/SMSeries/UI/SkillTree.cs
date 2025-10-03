// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.SkillTree
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI;

public class SkillTree : MonoBehaviour
{
  public Action<ManagerTraitData, int> OnCellSelected;
  [SerializeField]
  private List<SkillTreeCell> cells;
  [SerializeField]
  [Range(0.01f, 0.5f)]
  private float animationInterval = 0.01f;
  private WaitForSeconds waitForSeconds;

  private void Awake()
  {
    for (int index = 0; index < this.cells.Count; ++index)
      this.cells[index].OnCellSelected += new Action<ManagerTraitData, int>(this.CellSelected);
    this.waitForSeconds = new WaitForSeconds(this.animationInterval);
  }

  private void OnEnable() => this.StartCoroutine(this.AnimateCells());

  public void Populate(List<ManagerTraitData> traits)
  {
    for (int index = 0; index < this.cells.Count; ++index)
      this.cells[index].SetLocked();
    for (int index = 0; index < traits.Count; ++index)
      this.PopulateTrait(traits[index]);
  }

  private void PopulateTrait(ManagerTraitData trait)
  {
    for (int index = 0; index < trait.MaxLevel; ++index)
    {
      int level = index + 1;
      this.PopulateCellForTrait(trait, level);
    }
  }

  private IEnumerator AnimateCells()
  {
    for (int index = 0; index < this.cells.Count; ++index)
      this.cells[index].ResetForAnimation();
    for (int i = 0; i < this.cells.Count; ++i)
    {
      this.cells[i].PlayAnimation();
      yield return (object) this.waitForSeconds;
    }
  }

  private void PopulateCellForTrait(ManagerTraitData trait, int level)
  {
    for (int index = 0; index < this.cells.Count; ++index)
    {
      if (this.cells[index].TraitId == trait.TraitId && this.cells[index].Level == level)
      {
        this.cells[index].Populate(trait, this.cells[index].Level);
        break;
      }
    }
  }

  private void CellSelected(ManagerTraitData trait, int level)
  {
    Action<ManagerTraitData, int> onCellSelected = this.OnCellSelected;
    if (onCellSelected == null)
      return;
    onCellSelected(trait, level);
  }

  public void AssignCells(List<SkillTreeCell> cells)
  {
    this.cells = cells;
    for (int index = 0; index < this.cells.Count; ++index)
    {
      this.cells[index].gameObject.name = $"SkillTreeCell_{this.cells[index].TraitId}_Lvl{this.cells[index].Level}";
      this.cells[index].GetComponent<Toggle>().group = this.GetComponent<ToggleGroup>();
    }
  }
}
