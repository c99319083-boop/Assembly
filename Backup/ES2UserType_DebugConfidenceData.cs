// Decompiled with JetBrains decompiler
// Type: ES2UserType_DebugConfidenceData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_DebugConfidenceData : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    DebugConfidenceData debugConfidenceData = (DebugConfidenceData) obj;
    writer.writer.Write(debugConfidenceData.Result);
    writer.writer.Write(debugConfidenceData.PointsAwarded);
    writer.writer.Write(debugConfidenceData.UserClubId);
    writer.writer.Write(debugConfidenceData.OppClubId);
    writer.writer.Write(debugConfidenceData.UserClubRating);
    writer.writer.Write(debugConfidenceData.OppClubRating);
  }

  public override object Read(ES2Reader reader)
  {
    DebugConfidenceData c = new DebugConfidenceData();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    DebugConfidenceData debugConfidenceData = (DebugConfidenceData) c;
    debugConfidenceData.Result = reader.reader.ReadString();
    debugConfidenceData.PointsAwarded = reader.reader.ReadInt32();
    debugConfidenceData.UserClubId = reader.reader.ReadInt32();
    debugConfidenceData.OppClubId = reader.reader.ReadInt32();
    debugConfidenceData.UserClubRating = reader.reader.ReadInt32();
    debugConfidenceData.OppClubRating = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_DebugConfidenceData()
    : base(typeof (DebugConfidenceData))
  {
  }
}
