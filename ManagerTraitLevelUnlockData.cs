// Decompiled with JetBrains decompiler
// Type: ManagerTraitLevelUnlockData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
[Serializable]
public class ManagerTraitLevelUnlockData
{
  [SerializeField]
  private TraitId traitId;
  [SerializeField]
  [Range(1f, 3f)]
  private int level;

  public TraitId TraitId => this.traitId;

  public int Level => this.level;
}
