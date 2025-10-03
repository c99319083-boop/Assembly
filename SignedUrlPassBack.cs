// Decompiled with JetBrains decompiler
// Type: SignedUrlPassBack
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;

#nullable disable
public class SignedUrlPassBack
{
  [JsonProperty("signedurl")]
  public string SignedURL { get; set; } = "";

  [JsonProperty("plainurl")]
  public string PlainURL { get; set; } = "";

  [JsonProperty("filename")]
  public string SignedName { get; set; } = "";
}
