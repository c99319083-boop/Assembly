// Decompiled with JetBrains decompiler
// Type: ES2UserType_SeasonLog
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_SeasonLog : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    SeasonLog seasonLog = (SeasonLog) obj;
    writer.Write<short>(seasonLog.CupWinnersClubIds);
    writer.Write<PromotionLog>(seasonLog.Leagues);
    writer.Write<int, int>(seasonLog.MatchBan);
    writer.writer.Write(seasonLog.SeasonID);
    writer.Write<int, short>(seasonLog.CupRunnersUpClubIds);
  }

  public override object Read(ES2Reader reader)
  {
    SeasonLog c = new SeasonLog();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    SeasonLog seasonLog = (SeasonLog) c;
    seasonLog.CupWinnersClubIds = reader.ReadList<short>();
    seasonLog.Leagues = reader.ReadList<PromotionLog>();
    seasonLog.MatchBan = reader.ReadDictionary<int, int>();
    seasonLog.SeasonID = reader.reader.ReadString();
    seasonLog.CupRunnersUpClubIds = reader.ReadDictionary<int, short>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_SeasonLog()
    : base(typeof (SeasonLog))
  {
  }
}
