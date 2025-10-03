// Decompiled with JetBrains decompiler
// Type: ES2UserType_MLSPlayoffs
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_MLSPlayoffs : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    MLSPlayoffs mlsPlayoffs = (MLSPlayoffs) obj;
    writer.Write<int>(mlsPlayoffs.clubsInPlayoffsList);
    writer.Write<byte, TurnListWrapper>(mlsPlayoffs.RoundTurnsDictionary);
    writer.Write<short, short>(mlsPlayoffs.Honours);
    writer.writer.Write(mlsPlayoffs.CurrentRound);
    writer.writer.Write(mlsPlayoffs.CurrentTurnIx);
    writer.writer.Write(mlsPlayoffs.isMLSPlayoffsActive);
    writer.writer.Write(mlsPlayoffs.isMLSPlayoffsFinished);
    writer.WriteDate(mlsPlayoffs.MLSPlayoffsStartDate);
    writer.WriteDate(mlsPlayoffs.MLSPlayoffsEndDate);
  }

  public override object Read(ES2Reader reader)
  {
    MLSPlayoffs c = new MLSPlayoffs();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    MLSPlayoffs mlsPlayoffs = (MLSPlayoffs) c;
    mlsPlayoffs.clubsInPlayoffsList = reader.ReadList<int>();
    mlsPlayoffs.RoundTurnsDictionary = reader.ReadDictionary<byte, TurnListWrapper>();
    mlsPlayoffs.Honours = reader.ReadDictionary<short, short>();
    mlsPlayoffs.CurrentRound = reader.reader.ReadByte();
    mlsPlayoffs.CurrentTurnIx = reader.reader.ReadByte();
    mlsPlayoffs.isMLSPlayoffsActive = reader.reader.ReadBoolean();
    mlsPlayoffs.isMLSPlayoffsFinished = reader.reader.ReadBoolean();
    mlsPlayoffs.MLSPlayoffsStartDate = reader.ReadDateTime();
    mlsPlayoffs.MLSPlayoffsEndDate = reader.ReadDateTime();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_MLSPlayoffs()
    : base(typeof (MLSPlayoffs))
  {
  }
}
