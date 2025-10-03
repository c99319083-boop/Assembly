// Decompiled with JetBrains decompiler
// Type: ES2UserType_CreateClubKitData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CreateClubKitData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CreateClubKitData createClubKitData = (CreateClubKitData) obj;
    writer.writer.Write(createClubKitData.PrimColour);
    writer.writer.Write(createClubKitData.SecColour);
    writer.writer.Write(createClubKitData.Style);
    writer.writer.Write(createClubKitData.ShortsColour);
    writer.writer.Write(createClubKitData.SocksColour);
    writer.writer.Write(createClubKitData.IsPreOrder);
    writer.writer.Write(createClubKitData.CustomKitID);
  }

  public override object Read(ES2Reader reader)
  {
    CreateClubKitData c = new CreateClubKitData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CreateClubKitData createClubKitData = (CreateClubKitData) c;
    createClubKitData.PrimColour = reader.reader.ReadString();
    createClubKitData.SecColour = reader.reader.ReadString();
    createClubKitData.Style = reader.reader.ReadByte();
    createClubKitData.ShortsColour = reader.reader.ReadString();
    createClubKitData.SocksColour = reader.reader.ReadString();
    createClubKitData.IsPreOrder = reader.reader.ReadBoolean();
    createClubKitData.CustomKitID = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CreateClubKitData()
    : base(typeof (CreateClubKitData))
  {
  }
}
