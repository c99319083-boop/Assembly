// Decompiled with JetBrains decompiler
// Type: TransferWindowTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;

#nullable disable
public class TransferWindowTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public IEnumerable<TransferWindowRec> GetItems()
  {
    return (IEnumerable<TransferWindowRec>) this.dbConnection.Table<TransferWindowRec>();
  }
}
