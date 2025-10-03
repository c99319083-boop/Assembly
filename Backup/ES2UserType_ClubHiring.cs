// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubHiring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubHiring : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ClubHiring clubHiring = (ClubHiring) obj;
    writer.writer.Write(clubHiring.ClubId);
    writer.writer.Write(clubHiring.ManagerCandidates.Count);
    foreach (int managerCandidate in clubHiring.ManagerCandidates)
      writer.writer.Write(managerCandidate);
    writer.WriteDate(clubHiring.StartDate);
    writer.WriteDate(clubHiring.LastSearch);
    writer.writer.Write(clubHiring.HasMediaMessage);
  }

  public override object Read(ES2Reader reader)
  {
    ClubHiring c = new ClubHiring();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ClubHiring clubHiring = (ClubHiring) c;
    clubHiring.ClubId = reader.reader.ReadInt16();
    int num = reader.reader.ReadInt32();
    clubHiring.ManagerCandidates.Capacity = num;
    for (int index = 0; index < num; ++index)
      clubHiring.ManagerCandidates.Add(reader.reader.ReadInt32());
    clubHiring.StartDate = reader.ReadDateTime();
    clubHiring.LastSearch = reader.ReadDateTime();
    clubHiring.HasMediaMessage = reader.reader.ReadBoolean();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubHiring()
    : base(typeof (ClubHiring))
  {
  }
}
