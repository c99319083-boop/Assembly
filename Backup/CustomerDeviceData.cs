// Decompiled with JetBrains decompiler
// Type: CustomerDeviceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Globalization;
using UnityEngine;

#nullable disable
public class CustomerDeviceData
{
  [JsonProperty("Platform")]
  public string Platform { get; set; } = Application.platform.ToString();

  [JsonProperty("Language")]
  public string Language { get; set; } = Application.systemLanguage.ToString();

  [JsonProperty("CountryCode")]
  public string CountryCode { get; set; }

  [JsonProperty("AppVersion")]
  public string AppVersion { get; set; } = Application.version;

  [JsonProperty("DeviceName")]
  public string DeviceName { get; set; } = SystemInfo.deviceModel;

  [JsonProperty("DeviceOS")]
  public string DeviceOS { get; set; } = SystemInfo.operatingSystem;

  public void PopulateData()
  {
    this.AppVersion = Application.version;
    this.CountryCode = this.GetCountryCode();
    this.DeviceName = SystemInfo.deviceModel;
    this.Language = Application.systemLanguage.ToString();
    this.Platform = Application.platform.ToString();
    this.DeviceOS = SystemInfo.operatingSystem;
  }

  private string GetCountryCode()
  {
    string countryCode = "";
    if (Application.platform != RuntimePlatform.Android)
      countryCode = RegionInfo.CurrentRegion.ToString();
    return countryCode;
  }
}
