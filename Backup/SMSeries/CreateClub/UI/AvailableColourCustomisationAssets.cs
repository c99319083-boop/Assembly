// Decompiled with JetBrains decompiler
// Type: SMSeries.CreateClub.UI.AvailableColourCustomisationAssets
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.CreateClub.UI;

[CreateAssetMenu(fileName = "Available Create Club Colour Customisation Assets", menuName = "Create Club/Available Create Club Colour Customisation Asset List")]
public class AvailableColourCustomisationAssets : ScriptableObject
{
  [SerializeField]
  private List<ColourAssetData> colourAssets = new List<ColourAssetData>();

  public List<ColourAssetData> GetColourAssets() => this.colourAssets;
}
