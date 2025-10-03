// Decompiled with JetBrains decompiler
// Type: ES2UserType_PreSeasonCompetition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_PreSeasonCompetition : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    PreSeasonCompetition seasonCompetition = (PreSeasonCompetition) obj;
    writer.Write<short, int>(seasonCompetition.tournamentLeagueTable);
    writer.Write<short>(seasonCompetition.tournamentTeamsList);
    writer.WriteDate(seasonCompetition.startDateTime);
    writer.WriteDate(seasonCompetition.finalMatchDateTime);
    writer.writer.Write(seasonCompetition.isPlayingFinalMatch);
    writer.writer.Write(seasonCompetition.rewardMoneyPrize);
    writer.writer.Write((int) seasonCompetition.hostCountryId);
    writer.writer.Write(seasonCompetition.hostTeamStadium);
    writer.writer.Write(seasonCompetition.tournamentMatchCounter);
    writer.writer.Write(seasonCompetition.competitionName);
    writer.Write<Fixture>(seasonCompetition.tournamentFixtures);
    writer.writer.Write(seasonCompetition.isTournamentActive);
    writer.Write<PreSeasonCompFactory.PreSeasonCompType>(seasonCompetition.competitionType);
    writer.writer.Write(seasonCompetition.sponsorID);
  }

  public override object Read(ES2Reader reader)
  {
    PreSeasonCompetition c = new PreSeasonCompetition();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    PreSeasonCompetition seasonCompetition = (PreSeasonCompetition) c;
    seasonCompetition.tournamentLeagueTable = reader.ReadDictionary<short, int>();
    seasonCompetition.tournamentTeamsList = reader.ReadList<short>();
    seasonCompetition.startDateTime = reader.ReadDateTime();
    seasonCompetition.finalMatchDateTime = reader.ReadDateTime();
    seasonCompetition.isPlayingFinalMatch = reader.reader.ReadBoolean();
    seasonCompetition.rewardMoneyPrize = reader.reader.ReadDouble();
    seasonCompetition.hostCountryId = (CountryAssociationID) reader.reader.ReadInt32();
    seasonCompetition.hostTeamStadium = reader.reader.ReadInt32();
    seasonCompetition.tournamentMatchCounter = reader.reader.ReadInt32();
    seasonCompetition.competitionName = reader.reader.ReadString();
    seasonCompetition.tournamentFixtures = reader.ReadList<Fixture>();
    seasonCompetition.isTournamentActive = reader.reader.ReadBoolean();
    seasonCompetition.competitionType = reader.Read<PreSeasonCompFactory.PreSeasonCompType>();
    seasonCompetition.sponsorID = reader.reader.ReadInt32();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_PreSeasonCompetition()
    : base(typeof (PreSeasonCompetition))
  {
  }
}
