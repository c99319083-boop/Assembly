// Decompiled with JetBrains decompiler
// Type: ES2UserType_RefusedBid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_RefusedBid : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    RefusedBid refusedBid = (RefusedBid) obj;
    writer.writer.Write(refusedBid.PlayerId);
    writer.writer.Write(refusedBid.Amount);
    writer.WriteDate(refusedBid.date);
  }

  public override object Read(ES2Reader reader)
  {
    RefusedBid c = new RefusedBid();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    RefusedBid refusedBid = (RefusedBid) c;
    refusedBid.PlayerId = reader.reader.ReadInt32();
    refusedBid.Amount = reader.reader.ReadInt32();
    refusedBid.date = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_RefusedBid()
    : base(typeof (RefusedBid))
  {
  }
}
