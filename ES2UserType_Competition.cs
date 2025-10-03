// Decompiled with JetBrains decompiler
// Type: ES2UserType_Competition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;

#nullable disable
public class ES2UserType_Competition : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    Competition competition = (Competition) obj;
    writer.writer.Write((int) competition.Stage);
    writer.writer.Write(competition.UseDatapackData);
    writer.writer.Write(competition.SeasonID);
    writer.writer.Write((int) competition.ID);
    writer.writer.Write(competition.Name);
    writer.writer.Write(competition.PackName);
    writer.Write<Continent>(competition.Continents);
    writer.writer.Write(competition.NumClubs);
    writer.Write<short>(competition.ClubIDs);
    writer.Write<int>(competition.StadiumIDs);
    writer.writer.Write(competition.StartMonth);
    writer.Write<ContinentalCompAssocInfo>(competition.Associations);
    writer.Write<CupGroup>(competition.Groups);
    writer.writer.Write(competition.NumGroups);
    writer.Write<Cup>(competition.Cup);
    writer.Write<int, int>(competition.MatchBan);
    writer.Write<PlayerSuspensions>(competition.Suspensions);
    if (competition.LogoFilename == null)
      writer.Write<string>("NULL");
    else
      writer.Write<string>(competition.LogoFilename);
    writer.writer.Write(competition.CurrentCupTurnID);
    writer.Write<Cup>(competition.Qualifiers);
    writer.writer.Write((int) competition.WinnerQualifyStatus);
    writer.writer.Write(competition.CurrentQualifierTurnID);
    writer.Write<short>(competition.PlayoffAutoQualifyClubIDs);
    writer.Write<short>(competition.QualifierFirstRoundDropdownClubs);
    writer.Write<short>(competition.QualifierSecondRoundDropdownClubs);
    writer.Write<short, short>(competition.Honours);
    writer.Write<ContinentalRound>(competition.QualifiersConfig);
    writer.Write<ContinentalRound>(competition.GroupStageConfig);
    writer.Write<ContinentalRound>(competition.LeaguePhaseConfig);
    writer.Write<ContinentalRound>(competition.KnockoutConfig);
    writer.writer.Write((int) competition.Mode);
    writer.WriteDate(competition.StartDate);
    writer.WriteDate(competition.EndDate);
    writer.WriteDate(competition.NextTimeToCheckIfNeedsInitialising);
    writer.writer.Write((int) competition.HostAssociationID);
    writer.Write<LeaguePhase>(competition.LeaguePhase);
  }

  public override object Read(ES2Reader reader)
  {
    Competition c = new Competition();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    Competition competition = (Competition) c;
    competition.Stage = (CompetitionStage) reader.reader.ReadInt32();
    competition.UseDatapackData = reader.reader.ReadBoolean();
    competition.SeasonID = reader.reader.ReadString();
    competition.ID = (CompetitionID) reader.reader.ReadInt32();
    competition.Name = reader.reader.ReadString();
    competition.PackName = reader.reader.ReadString();
    competition.Continents = reader.ReadList<Continent>();
    competition.NumClubs = reader.reader.ReadInt32();
    competition.ClubIDs = reader.ReadList<short>();
    competition.StadiumIDs = reader.ReadList<int>();
    competition.StartMonth = reader.reader.ReadInt32();
    competition.Associations = reader.ReadList<ContinentalCompAssocInfo>();
    competition.Groups = reader.ReadList<CupGroup>();
    competition.NumGroups = reader.reader.ReadInt32();
    competition.Cup = reader.Read<Cup>();
    competition.MatchBan = reader.ReadDictionary<int, int>();
    competition.Suspensions = reader.Read<PlayerSuspensions>();
    competition.LogoFilename = reader.reader.ReadString();
    if (competition.LogoFilename == "NULL")
      competition.LogoFilename = (string) null;
    competition.CurrentCupTurnID = reader.reader.ReadInt32();
    competition.Qualifiers = reader.Read<Cup>();
    competition.WinnerQualifyStatus = (ContinentalWinnersQualifyStatus) reader.reader.ReadInt32();
    competition.CurrentQualifierTurnID = reader.reader.ReadInt32();
    competition.PlayoffAutoQualifyClubIDs = reader.ReadList<short>();
    competition.QualifierFirstRoundDropdownClubs = reader.ReadList<short>();
    competition.QualifierSecondRoundDropdownClubs = reader.ReadList<short>();
    competition.Honours = reader.ReadDictionary<short, short>();
    competition.QualifiersConfig = reader.ReadList<ContinentalRound>();
    competition.GroupStageConfig = reader.ReadList<ContinentalRound>();
    competition.LeaguePhaseConfig = reader.ReadList<ContinentalRound>();
    competition.KnockoutConfig = reader.ReadList<ContinentalRound>();
    competition.Mode = (GameMode) reader.reader.ReadInt32();
    competition.StartDate = reader.ReadDateTime();
    competition.EndDate = reader.ReadDateTime();
    competition.NextTimeToCheckIfNeedsInitialising = reader.ReadDateTime();
    competition.HostAssociationID = (CountryAssociationID) reader.reader.ReadInt32();
    competition.LeaguePhase = reader.Read<LeaguePhase>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_Competition()
    : base(typeof (Competition))
  {
  }
}
