// Decompiled with JetBrains decompiler
// Type: SettingsContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SettingsContainer
{
  [JsonProperty("RateAppMode")]
  public string RateAppMode { get; set; } = "AlwaysAppStore";

  [JsonProperty("RateAppModeNew")]
  public string RateAppModeNew { get; set; } = "AlwaysAppStore";

  [JsonProperty("MaintenanceMode")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool MaintenanceMode { get; set; }

  [JsonProperty("ScheduledMaintenanceDate")]
  public long ScheduledMaintenanceDate { get; set; }

  [JsonProperty("Logo")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool Logo { get; set; }

  [JsonProperty("ReleaseDate")]
  public long ReleaseDate { get; set; }
}
