// Decompiled with JetBrains decompiler
// Type: Billboard
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Billboard : MonoBehaviour
{
  public Camera renderCamera;
  private bool getNewCam;
  public bool lockX;
  public bool lockY;
  public bool lockZ;
  public bool reverseFace;
  public Billboard.Axis axis;
  private Vector3 localEuler;
  private Vector3 targetPos;
  private Vector3 targetOrientation;

  public Vector3 GetAxis(Billboard.Axis refAxis)
  {
    switch (refAxis)
    {
      case Billboard.Axis.down:
        return Vector3.down;
      case Billboard.Axis.left:
        return Vector3.left;
      case Billboard.Axis.right:
        return Vector3.right;
      case Billboard.Axis.forward:
        return Vector3.forward;
      case Billboard.Axis.back:
        return Vector3.back;
      default:
        return Vector3.up;
    }
  }

  private void Update() => this.LookAtCamera();

  public void LookAtCamera()
  {
    if (this.lockX || this.lockY || this.lockZ)
      this.localEuler = this.transform.localEulerAngles;
    this.targetPos = this.transform.position + this.renderCamera.transform.rotation * (this.reverseFace ? Vector3.forward : Vector3.back);
    this.targetOrientation = this.renderCamera.transform.rotation * this.GetAxis(this.axis);
    this.transform.LookAt(this.targetPos, this.targetOrientation);
    if (!this.lockX && !this.lockY && !this.lockZ)
      return;
    this.transform.localEulerAngles = new Vector3(this.lockX ? this.localEuler.x : this.transform.localEulerAngles.x, this.lockY ? this.localEuler.y : this.transform.localEulerAngles.y, this.lockZ ? this.localEuler.z : this.transform.localEulerAngles.z);
  }

  public enum Axis
  {
    up,
    down,
    left,
    right,
    forward,
    back,
  }
}
