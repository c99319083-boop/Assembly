// Decompiled with JetBrains decompiler
// Type: SpecialEditionStatus
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SpecialEditionStatus
{
  [JsonProperty("IsEnhancedEditionUser")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool IsEnhancedEditionUser { get; set; }

  [JsonProperty("IsUltimateEditionUser")]
  [JsonConverter(typeof (FluffyParseStringConverter))]
  public bool IsUltimateEditionUser { get; set; }
}
