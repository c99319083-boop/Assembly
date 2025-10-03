// Decompiled with JetBrains decompiler
// Type: ManagerCreation.CreationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

public abstract class CreationAssetData : ScriptableObject
{
  public static Action OnAssetSelected;
  public string translationID;
  public Sprite assetImage;
  public string[] MaterialResourcePaths;
  public int SkinIndex = -1;

  public abstract string ProductID { get; }

  public virtual void OnSelectProduct()
  {
    Action onAssetSelected = CreationAssetData.OnAssetSelected;
    if (onAssetSelected == null)
      return;
    onAssetSelected();
  }

  public virtual void OnDeselectProduct()
  {
  }

  public abstract bool IsSelected();
}
