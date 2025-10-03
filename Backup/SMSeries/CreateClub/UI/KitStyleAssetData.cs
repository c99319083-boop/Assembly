// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.KitStyleAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Kit Style Asset", menuName = "Create Club/Kit/Create Kit Style Asset")]
public class KitStyleAssetData : CustomisationAssetData
{
  public KitStyleAssetID assetID;
  public Sprite styleImage;

  public override string ProductID => this.assetID.ToString();
}
