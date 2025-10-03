// Decompiled with JetBrains decompiler
// Type: RemoteConfig
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public static class RemoteConfig
{
  public static bool UseEditorRemoteConfig => false;

  public static bool RemoteConfigReady => true;

  public static bool GetValue(RemoteKeys key, bool defaultValue) => defaultValue;

  public static double GetValue(RemoteKeys key, double defaultValue) => defaultValue;

  public static long GetValue(RemoteKeys key, long defaultValue) => defaultValue;

  public static string GetValue(RemoteKeys key, string defaultValue) => defaultValue;

  public static T GetJSON<T>(RemoteKeys remoteKey, string defaultValue)
  {
    return JsonConvert.DeserializeObject<T>(RemoteConfig.GetValue(remoteKey, defaultValue));
  }
}
