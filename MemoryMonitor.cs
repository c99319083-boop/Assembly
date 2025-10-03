// Decompiled with JetBrains decompiler
// Type: MemoryMonitor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using Unity.Profiling;
using UnityEngine;

#nullable disable
public class MemoryMonitor : MonoBehaviour
{
  private const int mbMultiplier = 1048576 /*0x100000*/;
  private const float SecondsBetweenWarnings = 300f;
  private static MemoryMonitor instance;
  private float timeSinceLastWarning = 300f;
  private float timePassed;
  private int highMemoryThreshold;
  private ProfilerRecorder totalReservedMemoryRecorder;
  private ProfilerRecorder systemUsedMemoryRecorder;

  private void Awake() => UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);

  private void Update()
  {
    this.timePassed += Time.deltaTime;
    this.timeSinceLastWarning = Math.Min(this.timeSinceLastWarning + Time.deltaTime, 300f);
    if ((double) this.timePassed <= 1.0)
      return;
    this.timePassed = 0.0f;
    if ((double) this.timeSinceLastWarning < 300.0)
      return;
    this.CheckMemory();
  }

  private void OnEnable()
  {
    this.totalReservedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Reserved Memory");
    this.systemUsedMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
  }

  private void OnDisable()
  {
    this.totalReservedMemoryRecorder.Dispose();
    this.systemUsedMemoryRecorder.Dispose();
  }

  private void SetMemoryThreshold() => this.highMemoryThreshold = SystemInfo.systemMemorySize / 2;

  private void CheckMemory()
  {
    if (this.totalReservedMemoryRecorder.LastValue / 1048576L /*0x100000*/ <= (long) this.highMemoryThreshold && this.systemUsedMemoryRecorder.LastValue / 1048576L /*0x100000*/ <= (long) this.highMemoryThreshold)
      return;
    this.timeSinceLastWarning = 0.0f;
    Helpers.ShowToast("Memory Usage Is Too High");
  }
}
