// Decompiled with JetBrains decompiler
// Type: FixtureClubTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

#nullable disable
public class FixtureClubTbl : DataServiceTbl
{
  public FixtureClubTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.Command.CreateInsertCommand("FixtureClubRec (FixtureId, CompetitionId, ClubId, pId00, tS00, tF00, pf00,\r\n\t\t\t\t\t\t\t\t\tpId01, tS01, tF01, pf01, pId02, tS02, tF02, pf02, pId03, tS03, tF03, pf03, pId04, tS04,\r\n\t\t\t\t\t\t\t\t\ttF04, pf04, pId05, tS05, tF05, pf05, pId06, tS06, tF06, pf06, pId07, tS07, tF07, pf07,\r\n\t\t\t\t\t\t\t\t\tpId08, tS08, tF08, pf08, pId09, tS09, tF09, pf09, pId10, tS10, tF10, pf10, pId11, tS11,\r\n\t\t\t\t\t\t\t\t\ttF11, pf11, pId12, tS12, tF12, pf12, pId13, tS13, tF13, pf13, pId14, tS14, tF14,\r\n\t\t\t\t\t\t\t\t\tpf14, pId15, tS15, tF15, pf15, pId16, tS16, tF16, pf16, pId17, tS17, tF17, pf17");
  }

  public void CreateTable() => this.dbConnection.CreateTable<FixtureClubRec>();

  public void AddItem(FixtureClub fixtureClub, int fixtureId, int competitionId)
  {
    this.Command.AddRow((object) fixtureId, (object) competitionId, (object) fixtureClub.clubId, (object) fixtureClub.playerFixtureData[0].Id, (object) fixtureClub.playerFixtureData[0].timeStarted, (object) fixtureClub.playerFixtureData[0].timeFinished, (object) fixtureClub.playerFixtureData[0].performance, (object) fixtureClub.playerFixtureData[1].Id, (object) fixtureClub.playerFixtureData[1].timeStarted, (object) fixtureClub.playerFixtureData[1].timeFinished, (object) fixtureClub.playerFixtureData[1].performance, (object) fixtureClub.playerFixtureData[2].Id, (object) fixtureClub.playerFixtureData[2].timeStarted, (object) fixtureClub.playerFixtureData[2].timeFinished, (object) fixtureClub.playerFixtureData[2].performance, (object) fixtureClub.playerFixtureData[3].Id, (object) fixtureClub.playerFixtureData[3].timeStarted, (object) fixtureClub.playerFixtureData[3].timeFinished, (object) fixtureClub.playerFixtureData[3].performance, (object) fixtureClub.playerFixtureData[4].Id, (object) fixtureClub.playerFixtureData[4].timeStarted, (object) fixtureClub.playerFixtureData[4].timeFinished, (object) fixtureClub.playerFixtureData[4].performance, (object) fixtureClub.playerFixtureData[5].Id, (object) fixtureClub.playerFixtureData[5].timeStarted, (object) fixtureClub.playerFixtureData[5].timeFinished, (object) fixtureClub.playerFixtureData[5].performance, (object) fixtureClub.playerFixtureData[6].Id, (object) fixtureClub.playerFixtureData[6].timeStarted, (object) fixtureClub.playerFixtureData[6].timeFinished, (object) fixtureClub.playerFixtureData[6].performance, (object) fixtureClub.playerFixtureData[7].Id, (object) fixtureClub.playerFixtureData[7].timeStarted, (object) fixtureClub.playerFixtureData[7].timeFinished, (object) fixtureClub.playerFixtureData[7].performance, (object) fixtureClub.playerFixtureData[8].Id, (object) fixtureClub.playerFixtureData[8].timeStarted, (object) fixtureClub.playerFixtureData[8].timeFinished, (object) fixtureClub.playerFixtureData[8].performance, (object) fixtureClub.playerFixtureData[9].Id, (object) fixtureClub.playerFixtureData[9].timeStarted, (object) fixtureClub.playerFixtureData[9].timeFinished, (object) fixtureClub.playerFixtureData[9].performance, (object) fixtureClub.playerFixtureData[10].Id, (object) fixtureClub.playerFixtureData[10].timeStarted, (object) fixtureClub.playerFixtureData[10].timeFinished, (object) fixtureClub.playerFixtureData[10].performance, (object) fixtureClub.playerFixtureData[11].Id, (object) fixtureClub.playerFixtureData[11].timeStarted, (object) fixtureClub.playerFixtureData[11].timeFinished, (object) fixtureClub.playerFixtureData[11].performance, (object) fixtureClub.playerFixtureData[12].Id, (object) fixtureClub.playerFixtureData[12].timeStarted, (object) fixtureClub.playerFixtureData[12].timeFinished, (object) fixtureClub.playerFixtureData[12].performance, (object) fixtureClub.playerFixtureData[13].Id, (object) fixtureClub.playerFixtureData[13].timeStarted, (object) fixtureClub.playerFixtureData[13].timeFinished, (object) fixtureClub.playerFixtureData[13].performance, (object) fixtureClub.playerFixtureData[14].Id, (object) fixtureClub.playerFixtureData[14].timeStarted, (object) fixtureClub.playerFixtureData[14].timeFinished, (object) fixtureClub.playerFixtureData[14].performance, (object) fixtureClub.playerFixtureData[15].Id, (object) fixtureClub.playerFixtureData[15].timeStarted, (object) fixtureClub.playerFixtureData[15].timeFinished, (object) fixtureClub.playerFixtureData[15].performance, (object) fixtureClub.playerFixtureData[16 /*0x10*/].Id, (object) fixtureClub.playerFixtureData[16 /*0x10*/].timeStarted, (object) fixtureClub.playerFixtureData[16 /*0x10*/].timeFinished, (object) fixtureClub.playerFixtureData[16 /*0x10*/].performance, (object) fixtureClub.playerFixtureData[17].Id, (object) fixtureClub.playerFixtureData[17].timeStarted, (object) fixtureClub.playerFixtureData[17].timeFinished, (object) fixtureClub.playerFixtureData[17].performance);
  }

  public IEnumerable<FixtureClubRec> GetClubRecsForFixture(int fixtureId)
  {
    return (IEnumerable<FixtureClubRec>) this.dbConnection.Table<FixtureClubRec>().Where((Expression<Func<FixtureClubRec, bool>>) (x => x.FixtureId == fixtureId));
  }
}
