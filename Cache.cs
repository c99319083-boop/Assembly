// Decompiled with JetBrains decompiler
// Type: Cache
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class Cache
{
  public DateTime dateStored;
  public Sprite sprite;

  public static void AddImageToCache(
    string fileName,
    DateTime date,
    Sprite sprite,
    Dictionary<string, Cache> imageCache)
  {
    imageCache.Add(fileName, new Cache()
    {
      dateStored = date,
      sprite = sprite
    });
  }

  public static void UpdateImageCache(
    string fileName,
    DateTime date,
    Sprite sprite,
    Dictionary<string, Cache> imageCache)
  {
    Cache cache = imageCache[fileName];
    cache.dateStored = date;
    cache.sprite = sprite;
  }
}
