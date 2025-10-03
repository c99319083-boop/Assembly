// Decompiled with JetBrains decompiler
// Type: FacilityCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cinemachine;
using System;
using UnityEngine;

#nullable disable
public class FacilityCamera : MonoBehaviour
{
  [SerializeField]
  private FacilitySection.Type facilityType;
  private CinemachineVirtualCamera cam;

  private void OnEnable()
  {
    this.cam = this.GetComponent<CinemachineVirtualCamera>();
    Facilities3D.OnChangeFacilityCamera += new Action<FacilitySection.Type>(this.ChangeFacilityCamera);
  }

  private void OnDisable()
  {
    Facilities3D.OnChangeFacilityCamera -= new Action<FacilitySection.Type>(this.ChangeFacilityCamera);
  }

  private void ChangeFacilityCamera(FacilitySection.Type facilityType)
  {
    this.cam.enabled = facilityType == this.facilityType;
  }
}
