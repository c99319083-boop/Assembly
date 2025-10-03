// Decompiled with JetBrains decompiler
// Type: ES2UserType_ClubConfidence
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ClubConfidence : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ClubConfidence clubConfidence = (ClubConfidence) obj;
    writer.writer.Write(clubConfidence.BoardConfidence);
    writer.writer.Write(clubConfidence.FanConfidence);
    writer.writer.Write(clubConfidence.CurrentFormPoints);
    writer.writer.Write(clubConfidence.ManagerRating);
    writer.Write<ClubConfidence.ConfidenceHighlight>(clubConfidence.BoardHighlights);
    writer.Write<ClubConfidence.ConfidenceHighlight>(clubConfidence.FanHighlights);
    writer.WriteDate(clubConfidence.BoardConfidenceMonth);
    writer.Write<DebugConfidenceData>(clubConfidence.DebugConfidenceData);
  }

  public override object Read(ES2Reader reader)
  {
    ClubConfidence c = new ClubConfidence();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ClubConfidence clubConfidence = (ClubConfidence) c;
    clubConfidence.BoardConfidence = reader.reader.ReadInt32();
    clubConfidence.FanConfidence = reader.reader.ReadInt32();
    clubConfidence.CurrentFormPoints = reader.reader.ReadInt32();
    clubConfidence.ManagerRating = reader.reader.ReadInt32();
    clubConfidence.BoardHighlights = reader.ReadList<ClubConfidence.ConfidenceHighlight>();
    clubConfidence.FanHighlights = reader.ReadList<ClubConfidence.ConfidenceHighlight>();
    clubConfidence.BoardConfidenceMonth = reader.ReadDateTime();
    clubConfidence.DebugConfidenceData = reader.ReadList<DebugConfidenceData>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ClubConfidence()
    : base(typeof (ClubConfidence))
  {
  }
}
