// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.PlayerContractRenewalLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Diagnostics;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class PlayerContractRenewalLogTbl : DataServiceTbl
{
  private PlayerContractRenewalLogRec PlayerContractRenewalLogRec = new PlayerContractRenewalLogRec();

  public PlayerContractRenewalLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<PlayerContractRenewalLogRec>();
    this.Command.CreateInsertCommand("PlayerContractRenewalLogRec (PlayerId, PlayerName, NationalityName, Age, Position,\r\n\t\t\t\t\t\t\t\t\tSkill, Potential, Wage, Expire, Concerns, IsConcerned, Value, ClubId, TierId, ClubName,\r\n\t\t\t\t\t\t\t\t\tLeagueName, AssociationName");
  }

  [Conditional("LOG_PLAYER")]
  public void AddItem(PlayerData playerData)
  {
    this.PlayerContractRenewalLogRec.AddItem(this.Command, playerData);
  }
}
