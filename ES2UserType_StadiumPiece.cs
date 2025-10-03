// Decompiled with JetBrains decompiler
// Type: ES2UserType_StadiumPiece
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_StadiumPiece : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    StadiumPiece stadiumPiece = (StadiumPiece) obj;
    writer.writer.Write((int) stadiumPiece.pieceLocation);
    writer.writer.Write(stadiumPiece.pieceLevel);
    writer.writer.Write(stadiumPiece.roofType);
    writer.writer.Write(stadiumPiece.isCorner);
    writer.writer.Write(stadiumPiece.underConstruction);
    writer.writer.Write(stadiumPiece.leftCap);
    writer.writer.Write(stadiumPiece.rightCap);
  }

  public override object Read(ES2Reader reader)
  {
    StadiumPiece c = new StadiumPiece();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    StadiumPiece stadiumPiece = (StadiumPiece) c;
    stadiumPiece.pieceLocation = (StadiumGenerator.StadiumPos) reader.reader.ReadInt32();
    stadiumPiece.pieceLevel = reader.reader.ReadInt32();
    stadiumPiece.roofType = reader.reader.ReadInt32();
    stadiumPiece.isCorner = reader.reader.ReadBoolean();
    stadiumPiece.underConstruction = reader.reader.ReadBoolean();
    stadiumPiece.leftCap = reader.reader.ReadBoolean();
    stadiumPiece.rightCap = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_StadiumPiece()
    : base(typeof (StadiumPiece))
  {
  }
}
