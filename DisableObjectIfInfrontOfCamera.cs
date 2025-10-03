// Decompiled with JetBrains decompiler
// Type: DisableObjectIfInfrontOfCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class DisableObjectIfInfrontOfCamera : MonoBehaviour
{
  private const float distToDisable = 50f;
  private MeshRenderer mr;

  private void Start() => this.mr = this.GetComponent<MeshRenderer>();

  private void Update() => this.CheckToHide();

  private void CheckToHide()
  {
    if ((Object) MatchCameraController.instance == (Object) null || (Object) MatchCameraController.instance.ActiveCamera == (Object) null)
      return;
    if ((double) Vector3.Distance(this.transform.position, MatchCameraController.instance.ActiveCamera.transform.position) < 50.0)
      this.mr.enabled = false;
    else
      this.mr.enabled = true;
  }
}
