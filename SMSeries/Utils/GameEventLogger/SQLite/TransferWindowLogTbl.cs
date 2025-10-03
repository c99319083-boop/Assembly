// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.TransferWindowLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class TransferWindowLogTbl : DataServiceTbl
{
  public TransferWindowLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<TransferWindowLogRec>();
    this.Command.CreateInsertCommand("TransferWindowLogRec (SeasonId, AssociationId, AssociationName, ActionDate, IsOpening");
  }

  public void AddItem(short assocId, bool isOpening)
  {
    this.Command.AddRow((object) Game.instance.g_season.SeasonID, (object) assocId, (object) Game.instance.g_CountryData[(int) assocId].Name, (object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) isOpening);
  }
}
