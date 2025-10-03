// Decompiled with JetBrains decompiler
// Type: ES2UserType_TrainingManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_TrainingManager : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    TrainingManager trainingManager = (TrainingManager) obj;
    writer.Write<int, TrainingPlayer>(trainingManager.TrainingPlayer);
    writer.Write<Training.TrainingSession>(trainingManager.Sessions);
    writer.WriteDate(trainingManager.LastSessionDate);
    writer.writer.Write(trainingManager.SessionCount);
    writer.Write<TrainingReportSummary>(trainingManager.LastReportSummary);
    writer.Write<TrainingPlayerChanges>(trainingManager.PlayerChanges);
    writer.Write<int, DateTime>(trainingManager.ImprovedPlayers);
    writer.writer.Write(trainingManager.TrainingCreditCost);
    writer.writer.Write(trainingManager.UsedRewardAd);
    writer.Write<Training.TrainingSession>(trainingManager.ManagerTraitSession);
    writer.Write<LoanReport>(trainingManager.LoanReports);
  }

  public override object Read(ES2Reader reader)
  {
    TrainingManager c = new TrainingManager();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    TrainingManager trainingManager = (TrainingManager) c;
    trainingManager.TrainingPlayer = reader.ReadDictionary<int, TrainingPlayer>();
    trainingManager.Sessions = reader.ReadList<Training.TrainingSession>();
    trainingManager.LastSessionDate = reader.ReadDateTime();
    trainingManager.SessionCount = reader.reader.ReadInt32();
    trainingManager.LastReportSummary = reader.Read<TrainingReportSummary>();
    trainingManager.PlayerChanges = reader.ReadList<TrainingPlayerChanges>();
    trainingManager.ImprovedPlayers = reader.ReadDictionary<int, DateTime>();
    trainingManager.TrainingCreditCost = reader.reader.ReadInt32();
    trainingManager.UsedRewardAd = reader.reader.ReadBoolean();
    trainingManager.ManagerTraitSession = (Training.TrainingSession) reader.reader.ReadInt32();
    trainingManager.LoanReports = reader.ReadList<LoanReport>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_TrainingManager()
    : base(typeof (TrainingManager))
  {
  }
}
