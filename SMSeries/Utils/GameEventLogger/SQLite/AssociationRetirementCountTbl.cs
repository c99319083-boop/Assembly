// Decompiled with JetBrains decompiler
// Type: SMSeries.Utils.GameEventLogger.SQLite.AssociationRetirementCountTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
namespace SMSeries.Utils.GameEventLogger.SQLite;

public class AssociationRetirementCountTbl : DataServiceTbl
{
  public AssociationRetirementCountRec AssociationRetirementCountRec { get; } = new AssociationRetirementCountRec();

  public AssociationRetirementCountTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<AssociationRetirementCountRec>();
    this.Command.CreateInsertCommand("AssociationRetirementCountRec (Date, Name, Count, TotalPlayers, AverageAge");
  }

  internal void AddItem(
    string name,
    AssociationRetirementStats associationRetirementStats)
  {
    this.Command.AddRow((object) Game.instance.CurrentDate.ToString("yy-MM-dd"), (object) name, (object) associationRetirementStats.Count, (object) associationRetirementStats.TotalPlayers, (object) associationRetirementStats.AverageAge);
  }
}
