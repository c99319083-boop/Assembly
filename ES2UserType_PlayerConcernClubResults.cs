// Decompiled with JetBrains decompiler
// Type: ES2UserType_PlayerConcernClubResults
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PlayerConcernClubResults : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PlayerConcernClubResults concernClubResults = (PlayerConcernClubResults) obj;
    writer.writer.Write(concernClubResults.Concern);
    writer.WriteDate(concernClubResults.LastLevelChange);
  }

  public override object Read(ES2Reader reader)
  {
    PlayerConcernClubResults c = new PlayerConcernClubResults();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PlayerConcernClubResults concernClubResults = (PlayerConcernClubResults) c;
    concernClubResults.Concern = reader.reader.ReadSByte();
    concernClubResults.LastLevelChange = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PlayerConcernClubResults()
    : base(typeof (PlayerConcernClubResults))
  {
  }
}
