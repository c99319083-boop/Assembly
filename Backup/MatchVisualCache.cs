// Decompiled with JetBrains decompiler
// Type: MatchVisualCache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
public static class MatchVisualCache
{
  public static Dictionary<int, Material> skinMaterials = new Dictionary<int, Material>();
  public static Dictionary<int, Material> kitMaterials = new Dictionary<int, Material>();

  public static void ResetCache()
  {
    MatchVisualCache.skinMaterials.Clear();
    MatchVisualCache.kitMaterials.Clear();
  }
}
