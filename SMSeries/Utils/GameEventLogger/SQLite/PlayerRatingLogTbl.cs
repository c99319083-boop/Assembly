// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerRatingLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerRatingLogTbl : DataServiceTbl
{
  public PlayerRatingLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerRatingLog>();
    this.Command.CreateInsertCommand("PlayerRatingLog (Date, PlayerId, PlayerName, Age, RetAge, ClubName, Rating,\r\n\t\t\t\t\t\t\t\t\tAssocId, Potential, Position, Appearance");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData)
  {
    string str = "Free Agent";
    int num = 0;
    if (!playerData.IsFreeAgent)
    {
      Club club = Game.clubData(playerData.ClubId);
      str = club.GetName();
      num = (int) club.AssociationId;
    }
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) playerData.Id, (object) playerData.ShortName, (object) playerData.Age, (object) playerData.RetirementAge, (object) str, (object) playerData.Rating, (object) num, (object) playerData.SupposedPotential, (object) (int) playerData.PrimaryRole, (object) 0);
  }
}
