// Decompiled with JetBrains decompiler
// Type: PurpleParseStringConverter
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System;

#nullable disable
internal class PurpleParseStringConverter : JsonConverter
{
  public static readonly PurpleParseStringConverter Singleton = new PurpleParseStringConverter();

  public override bool CanConvert(System.Type t) => t == typeof (long) || t == typeof (long?);

  public override object ReadJson(
    JsonReader reader,
    System.Type t,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.Null)
      return (object) null;
    long result;
    if (long.TryParse(serializer.Deserialize<string>(reader), out result))
      return (object) result;
    throw new Exception("Cannot unmarshal type long");
  }

  public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
  {
    if (untypedValue == null)
    {
      serializer.Serialize(writer, (object) null);
    }
    else
    {
      long num = (long) untypedValue;
      serializer.Serialize(writer, (object) num.ToString());
    }
  }
}
