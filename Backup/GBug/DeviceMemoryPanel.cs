// Decompiled with JetBrains decompiler
// Type: GBug.DeviceMemoryPanel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Profiling;

#nullable disable
namespace GBug;

public class DeviceMemoryPanel : MonoBehaviour
{
  [SerializeField]
  private TMP_Text reservedMemoryDisplay;
  [SerializeField]
  private TMP_Text allocatedMemoryDisplay;
  [SerializeField]
  private TMP_Text unusedReservedMemoryDisplay;
  private long reservedMemory;
  private long allocatedMemory;
  private long unusedReservedMemory;
  private float reservedMemoryMB;
  private float allocatedMemoryMB;
  private float unusedReservedMemoryMB;

  private void Update()
  {
    this.reservedMemory = Profiler.GetTotalReservedMemoryLong();
    this.allocatedMemory = Profiler.GetTotalAllocatedMemoryLong();
    this.unusedReservedMemory = Profiler.GetTotalUnusedReservedMemoryLong();
    this.reservedMemoryMB = (float) this.reservedMemory / 1048576f;
    this.allocatedMemoryMB = (float) this.allocatedMemory / 1048576f;
    this.unusedReservedMemoryMB = (float) this.unusedReservedMemory / 1048576f;
    this.reservedMemoryDisplay.SetText("Reserved Memory: {0.00}MB ", this.reservedMemoryMB);
    this.allocatedMemoryDisplay.SetText("Allocated Memory: {0:0}MB ", this.allocatedMemoryMB);
    this.unusedReservedMemoryDisplay.SetText("Unused Reserved Memory: {0:0}MB ", this.unusedReservedMemoryMB);
  }
}
