// Decompiled with JetBrains decompiler
// Type: ClubBudgetTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;

#nullable disable
public class ClubBudgetTbl : DataServiceTbl
{
  private ClubBudgetRec ClubBudgetRec = new ClubBudgetRec();

  public ClubBudgetTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<ClubBudgetRec>();
    this.Command.CreateInsertCommand("ClubBudgetRec (SeasonId, Name, Budget, TransferTier, Reason, Country, DivId");
  }

  public void AddItem(Club club, int amount, string reason)
  {
    this.ClubBudgetRec.AddItem(this.Command, club, amount, reason);
  }
}
