// Decompiled with JetBrains decompiler
// Type: PlayerDebuController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class PlayerDebuController : MonoBehaviour
{
  public GameObject playerDebugPrefab;

  private void Start()
  {
    Object.Instantiate<GameObject>(this.playerDebugPrefab).GetComponent<Canvas>().worldCamera = this.GetComponentInChildren<Camera>();
  }
}
