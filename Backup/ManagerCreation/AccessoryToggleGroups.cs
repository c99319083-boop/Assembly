// Decompiled with JetBrains decompiler
// Type: ManagerCreation.AccessoryToggleGroups
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace ManagerCreation;

public class AccessoryToggleGroups : MonoBehaviour
{
  public ToggleGroup headToggleGroup;
  public ToggleGroup shoulderToggleGroup;

  public ToggleGroup GetToggleGroup(
    AccessoryCreationAssetData.AccessoryType accessoryType)
  {
    if (accessoryType == AccessoryCreationAssetData.AccessoryType.Head)
      return this.headToggleGroup;
    return accessoryType == AccessoryCreationAssetData.AccessoryType.Shoulders ? this.shoulderToggleGroup : (ToggleGroup) null;
  }
}
