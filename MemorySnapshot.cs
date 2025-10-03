// Decompiled with JetBrains decompiler
// Type: MemorySnapshot
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Profiling;

#nullable disable
public class MemorySnapshot
{
  public HashSet<Object> objectsInSnapshot;
  public long MemoryUseAtSnapshot;

  public void TakeSnapshot()
  {
    this.MemoryUseAtSnapshot = Profiler.GetTotalAllocatedMemoryLong();
    this.PopulateObjects();
  }

  public void PopulateObjects()
  {
    Object[] objectsOfTypeAll = Resources.FindObjectsOfTypeAll<Object>();
    this.objectsInSnapshot = new HashSet<Object>();
    for (int index = 0; index < objectsOfTypeAll.Length; ++index)
      this.objectsInSnapshot.Add(objectsOfTypeAll[index]);
  }

  public void AddObjectToSnapshot(Object o)
  {
    if (this.objectsInSnapshot == null)
      this.objectsInSnapshot = new HashSet<Object>();
    if (this.objectsInSnapshot.Contains(o))
      return;
    this.objectsInSnapshot.Add(o);
  }
}
