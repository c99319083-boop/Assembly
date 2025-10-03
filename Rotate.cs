// Decompiled with JetBrains decompiler
// Type: Rotate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class Rotate : MonoBehaviour
{
  private Vector3 angle;

  private void Start() => this.angle = this.transform.eulerAngles;

  private void Update()
  {
    this.angle.y += Time.deltaTime * 100f;
    this.transform.eulerAngles = this.angle;
  }
}
