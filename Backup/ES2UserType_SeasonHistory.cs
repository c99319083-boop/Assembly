// Decompiled with JetBrains decompiler
// Type: ES2UserType_SeasonHistory
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_SeasonHistory : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    SeasonHistory seasonHistory = (SeasonHistory) obj;
    writer.writer.Write(seasonHistory.SeasonId);
    writer.writer.Write(seasonHistory.Wins);
    writer.writer.Write(seasonHistory.Loses);
    writer.writer.Write(seasonHistory.Draws);
    writer.writer.Write(seasonHistory.GamesPlayed);
    writer.writer.Write(seasonHistory.GamePoints);
    writer.writer.Write(seasonHistory.mediaQuestionsReceived);
    writer.writer.Write(seasonHistory.mediaQuestionsAnswered);
    writer.writer.Write(seasonHistory.WinPercentage);
    writer.writer.Write(seasonHistory.DrawPercentage);
    writer.writer.Write(seasonHistory.LosePercentage);
    writer.writer.Write(seasonHistory.TrophiesWon);
  }

  public override object Read(ES2Reader reader)
  {
    SeasonHistory c = new SeasonHistory();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    SeasonHistory seasonHistory = (SeasonHistory) c;
    seasonHistory.SeasonId = reader.reader.ReadString();
    seasonHistory.Wins = reader.reader.ReadByte();
    seasonHistory.Loses = reader.reader.ReadByte();
    seasonHistory.Draws = reader.reader.ReadByte();
    seasonHistory.GamesPlayed = reader.reader.ReadByte();
    seasonHistory.GamePoints = reader.reader.ReadDouble();
    seasonHistory.mediaQuestionsReceived = reader.reader.ReadByte();
    seasonHistory.mediaQuestionsAnswered = reader.reader.ReadByte();
    seasonHistory.WinPercentage = reader.reader.ReadSingle();
    seasonHistory.DrawPercentage = reader.reader.ReadSingle();
    seasonHistory.LosePercentage = reader.reader.ReadSingle();
    seasonHistory.TrophiesWon = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_SeasonHistory()
    : base(typeof (SeasonHistory))
  {
  }
}
