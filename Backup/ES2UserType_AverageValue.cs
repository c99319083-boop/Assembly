// Decompiled with JetBrains decompiler
// Type: ES2UserType_AverageValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_AverageValue : ES2Type
{
  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public override void Write(object obj, ES2Writer writer)
  {
    AverageValue averageValue = (AverageValue) obj;
    writer.writer.Write(averageValue.Total);
    writer.writer.Write(averageValue.Counter);
  }

  public override object Read(ES2Reader reader)
  {
    AverageValue c = new AverageValue();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    AverageValue averageValue = (AverageValue) c;
    averageValue.Total = reader.reader.ReadSingle();
    averageValue.Counter = reader.reader.ReadInt32();
  }

  public ES2UserType_AverageValue()
    : base(typeof (AverageValue))
  {
  }
}
