// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.InboxLogTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class InboxLogTbl : DataServiceTbl
{
  public InboxLogTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<InboxLogRec>();
    this.Command.CreateInsertCommand("InboxLogRec (SeasonId, date, MessageId, Title, Body");
  }

  public void AddItem(string date, int messageId, string title, string body)
  {
    this.Command.AddRow((object) Game.instance.g_season.FindCurrentSeasonID(), (object) date, (object) messageId, (object) title, (object) body);
  }
}
