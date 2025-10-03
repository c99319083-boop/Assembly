// Decompiled with JetBrains decompiler
// Type: ES2UserType_RatingBanding
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_RatingBanding : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    RatingBanding ratingBanding = (RatingBanding) obj;
    writer.writer.Write(ratingBanding.numKeepers);
    writer.writer.Write(ratingBanding.numDefenders);
    writer.writer.Write(ratingBanding.numMidfielders);
    writer.writer.Write(ratingBanding.numForwards);
    writer.writer.Write(ratingBanding.averageAge);
  }

  public override object Read(ES2Reader reader)
  {
    RatingBanding c = new RatingBanding();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    RatingBanding ratingBanding = (RatingBanding) c;
    ratingBanding.numKeepers = reader.reader.ReadByte();
    ratingBanding.numDefenders = reader.reader.ReadByte();
    ratingBanding.numMidfielders = reader.reader.ReadByte();
    ratingBanding.numForwards = reader.reader.ReadByte();
    ratingBanding.averageAge = reader.reader.ReadInt16();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_RatingBanding()
    : base(typeof (RatingBanding))
  {
  }
}
