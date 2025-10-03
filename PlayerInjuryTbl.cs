// Decompiled with JetBrains decompiler
// Type: PlayerInjuryTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class PlayerInjuryTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public void CreateTable() => this.dbConnection.CreateTable<PlayerInjuryRec>();

  public void RecreateTable()
  {
    this.dbConnection.DropTable<PlayerInjuryRec>();
    this.CreateTable();
  }

  public void RestoreAll()
  {
    foreach (PlayerInjuryRec playerInjuryRec in (IEnumerable<PlayerInjuryRec>) this.dbConnection.Table<PlayerInjuryRec>())
      Game.instance.g_injuredPlayers.AddPlayerInjury(playerInjuryRec.PlayerId, playerInjuryRec.Start, playerInjuryRec.End, playerInjuryRec.Type);
  }

  public void Add(int playerId, InjuredPlayer playerInjury)
  {
    this.dbConnection.Insert((object) new PlayerInjuryRec()
    {
      PlayerId = playerId,
      Type = playerInjury.Type,
      Start = playerInjury.Start,
      End = playerInjury.End
    });
  }
}
