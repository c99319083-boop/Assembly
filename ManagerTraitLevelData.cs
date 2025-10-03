// Decompiled with JetBrains decompiler
// Type: ManagerTraitLevelData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[Serializable]
public class ManagerTraitLevelData
{
  [SerializeField]
  private string title;
  [SerializeField]
  private string description;
  [SerializeField]
  private int cost;
  [SerializeField]
  private float affectAmount;
  [SerializeField]
  private List<ManagerTraitLevelUnlockData> traitsNeededToUnlock;

  public string Title => this.title;

  public string Description => this.description;

  public int Cost => this.cost;

  public float AffectAmount => this.affectAmount;

  public List<ManagerTraitLevelUnlockData> TraitsNeededToUnlock => this.traitsNeededToUnlock;
}
