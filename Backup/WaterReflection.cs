// Decompiled with JetBrains decompiler
// Type: WaterReflection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class WaterReflection : MonoBehaviour
{
  private Camera mainCamera;
  private Camera reflectionCamera;
  [Tooltip("The plane where the camera will be reflected, the water plane or any object with the same position and rotation")]
  public Transform reflectionPlane;
  [Tooltip("The texture used by the Water shader to display the reflection")]
  public RenderTexture outputTexture;
  public bool copyCameraParamerers;
  public float verticalOffset;
  private bool isReady;
  private Transform mainCamTransform;
  private Transform reflectionCamTransform;

  public void Awake()
  {
    this.mainCamera = Camera.main;
    this.reflectionCamera = this.GetComponent<Camera>();
    this.Validate();
  }

  private void Update()
  {
    if (!this.isReady)
      return;
    this.RenderReflection();
  }

  private void RenderReflection()
  {
    Vector3 forward = this.mainCamTransform.forward;
    Vector3 up = this.mainCamTransform.up;
    Vector3 position1 = this.mainCamTransform.position;
    position1.y += this.verticalOffset;
    Vector3 direction1 = this.reflectionPlane.InverseTransformDirection(forward);
    Vector3 direction2 = this.reflectionPlane.InverseTransformDirection(up);
    Vector3 position2 = this.reflectionPlane.InverseTransformPoint(position1);
    direction1.y *= -1f;
    direction2.y *= -1f;
    position2.y *= -1f;
    Vector3 vector3_1 = this.reflectionPlane.TransformDirection(direction1);
    Vector3 worldUp = this.reflectionPlane.TransformDirection(direction2);
    Vector3 vector3_2 = this.reflectionPlane.TransformPoint(position2);
    this.reflectionCamTransform.position = vector3_2;
    this.reflectionCamTransform.LookAt(vector3_2 + vector3_1, worldUp);
  }

  private void Validate()
  {
    if ((Object) this.mainCamera != (Object) null)
    {
      this.mainCamTransform = this.mainCamera.transform;
      this.isReady = true;
    }
    else
      this.isReady = false;
    if ((Object) this.reflectionCamera != (Object) null)
    {
      this.reflectionCamTransform = this.reflectionCamera.transform;
      this.isReady = true;
    }
    else
      this.isReady = false;
    if (!this.isReady || !this.copyCameraParamerers)
      return;
    this.copyCameraParamerers = !this.copyCameraParamerers;
    this.reflectionCamera.CopyFrom(this.mainCamera);
    this.reflectionCamera.targetTexture = this.outputTexture;
  }
}
