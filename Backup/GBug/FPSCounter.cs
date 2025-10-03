// Decompiled with JetBrains decompiler
// Type: GBug.FPSCounter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace GBug;

public class FPSCounter : MonoBehaviour
{
  [SerializeField]
  private TMP_Text fpsText;
  private float deltaTime;

  private void Update()
  {
    this.deltaTime += (float) (((double) Time.unscaledDeltaTime - (double) this.deltaTime) * 0.10000000149011612);
    this.fpsText.text = $"{1f / this.deltaTime:0.}FPS";
  }
}
