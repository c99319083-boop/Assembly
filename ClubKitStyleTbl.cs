// Decompiled with JetBrains decompiler
// Type: ClubKitStyleTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class ClubKitStyleTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public void CreateTable() => this.dbConnection.CreateTable<ClubKitStyleRec>();

  public IEnumerable<ClubKitStyleRec> GetItems()
  {
    return (IEnumerable<ClubKitStyleRec>) this.dbConnection.Table<ClubKitStyleRec>();
  }
}
