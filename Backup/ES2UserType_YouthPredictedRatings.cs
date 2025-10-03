// Decompiled with JetBrains decompiler
// Type: ES2UserType_YouthPredictedRatings
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_YouthPredictedRatings : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PredictedPotential predictedPotential = (PredictedPotential) obj;
    writer.writer.Write(predictedPotential.Lower);
    writer.writer.Write(predictedPotential.Upper);
  }

  public override object Read(ES2Reader reader)
  {
    PredictedPotential c = new PredictedPotential();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PredictedPotential predictedPotential = (PredictedPotential) c;
    predictedPotential.Lower = reader.reader.ReadInt32();
    predictedPotential.Upper = reader.reader.ReadInt32();
    if (Save.saveVersion >= 8)
      return;
    reader.reader.ReadInt32();
    reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_YouthPredictedRatings()
    : base(typeof (PredictedPotential))
  {
  }
}
