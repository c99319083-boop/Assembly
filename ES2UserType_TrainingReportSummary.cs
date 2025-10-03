// Decompiled with JetBrains decompiler
// Type: ES2UserType_TrainingReportSummary
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TrainingReportSummary : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TrainingReportSummary trainingReportSummary = (TrainingReportSummary) obj;
    writer.writer.Write(trainingReportSummary.ImprovedPlayersAmount);
    writer.writer.Write(trainingReportSummary.PlayersAtPeakAmount);
    writer.writer.Write(trainingReportSummary.PlayersPastPeakAmount);
    writer.writer.Write(trainingReportSummary.InjuredPlayers);
    writer.writer.Write(trainingReportSummary.FitnessIncrease);
  }

  public override object Read(ES2Reader reader)
  {
    TrainingReportSummary c = new TrainingReportSummary();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TrainingReportSummary trainingReportSummary = (TrainingReportSummary) c;
    trainingReportSummary.ImprovedPlayersAmount = reader.reader.ReadInt32();
    trainingReportSummary.PlayersAtPeakAmount = reader.reader.ReadInt32();
    trainingReportSummary.PlayersPastPeakAmount = reader.reader.ReadInt32();
    trainingReportSummary.InjuredPlayers = reader.reader.ReadInt32();
    trainingReportSummary.FitnessIncrease = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TrainingReportSummary()
    : base(typeof (TrainingReportSummary))
  {
  }
}
