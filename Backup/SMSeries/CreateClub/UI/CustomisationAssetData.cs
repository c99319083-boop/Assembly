// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.CustomisationAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

public abstract class CustomisationAssetData : ScriptableObject
{
  public string translationID;
  public Sprite assetImage;

  public abstract string ProductID { get; }

  public virtual void OnSelectProduct()
  {
  }

  public virtual void OnDeselectProduct()
  {
  }
}
