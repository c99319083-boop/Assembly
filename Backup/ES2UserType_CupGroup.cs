// Decompiled with JetBrains decompiler
// Type: ES2UserType_CupGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_CupGroup : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    CupGroup cupGroup = (CupGroup) obj;
    writer.writer.Write(cupGroup.NumClubs);
    writer.Write<short>(cupGroup.TeamIDs);
    writer.Write<byte>(cupGroup.ClubIndex);
    writer.Write<byte>(cupGroup.GamesPlayed);
    writer.Write<byte>(cupGroup.GamesWon);
    writer.Write<byte>(cupGroup.GamesDrawn);
    writer.Write<short>(cupGroup.GoalsFor);
    writer.Write<short>(cupGroup.GoalsAgainst);
    writer.Write<string>(cupGroup.Form);
    writer.Write<Turn>(cupGroup.Turns);
    writer.writer.Write(cupGroup.GroupNumber);
    writer.writer.Write(cupGroup.Finished);
  }

  public override object Read(ES2Reader reader)
  {
    CupGroup c = new CupGroup();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    CupGroup cupGroup = (CupGroup) c;
    cupGroup.NumClubs = reader.reader.ReadInt32();
    cupGroup.TeamIDs = reader.ReadList<short>();
    cupGroup.ClubIndex = reader.ReadList<byte>();
    cupGroup.GamesPlayed = reader.ReadList<byte>();
    cupGroup.GamesWon = reader.ReadList<byte>();
    cupGroup.GamesDrawn = reader.ReadList<byte>();
    cupGroup.GoalsFor = reader.ReadList<short>();
    cupGroup.GoalsAgainst = reader.ReadList<short>();
    cupGroup.Form = reader.ReadList<string>();
    cupGroup.Turns = reader.ReadList<Turn>();
    cupGroup.GroupNumber = reader.reader.ReadInt32();
    cupGroup.Finished = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_CupGroup()
    : base(typeof (CupGroup))
  {
  }
}
