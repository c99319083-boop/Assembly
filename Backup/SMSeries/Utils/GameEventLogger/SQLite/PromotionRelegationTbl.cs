// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PromotionRelegationTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

internal class PromotionRelegationTbl
{
  internal SQLiteConnection DbConnection { get; set; }

  public PromotionRelegationTbl(SQLiteConnection dbConnection)
  {
    this.DbConnection = dbConnection;
    this.DbConnection.CreateTable<PromotionRelegationRec>();
  }

  public void Add(short relegatedClubId, short promotedClubId)
  {
    Club club1 = Game.clubData(promotedClubId);
    Club club2 = Game.clubData(relegatedClubId);
    this.DbConnection.Insert((object) new PromotionRelegationRec()
    {
      Date = Game.instance.CurrentDate.ToShortDateString(),
      Association = club1.Association.Name,
      PromLeague = club2.League.Name,
      RelegatedClub = club2.Name,
      RelLeague = club1.League.Name,
      PromotedClub = club1.Name
    });
  }
}
