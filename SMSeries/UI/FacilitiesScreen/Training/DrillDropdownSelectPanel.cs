// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.Training.DrillDropdownSelectPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen.Training;

public class DrillDropdownSelectPanel : MonoBehaviour
{
  [SerializeField]
  private List<DrillDropdownSelectRow> dropdownOptions;

  private void Awake()
  {
    for (int index = 0; index < this.dropdownOptions.Count; ++index)
      this.dropdownOptions[index].Populate(index);
  }
}
