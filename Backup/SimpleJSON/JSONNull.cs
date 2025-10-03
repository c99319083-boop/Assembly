// Decompiled with JetBrains decompiler
// Type: SimpleJSON.JSONNull
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.IO;
using System.Text;

#nullable disable
namespace SimpleJSON;

public class JSONNull : JSONNode
{
  private static JSONNull m_StaticInstance = new JSONNull();
  public static bool reuseSameInstance = true;

  public static JSONNull CreateOrGet()
  {
    return JSONNull.reuseSameInstance ? JSONNull.m_StaticInstance : new JSONNull();
  }

  private JSONNull()
  {
  }

  public override JSONNodeType Tag => JSONNodeType.NullValue;

  public override bool IsNull => true;

  public override JSONNode.Enumerator GetEnumerator() => new JSONNode.Enumerator();

  public override string Value
  {
    get => "null";
    set
    {
    }
  }

  public override bool AsBool
  {
    get => false;
    set
    {
    }
  }

  public override bool Equals(object obj) => this == obj || obj is JSONNull;

  public override int GetHashCode() => 0;

  internal override void WriteToStringBuilder(
    StringBuilder aSB,
    int aIndent,
    int aIndentInc,
    JSONTextMode aMode)
  {
    aSB.Append("null");
  }

  public override void SerializeBinary(BinaryWriter aWriter) => aWriter.Write((byte) 5);
}
