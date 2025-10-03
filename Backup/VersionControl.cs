// Decompiled with JetBrains decompiler
// Type: VersionControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class VersionControl
{
  public static System.Version BuildVersion = new System.Version(Application.version);

  public static VersionControl.GameVersion CurrentGameVersion
  {
    get
    {
      return VersionControl.GetGameVersion($"{VersionControl.BuildVersion.Major}.{VersionControl.BuildVersion.Minor}.{VersionControl.BuildVersion.Build}");
    }
  }

  public static bool IsExactVersion(VersionControl.GameVersion smVersion)
  {
    return VersionControl.CurrentGameVersion == smVersion;
  }

  public static bool IsBeforeVersion(VersionControl.GameVersion smVersion)
  {
    return VersionControl.CurrentGameVersion < smVersion;
  }

  public static bool IsAtLeastVersion(VersionControl.GameVersion smVersion)
  {
    return VersionControl.CurrentGameVersion >= smVersion;
  }

  public static bool IsExactVersion(string buildVersion, VersionControl.GameVersion smVersion)
  {
    return VersionControl.GetGameVersion(buildVersion) == smVersion;
  }

  public static bool IsBeforeVersion(string buildVersion, VersionControl.GameVersion smVersion)
  {
    return VersionControl.GetGameVersion(buildVersion) < smVersion;
  }

  public static bool IsAtLeastVersion(string buildVersion, VersionControl.GameVersion smVersion)
  {
    return VersionControl.GetGameVersion(buildVersion) >= smVersion;
  }

  public static VersionControl.GameVersion GetGameVersion(string versionToCheck)
  {
    System.Version version = new System.Version(versionToCheck);
    if (version.Major == 2 || versionToCheck == "0.1.8")
      return VersionControl.GameVersion.SM25;
    if (version.Major == 3 || versionToCheck == "0.1.9")
      return VersionControl.GameVersion.SM26;
    return version.Major == 4 || versionToCheck == "0.1.10" ? VersionControl.GameVersion.SM27 : VersionControl.GameVersion.None;
  }

  public enum GameVersion
  {
    None = -1, // 0xFFFFFFFF
    SM25 = 2,
    SM26 = 3,
    SM27 = 4,
    SM28 = 5,
    SM29 = 6,
    SM30 = 7,
  }
}
