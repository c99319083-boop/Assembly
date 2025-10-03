// Decompiled with JetBrains decompiler
// Type: PlayerPrefsSerializer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

#nullable disable
public abstract class PlayerPrefsSerializer
{
  private static BinaryFormatter bf = new BinaryFormatter();

  public static void Save(string prefKey, object serializableObject)
  {
    using (MemoryStream serializationStream = new MemoryStream())
    {
      PlayerPrefsSerializer.bf.Serialize((Stream) serializationStream, serializableObject);
      PlayerPrefs.SetString(prefKey, Convert.ToBase64String(serializationStream.ToArray()));
    }
  }

  public static T Load<T>(string prefKey)
  {
    if (!PlayerPrefs.HasKey(prefKey))
      return default (T);
    using (MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(PlayerPrefs.GetString(prefKey))))
      return (T) PlayerPrefsSerializer.bf.Deserialize((Stream) serializationStream);
  }
}
