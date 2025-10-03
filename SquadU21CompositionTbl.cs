// Decompiled with JetBrains decompiler
// Type: SquadU21CompositionTbl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SQLite4Unity3d;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class SquadU21CompositionTbl : DataServiceTbl
{
  private readonly SquadU21CompositionRec squadU21CompositionRec = new SquadU21CompositionRec();

  public SquadU21CompositionTbl(SQLiteConnection connection)
    : base(connection)
  {
    this.dbConnection.CreateTable<SquadU21CompositionRec>();
    this.Command.CreateInsertCommand("SquadU21CompositionRec (TransferTier, AvgU21SquadSize, MinU21SquadSize, MaxU21SquadSize,\r\n\t\t                                   U21SquadSize0, AvgSquadU21Potential, MinSquadU21Potential, MaxSquadU21Potential,\r\n\t\t\t\t\t\t\t\t\t\t   AvgU21Potential, MinU21Potential, MaxU21Potential,\r\n\t\t                                   AverageU21LoanedOutNumber, AverageU21LoanedInNumber");
  }

  public void Add(int tierId, SquadU21Composition squadU21Composition)
  {
    this.Command.AddRow((object) tierId, (object) squadU21Composition.AverageCount.Calculate, (object) squadU21Composition.AverageCount.MinValue, (object) squadU21Composition.AverageCount.MaxValue, (object) squadU21Composition.AverageCount.Counter, (object) squadU21Composition.SquadPotential.Calculate, (object) squadU21Composition.SquadPotential.MinValue, (object) squadU21Composition.SquadPotential.MaxValue, (object) squadU21Composition.Potential.Calculate, (object) squadU21Composition.Potential.MinValue, (object) squadU21Composition.Potential.MaxValue, (object) squadU21Composition.AverageLoanedOutNumber.Calculate, (object) squadU21Composition.AverageLoanedInNumber.Calculate);
  }

  public List<SquadU21CompositionRec> GetItems()
  {
    return this.dbConnection.Table<SquadU21CompositionRec>().ToList<SquadU21CompositionRec>();
  }
}
