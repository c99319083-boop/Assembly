// Decompiled with JetBrains decompiler
// Type: ES2UserType_SaveMetadata
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_SaveMetadata : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    SaveMetadata saveMetadata = (SaveMetadata) obj;
    writer.writer.Write(saveMetadata.Version);
    writer.writer.Write(saveMetadata.Name);
    writer.writer.Write(saveMetadata.ClubBadge);
    writer.WriteDate(saveMetadata.GameDate);
    writer.WriteDate(saveMetadata.SaveDate);
    writer.writer.Write(saveMetadata.BuildVersion);
    writer.writer.Write(saveMetadata.SaveUID);
    writer.writer.Write(saveMetadata.Balance);
    writer.writer.Write(saveMetadata.LeaguePosition);
    writer.writer.Write(saveMetadata.ClubID);
    writer.writer.Write(saveMetadata.WikiId);
    writer.writer.Write(saveMetadata.PrimaryColour);
    writer.writer.Write(saveMetadata.DataPackID);
    writer.writer.Write(saveMetadata.CreateAClubSave);
  }

  public override object Read(ES2Reader reader)
  {
    SaveMetadata c = new SaveMetadata();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    SaveMetadata saveMetadata = (SaveMetadata) c;
    saveMetadata.Version = reader.reader.ReadInt32();
    saveMetadata.Name = reader.reader.ReadString();
    saveMetadata.ClubBadge = reader.reader.ReadString();
    saveMetadata.GameDate = reader.ReadDateTime();
    saveMetadata.SaveDate = reader.ReadDateTime();
    saveMetadata.BuildVersion = reader.reader.ReadString();
    saveMetadata.SaveUID = reader.reader.ReadString();
    saveMetadata.Balance = reader.reader.ReadInt32();
    saveMetadata.LeaguePosition = reader.reader.ReadInt16();
    saveMetadata.ClubID = reader.reader.ReadInt16();
    saveMetadata.WikiId = reader.reader.ReadInt16();
    saveMetadata.PrimaryColour = reader.reader.ReadString();
    saveMetadata.DataPackID = reader.reader.ReadInt32();
    saveMetadata.CreateAClubSave = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_SaveMetadata()
    : base(typeof (SaveMetadata))
  {
  }
}
