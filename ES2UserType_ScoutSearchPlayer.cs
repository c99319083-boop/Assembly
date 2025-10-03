// Decompiled with JetBrains decompiler
// Type: ES2UserType_ScoutSearchPlayer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_ScoutSearchPlayer : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ScoutSearchPlayer scoutSearchPlayer = (ScoutSearchPlayer) obj;
    writer.writer.Write(scoutSearchPlayer.playerid);
    writer.writer.Write(scoutSearchPlayer.recommendation);
    writer.writer.Write(scoutSearchPlayer.recommendationAttributes);
    writer.writer.Write(scoutSearchPlayer.prediction);
    writer.writer.Write(scoutSearchPlayer.currentAbilityCoachReport);
    writer.writer.Write(scoutSearchPlayer.predictedAbilityCoachReport);
    writer.writer.Write(scoutSearchPlayer.rating);
    writer.writer.Write(scoutSearchPlayer.deleted);
    writer.writer.Write(scoutSearchPlayer.predictedPotential.Lower);
    writer.writer.Write(scoutSearchPlayer.predictedPotential.Upper);
    writer.writer.Write(scoutSearchPlayer.lowerRating);
    writer.writer.Write(scoutSearchPlayer.higherRating);
  }

  public override object Read(ES2Reader reader)
  {
    ScoutSearchPlayer c = new ScoutSearchPlayer();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ScoutSearchPlayer scoutSearchPlayer = (ScoutSearchPlayer) c;
    scoutSearchPlayer.playerid = reader.reader.ReadInt32();
    scoutSearchPlayer.recommendation = reader.reader.ReadInt32();
    scoutSearchPlayer.recommendationAttributes = reader.reader.ReadBoolean();
    scoutSearchPlayer.prediction = reader.reader.ReadInt32();
    scoutSearchPlayer.currentAbilityCoachReport = reader.reader.ReadInt32();
    scoutSearchPlayer.predictedAbilityCoachReport = reader.reader.ReadInt32();
    scoutSearchPlayer.rating = reader.reader.ReadInt32();
    scoutSearchPlayer.deleted = reader.reader.ReadBoolean();
    scoutSearchPlayer.predictedPotential.Lower = reader.reader.ReadInt32();
    scoutSearchPlayer.predictedPotential.Upper = reader.reader.ReadInt32();
    scoutSearchPlayer.lowerRating = reader.reader.ReadInt32();
    scoutSearchPlayer.higherRating = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ScoutSearchPlayer()
    : base(typeof (ScoutSearchPlayer))
  {
  }
}
