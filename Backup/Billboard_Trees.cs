// Decompiled with JetBrains decompiler
// Type: Billboard_Trees
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Billboard_Trees : MonoBehaviour
{
  public Transform camTransform;
  private Vector3 eulerAngles;

  private void Update()
  {
    this.transform.LookAt(this.camTransform.transform.position, Vector3.up);
    this.eulerAngles = this.transform.eulerAngles;
    this.eulerAngles.z = 0.0f;
    this.eulerAngles.y += 180f;
    this.eulerAngles.x = 0.0f;
    this.transform.eulerAngles = this.eulerAngles;
  }
}
