// Decompiled with JetBrains decompiler
// Type: ManagerCreation.CreationCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Cinemachine;
using SMSeries.UI.ManagerCreation;
using System;
using UnityEngine;

#nullable disable
namespace ManagerCreation;

public class CreationCamera : MonoBehaviour
{
  [SerializeField]
  private CreationCameraType type;
  private CinemachineVirtualCamera virtualCamera;

  public static CreationCameraType GetCameraType(CustomisationType type)
  {
    switch (type)
    {
      case CustomisationType.Skin:
        return CreationCameraType.Default;
      case CustomisationType.Hair:
        return CreationCameraType.Head;
      case CustomisationType.FacialHair:
        return CreationCameraType.Head;
      case CustomisationType.Accessory:
        return CreationCameraType.Default;
      case CustomisationType.Torso:
        return CreationCameraType.Torso;
      case CustomisationType.Legs:
        return CreationCameraType.Legs;
      case CustomisationType.Shoes:
        return CreationCameraType.Shoes;
      default:
        return CreationCameraType.Default;
    }
  }

  private void OnEnable()
  {
    this.virtualCamera = this.GetComponent<CinemachineVirtualCamera>();
    EditPanel.OnOptionSelected += new Action<CustomisationType>(this.OnOptionSelected);
    ManagerCreationModal.OnConfirmEditSelection += new Action(this.OnConfirmEditSelection);
  }

  private void OnDisable()
  {
    EditPanel.OnOptionSelected -= new Action<CustomisationType>(this.OnOptionSelected);
    ManagerCreationModal.OnConfirmEditSelection -= new Action(this.OnConfirmEditSelection);
  }

  private void OnOptionSelected(CustomisationType type)
  {
    this.OnToggleCamera(CreationCamera.GetCameraType(type));
  }

  private void OnConfirmEditSelection() => this.OnToggleCamera(CreationCameraType.Default);

  private void OnToggleCamera(CreationCameraType type)
  {
    this.virtualCamera.Priority = this.type == type ? 10 : 0;
  }
}
