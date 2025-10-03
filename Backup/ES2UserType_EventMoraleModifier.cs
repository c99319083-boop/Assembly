// Decompiled with JetBrains decompiler
// Type: ES2UserType_EventMoraleModifier
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_EventMoraleModifier : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    EventMoraleModifier eventMoraleModifier = (EventMoraleModifier) obj;
    writer.writer.Write((int) eventMoraleModifier.EventID);
    writer.writer.Write(eventMoraleModifier.MoraleText);
    writer.writer.Write(eventMoraleModifier.MoraleModifier);
    writer.WriteDate(eventMoraleModifier.ExpiryDate);
  }

  public override object Read(ES2Reader reader)
  {
    EventMoraleModifier c = new EventMoraleModifier();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    EventMoraleModifier eventMoraleModifier = (EventMoraleModifier) c;
    eventMoraleModifier.EventID = (EventMoraleModifier.MoraleModifierID) reader.reader.ReadInt32();
    eventMoraleModifier.MoraleText = reader.reader.ReadString();
    eventMoraleModifier.MoraleModifier = reader.reader.ReadInt32();
    eventMoraleModifier.ExpiryDate = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_EventMoraleModifier()
    : base(typeof (EventMoraleModifier))
  {
  }
}
