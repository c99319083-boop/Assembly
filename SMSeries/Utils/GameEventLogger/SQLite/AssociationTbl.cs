// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.AssociationTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class AssociationTbl(SQLiteConnection connection) : DataServiceTbl(connection)
{
  public AssociationRec AssociationRec { get; set; } = new AssociationRec();

  public void CreateTable() => this.dbConnection.CreateTable<AssociationRec>();

  public void AddItems() => this.CreateTable();
}
