// Decompiled with JetBrains decompiler
// Type: MemoryProfilerUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class MemoryProfilerUI : MonoBehaviour
{
  [SerializeField]
  private Text memoryDisp;
  [SerializeField]
  private Button hide;

  private void Start()
  {
    this.hide.onClick.AddListener((UnityAction) (() => this.memoryDisp.transform.parent.gameObject.SetActive(!this.memoryDisp.transform.parent.gameObject.activeInHierarchy)));
  }

  private void Update() => this.memoryDisp.text = MemoryProfiler.Instance.GetStatsText();
}
