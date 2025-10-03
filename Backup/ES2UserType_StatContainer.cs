// Decompiled with JetBrains decompiler
// Type: ES2UserType_StatContainer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_StatContainer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    StatContainer statContainer = (StatContainer) obj;
    writer.writer.Write(statContainer.ClubId);
    writer.Write<CompetitionStatsInfo>(statContainer.CompetitionStatsInfo);
    for (int index = 0; index < 35; ++index)
      writer.writer.Write(statContainer.Stats[index]);
  }

  public override object Read(ES2Reader reader)
  {
    StatContainer c = new StatContainer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    StatContainer statContainer = (StatContainer) c;
    statContainer.ClubId = reader.reader.ReadInt16();
    statContainer.CompetitionStatsInfo = reader.Read<CompetitionStatsInfo>();
    for (int index = 0; index < 35; ++index)
      statContainer.Stats[index] = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_StatContainer()
    : base(typeof (StatContainer))
  {
  }
}
