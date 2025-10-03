// Decompiled with JetBrains decompiler
// Type: ES2UserType_ManagedClub
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME.Data;
using System;

#nullable disable
public class ES2UserType_ManagedClub : ES2Type
{
  public override void Write(object obj, ES2Writer writer)
  {
    ManagedClub managedClub = (ManagedClub) obj;
    writer.writer.Write(managedClub.ClubID);
    writer.writer.Write((int) managedClub.AssociationID);
    writer.writer.Write(managedClub.StartBalance);
    writer.writer.Write(managedClub.Balance);
    writer.Write<int, double>(managedClub.BalanceLog);
    writer.Write<BalanceSheet>(managedClub.BalanceSheet);
    writer.writer.Write(managedClub.CurrentBalanceSheet);
    writer.writer.Write(managedClub.TicketPrice);
    writer.writer.Write(managedClub.TvMoney);
    writer.writer.Write(managedClub.Attendance);
    writer.writer.Write(managedClub.expectedLeaguePos);
    writer.Write<Sponsor>(managedClub.AvailableSponsors);
    writer.Write<Sponsor>(managedClub.CurrentSponsor);
    writer.WriteDate(managedClub.DateSponsorTaken);
    writer.WriteDate(managedClub.NextSponsorPayment);
    writer.Write<CompetitionID, int>(managedClub.ContinentalCupPrizeMoney);
    writer.Write<CompetitionID, int>(managedClub.DomesticCupPrizeMoney);
    writer.writer.Write(managedClub.sacked);
    writer.writer.Write(managedClub.ScoutKeepersWarned);
    writer.writer.Write(managedClub.ScoutDefendersWarned);
    writer.writer.Write(managedClub.ScoutMidfieldersWarned);
    writer.writer.Write(managedClub.ScoutForwardsWarned);
    writer.WriteDate(managedClub.LatestFirstFixtureDate);
    writer.WriteDate(managedClub.LatestFixturePlayedDate);
    writer.Write<cTactics>(managedClub.currentTactics);
    writer.Write<int, PlayerStatusInfo>(managedClub.PlayerStatus);
    writer.Write<int, PlayerShortlist>(managedClub.PlayerShortlist);
    writer.writer.Write((int) managedClub.MatchdayType);
    writer.Write<Message>(managedClub.messages);
    writer.Write<Message>(managedClub.newsMessages);
    writer.writer.Write(managedClub.MessageCounter);
    writer.writer.Write(managedClub.SponsorSeasonID);
    writer.Write<PlayerPerformanceManager>(managedClub.PerformanceManager);
    writer.writer.Write(managedClub.PlayerOfTheYearId);
    if (App.instance.IsCreateClubSave)
      writer.Write<CreatedClubData>(managedClub.CacData);
    writer.Write<LoanReturn>(managedClub.LoanToBuyDeadlineManager.DealsForDeadline);
    writer.Write<bool>(managedClub.AssignedInitialTactics);
    writer.Write<int>(managedClub.PlayersLoanedOutOnTakeover);
  }

  public override object Read(ES2Reader reader)
  {
    ManagedClub c = new ManagedClub();
    this.Read(reader, (object) c);
    return (object) c;
  }

  public override void Read(ES2Reader reader, object c)
  {
    ManagedClub managedClub = (ManagedClub) c;
    managedClub.ClubID = reader.reader.ReadInt16();
    managedClub.AssociationID = (CountryAssociationID) reader.reader.ReadInt32();
    managedClub.StartBalance = reader.reader.ReadDouble();
    managedClub.Balance = reader.reader.ReadDouble();
    managedClub.BalanceLog = reader.ReadDictionary<int, double>();
    managedClub.BalanceSheet = reader.ReadList<BalanceSheet>();
    managedClub.CurrentBalanceSheet = reader.reader.ReadInt32();
    managedClub.TicketPrice = reader.reader.ReadInt32();
    managedClub.TvMoney = reader.reader.ReadInt32();
    managedClub.Attendance = reader.reader.ReadInt32();
    managedClub.expectedLeaguePos = reader.reader.ReadByte();
    managedClub.AvailableSponsors = reader.ReadList<Sponsor>();
    managedClub.CurrentSponsor = reader.Read<Sponsor>();
    managedClub.DateSponsorTaken = reader.ReadDateTime();
    managedClub.NextSponsorPayment = reader.ReadDateTime();
    managedClub.ContinentalCupPrizeMoney = reader.ReadDictionary<CompetitionID, int>();
    managedClub.DomesticCupPrizeMoney = reader.ReadDictionary<CompetitionID, int>();
    managedClub.sacked = reader.reader.ReadBoolean();
    managedClub.ScoutKeepersWarned = reader.reader.ReadBoolean();
    managedClub.ScoutDefendersWarned = reader.reader.ReadBoolean();
    managedClub.ScoutMidfieldersWarned = reader.reader.ReadBoolean();
    managedClub.ScoutForwardsWarned = reader.reader.ReadBoolean();
    managedClub.LatestFirstFixtureDate = reader.ReadDateTime();
    managedClub.LatestFixturePlayedDate = reader.ReadDateTime();
    managedClub.currentTactics = reader.Read<cTactics>();
    managedClub.PlayerStatus = reader.ReadDictionary<int, PlayerStatusInfo>();
    managedClub.PlayerShortlist = reader.ReadDictionary<int, PlayerShortlist>();
    managedClub.MatchdayType = (MatchdayType) reader.reader.ReadInt32();
    managedClub.messages = reader.ReadList<Message>();
    managedClub.newsMessages = reader.ReadList<Message>();
    managedClub.MessageCounter = reader.reader.ReadInt32();
    managedClub.SponsorSeasonID = reader.reader.ReadInt32();
    managedClub.PerformanceManager = reader.Read<PlayerPerformanceManager>();
    managedClub.PlayerOfTheYearId = reader.reader.ReadInt32();
    if (App.instance.IsCreateClubSave)
    {
      if (managedClub.CacData == null)
      {
        managedClub.CacData = new CreatedClubData();
      }
      else
      {
        if (managedClub.CacData.BadgeData.TeamName == null)
          managedClub.CacData.BadgeData.TeamName = "";
        managedClub.CacData = reader.Read<CreatedClubData>();
      }
    }
    if (Save.saveVersion >= 1)
      managedClub.LoanToBuyDeadlineManager.DealsForDeadline = reader.ReadList<LoanReturn>();
    managedClub.AssignedInitialTactics = Save.saveVersion < 3 || reader.reader.ReadBoolean();
    if (Save.SaveVersion < Save.SaveVersions.LoanRecallFix)
      return;
    managedClub.PlayersLoanedOutOnTakeover = reader.ReadList<int>();
  }

  public override void WriteNonAlloc(ES2Writer writer) => throw new NotImplementedException();

  public ES2UserType_ManagedClub()
    : base(typeof (ManagedClub))
  {
  }
}
