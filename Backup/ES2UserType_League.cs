// Decompiled with JetBrains decompiler
// Type: ES2UserType_League
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_League : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ChosenLeague chosenLeague = (ChosenLeague) obj;
    writer.Write<ClubRating>(chosenLeague.PredictedStandings);
    writer.writer.Write((short) chosenLeague.LeagueDataID);
    writer.Write<LeagueTableItem>(chosenLeague.LeagueTable.OverallLeagueTableList.LeagueTableItems);
    writer.Write<LeagueTableItem>(chosenLeague.LeagueTable.HomeLeagueTableList.LeagueTableItems);
    writer.Write<LeagueTableItem>(chosenLeague.LeagueTable.AwayLeagueTableList.LeagueTableItems);
    writer.Write<int, float>(chosenLeague.ManagerOfTheMonth.ManagerPerformance.ManagerScore);
    writer.writer.Write(chosenLeague.ManagerOfTheMonth.NumTeamsInLeague);
    writer.writer.Write(chosenLeague.ManagerOfTheMonth.NumMatchesPlayed);
    writer.Write<int, float>(chosenLeague.ManagerOfTheSeason.ManagerScore);
  }

  public override object Read(ES2Reader reader)
  {
    ChosenLeague c = new ChosenLeague();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ChosenLeague chosenLeague = (ChosenLeague) c;
    chosenLeague.PredictedStandings = reader.ReadList<ClubRating>();
    chosenLeague.LeagueDataID = (eLeagueDataId) reader.reader.ReadInt16();
    chosenLeague.LeagueTable.OverallLeagueTableList.LeagueTableItems = reader.ReadList<LeagueTableItem>();
    chosenLeague.LeagueTable.HomeLeagueTableList.LeagueTableItems = reader.ReadList<LeagueTableItem>();
    chosenLeague.LeagueTable.AwayLeagueTableList.LeagueTableItems = reader.ReadList<LeagueTableItem>();
    if (Save.SaveVersion < Save.SaveVersions.MOTM)
      return;
    chosenLeague.ManagerOfTheMonth.ManagerPerformance.ManagerScore = reader.ReadDictionary<int, float>();
    chosenLeague.ManagerOfTheMonth.NumTeamsInLeague = reader.reader.ReadInt32();
    chosenLeague.ManagerOfTheMonth.NumMatchesPlayed = reader.reader.ReadInt32();
    chosenLeague.ManagerOfTheSeason.ManagerScore = reader.ReadDictionary<int, float>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_League()
    : base(typeof (ChosenLeague))
  {
  }
}
