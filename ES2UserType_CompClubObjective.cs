// Decompiled with JetBrains decompiler
// Type: ES2UserType_CompClubObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CompClubObjective : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CompClubObjective compClubObjective = (CompClubObjective) obj;
    writer.writer.Write((int) compClubObjective.CompID);
    writer.writer.Write(compClubObjective.ValueRequired);
    writer.writer.Write(compClubObjective.ID);
    writer.writer.Write(compClubObjective.Name);
    writer.writer.Write((int) compClubObjective.ObjType);
    writer.writer.Write((int) compClubObjective.Length);
    writer.writer.Write((int) compClubObjective.SubType);
    writer.writer.Write(compClubObjective.StartSeasonID);
    writer.writer.Write(compClubObjective.EndSeasonID);
    writer.writer.Write(compClubObjective.Completed);
    writer.writer.Write(compClubObjective.Failed);
    writer.writer.Write(compClubObjective.Claimed);
  }

  public override object Read(ES2Reader reader)
  {
    CompClubObjective c = new CompClubObjective();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CompClubObjective compClubObjective = (CompClubObjective) c;
    compClubObjective.CompID = (CompetitionID) reader.reader.ReadInt32();
    compClubObjective.ValueRequired = reader.reader.ReadInt32();
    compClubObjective.ID = reader.reader.ReadInt32();
    compClubObjective.Name = reader.reader.ReadString();
    compClubObjective.ObjType = (ClubObjectiveType) reader.reader.ReadInt32();
    compClubObjective.Length = (ClubObjectiveLength) reader.reader.ReadInt32();
    compClubObjective.SubType = (ClubObjectiveSubType) reader.reader.ReadInt32();
    compClubObjective.StartSeasonID = reader.reader.ReadInt32();
    compClubObjective.EndSeasonID = reader.reader.ReadInt32();
    compClubObjective.Completed = reader.reader.ReadBoolean();
    compClubObjective.Failed = reader.reader.ReadBoolean();
    if (Save.SaveVersion < Save.SaveVersions.ObjectivesClaiming)
      return;
    compClubObjective.Claimed = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CompClubObjective()
    : base(typeof (CompClubObjective))
  {
  }
}
