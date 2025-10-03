// Decompiled with JetBrains decompiler
// Type: FacilityBuilding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class FacilityBuilding : MonoBehaviour
{
  public bool UpgradeInProgress;
  public int CurrentID;
  public FacilityBuilding.Paths[] PrefabTiers;

  [Serializable]
  public struct Paths
  {
    public int Level;
    public string PrefabPath;
    public string ConstPath;
  }
}
