// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.BadgeStyleAssetData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Badge Style Asset", menuName = "Create Club/Badge/Create Badge Style Asset")]
public class BadgeStyleAssetData : CustomisationAssetData
{
  public BadgeStyleAssetID assetID;

  public override string ProductID => this.assetID.ToString();
}
