// Decompiled with JetBrains decompiler
// Type: FSG.iOSKeychain.Keychain
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using FSG.Utilities;
using System;
using System.IO;
using System.Text;
using UnityEngine;

#nullable disable
namespace FSG.iOSKeychain;

public static class Keychain
{
  private static Crypto mCryptoInstance = new Crypto("oPXJN744LGH5v2pX3BVj", "KlUiCgYcoHBzB8sjYA4z");

  private static string GetPath(string key)
  {
    return Path.Combine(Application.persistentDataPath, $"keychain-{key}.dat");
  }

  public static string GetValue(string key)
  {
    try
    {
      string path = Keychain.GetPath(key);
      if (!File.Exists(path))
        return string.Empty;
      byte[] input = File.ReadAllBytes(path);
      return Encoding.UTF8.GetString(Keychain.mCryptoInstance.Decrypt(input));
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
      return string.Empty;
    }
  }

  public static void SetValue(string key, string value)
  {
    try
    {
      File.WriteAllBytes(Keychain.GetPath(key), Keychain.mCryptoInstance.Encrypt(Encoding.UTF8.GetBytes(value)));
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }

  public static void DeleteValue(string key)
  {
    try
    {
      string path = Keychain.GetPath(key);
      if (!File.Exists(path))
        return;
      File.Delete(path);
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }
}
