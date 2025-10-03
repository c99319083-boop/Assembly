// Decompiled with JetBrains decompiler
// Type: ManagerTraitDataCollection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
[CreateAssetMenu(fileName = "Manager Trait Data Collection", menuName = "Data/Manager/Traits/Create Trait Data Collection")]
public class ManagerTraitDataCollection : ScriptableObject
{
  [SerializeField]
  private List<ManagerTraitData> traitDatas;

  public List<ManagerTraitData> TraitDatas => this.traitDatas;

  public ManagerTraitData GetTrait(TraitId traitId)
  {
    for (int index = 0; index < this.traitDatas.Count; ++index)
    {
      if (this.traitDatas[index].TraitId == traitId)
        return this.traitDatas[index];
    }
    return (ManagerTraitData) null;
  }
}
