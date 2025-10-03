// Decompiled with JetBrains decompiler
// Type: ManagerCreation.CameraRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace ManagerCreation;

public class CameraRotation : MonoBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler
{
  [SerializeField]
  [Range(100f, 500f)]
  private float rotationSpeed = 250f;
  private bool canRotate;

  public void OnSelect(BaseEventData eventData) => this.canRotate = true;

  public void OnDeselect(BaseEventData eventData) => this.canRotate = false;

  private void Update()
  {
    if (!this.canRotate || !Input.GetMouseButton(0))
      return;
    ManagerEditor3D.Instance.transform.Rotate(new Vector3(0.0f, -Input.GetAxis("Mouse X")) * Time.deltaTime * this.rotationSpeed);
  }
}
