// Decompiled with JetBrains decompiler
// Type: PresetFromJSON
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class PresetFromJSON
{
  [JsonProperty("Width")]
  public byte Width { get; set; }

  [JsonProperty("Mentality")]
  public byte Mentality { get; set; }

  [JsonProperty("Tempo")]
  public byte Tempo { get; set; }

  [JsonProperty("Creativity")]
  public byte Creativity { get; set; }

  [JsonProperty("Passing")]
  public byte Passing { get; set; }

  [JsonProperty("AttackStyle")]
  public byte AttackStyle { get; set; }

  [JsonProperty("Forwards")]
  public byte Forwards { get; set; }

  [JsonProperty("Wingers")]
  public byte Wingers { get; set; }

  [JsonProperty("Pressing")]
  public byte Pressing { get; set; }

  [JsonProperty("Tackling")]
  public byte Tackling { get; set; }

  [JsonProperty("Backline")]
  public byte Backline { get; set; }

  [JsonProperty("TranslationKey")]
  public string TranslationKey { get; set; }
}
