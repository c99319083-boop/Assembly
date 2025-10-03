// Decompiled with JetBrains decompiler
// Type: GBug.CommandFeedback
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace GBug;

public class CommandFeedback : MonoBehaviour
{
  [SerializeField]
  [Range(0.0f, 5f)]
  private float displayDuration = 3f;
  private float timer;

  private void OnEnable() => this.timer = this.displayDuration;

  private void Update()
  {
    this.timer -= Time.deltaTime;
    if ((double) this.timer > 0.0)
      return;
    this.gameObject.SetActive(false);
  }
}
