// Decompiled with JetBrains decompiler
// Type: GBug.ProfilerPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using TMPro;
using Unity.Profiling;
using UnityEngine;

#nullable disable
namespace GBug;

public class ProfilerPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text systemMemory;
  [SerializeField]
  private TMP_Text reservedMemory;
  [SerializeField]
  private TMP_Text mainThread;
  [SerializeField]
  private TMP_Text drawCalls;
  [SerializeField]
  private TMP_Text triCount;
  private ProfilerRecorder systemMemoryRecorder;
  private ProfilerRecorder gcMemoryRecorder;
  private ProfilerRecorder mainThreadTimeRecorder;
  private ProfilerRecorder drawCallsCountRecorder;
  private ProfilerRecorder triCountRecorder;

  private void Awake()
  {
    this.systemMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
    this.gcMemoryRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved Memory");
    this.mainThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 15);
    this.drawCallsCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
    this.triCountRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
  }

  private void OnDestroy()
  {
    this.systemMemoryRecorder.Dispose();
    this.gcMemoryRecorder.Dispose();
    this.mainThreadTimeRecorder.Dispose();
    this.drawCallsCountRecorder.Dispose();
    this.triCountRecorder.Dispose();
  }

  private void Update()
  {
    this.systemMemory.SetText($"Frame Time: {this.GetRecorderFrameAverage(this.mainThreadTimeRecorder) * 9.9999999747524271E-07:F1} ms");
    this.reservedMemory.SetText("GC Memory: {0} MB", (float) (this.gcMemoryRecorder.LastValue / 1048576L /*0x100000*/));
    this.mainThread.SetText("System Memory: {0} MB", (float) (this.systemMemoryRecorder.LastValue / 1048576L /*0x100000*/));
    this.drawCalls.SetText("Draw Calls: {0}", (float) this.drawCallsCountRecorder.LastValue);
    this.triCount.SetText("Tris: {0}", (float) this.triCountRecorder.LastValue);
  }

  private double GetRecorderFrameAverage(ProfilerRecorder recorder)
  {
    int capacity = recorder.Capacity;
    if (capacity == 0)
      return 0.0;
    double num = 0.0;
    List<ProfilerRecorderSample> outSamples = new List<ProfilerRecorderSample>(capacity);
    recorder.CopyTo(outSamples);
    for (int index = 0; index < outSamples.Count; ++index)
      num += (double) outSamples[index].Value;
    return num / (double) capacity;
  }
}
