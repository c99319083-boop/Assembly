// Decompiled with JetBrains decompiler
// Type: ES2UserType_CreateClubBadgeData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CreateClubBadgeData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CreateClubBadgeData createClubBadgeData = (CreateClubBadgeData) obj;
    writer.writer.Write(createClubBadgeData.BadgeStyle);
    writer.writer.Write(createClubBadgeData.BadgePrimCol);
    writer.writer.Write(createClubBadgeData.BadgeSecCol);
    writer.writer.Write(createClubBadgeData.Motif);
    writer.writer.Write(createClubBadgeData.MotifCol);
    writer.writer.Write(createClubBadgeData.TeamNameCol);
    writer.writer.Write(createClubBadgeData.IsPreorder);
    writer.writer.Write(createClubBadgeData.TeamName);
  }

  public override object Read(ES2Reader reader)
  {
    CreateClubBadgeData c = new CreateClubBadgeData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CreateClubBadgeData createClubBadgeData = (CreateClubBadgeData) c;
    createClubBadgeData.BadgeStyle = reader.reader.ReadByte();
    createClubBadgeData.BadgePrimCol = reader.reader.ReadString();
    createClubBadgeData.BadgeSecCol = reader.reader.ReadString();
    createClubBadgeData.Motif = reader.reader.ReadByte();
    createClubBadgeData.MotifCol = reader.reader.ReadString();
    createClubBadgeData.TeamNameCol = reader.reader.ReadString();
    createClubBadgeData.IsPreorder = reader.reader.ReadBoolean();
    createClubBadgeData.TeamName = reader.reader.ReadString();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CreateClubBadgeData()
    : base(typeof (CreateClubBadgeData))
  {
  }
}
