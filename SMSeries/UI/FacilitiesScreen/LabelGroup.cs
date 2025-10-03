// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.FacilitiesScreen.LabelGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.FacilitiesScreen;

public class LabelGroup : MonoBehaviour
{
  [SerializeField]
  private List<GameObject> labels;

  private void OnEnable()
  {
    Facilities3D.OnChangeFacilityCamera += new Action<FacilitySection.Type>(this.OnScreenChange);
  }

  private void OnDisable()
  {
    Facilities3D.OnChangeFacilityCamera -= new Action<FacilitySection.Type>(this.OnScreenChange);
  }

  private void OnScreenChange(FacilitySection.Type facilityType)
  {
    this.ToggleLabels(facilityType == FacilitySection.Type.OVERVIEW);
  }

  private void ToggleLabels(bool enable)
  {
    for (int index = 0; index < this.labels.Count; ++index)
      this.labels[index].SetActive(enable);
  }
}
