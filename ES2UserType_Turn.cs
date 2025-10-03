// Decompiled with JetBrains decompiler
// Type: ES2UserType_Turn
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Turn : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Turn turn = (Turn) obj;
    writer.WriteDate(turn.Date);
    writer.Write<Fixture>(turn.Fixture);
    writer.writer.Write(turn.RoundName);
  }

  public override object Read(ES2Reader reader)
  {
    Turn c = new Turn();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Turn turn = (Turn) c;
    turn.Date = reader.ReadDateTime();
    turn.Fixture = reader.ReadList<Fixture>();
    turn.RoundName = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Turn()
    : base(typeof (Turn))
  {
  }
}
