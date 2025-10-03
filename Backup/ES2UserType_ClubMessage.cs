// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubMessage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubMessage : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ClubMessage clubMessage = (ClubMessage) obj;
    writer.writer.Write(clubMessage.ClubId);
    writer.writer.Write(clubMessage.ClubId2);
    writer.writer.Write((int) clubMessage.CompetitionID);
    writer.writer.Write((short) clubMessage.LeagueID);
    writer.writer.Write(clubMessage.SeasonID);
    writer.writer.Write((int) clubMessage.AwardType);
    writer.writer.Write((int) clubMessage.CompetitionType);
  }

  public override object Read(ES2Reader reader)
  {
    ClubMessage c = new ClubMessage();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ClubMessage clubMessage = (ClubMessage) c;
    clubMessage.ClubId = reader.reader.ReadInt16();
    clubMessage.ClubId2 = reader.reader.ReadInt16();
    clubMessage.CompetitionID = (CompetitionID) reader.reader.ReadInt32();
    clubMessage.LeagueID = (eLeagueDataId) reader.reader.ReadInt16();
    clubMessage.SeasonID = reader.reader.ReadString();
    clubMessage.AwardType = (AwardType) reader.reader.ReadInt32();
    if (Save.SaveVersion < Save.SaveVersions.WorldNewsContinentalImages)
      return;
    clubMessage.CompetitionType = (eCompetitionType) reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubMessage()
    : base(typeof (ClubMessage))
  {
  }
}
