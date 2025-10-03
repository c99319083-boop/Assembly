// Decompiled with JetBrains decompiler
// Type: SquadU21Composition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadU21Composition
{
  public MinMaxAvgValue SquadPotential { get; set; } = new MinMaxAvgValue();

  public MinMaxAvgValue Potential { get; set; } = new MinMaxAvgValue();

  public AverageValue AverageLoanedOutNumber { get; set; } = new AverageValue();

  public AverageValue AverageLoanedInNumber { get; set; } = new AverageValue();

  public MinMaxAvgValue AverageCount { get; set; } = new MinMaxAvgValue();

  public void Initialise(SquadU21CompositionRec squadU21CompositionRec)
  {
    this.Potential.Initialise(squadU21CompositionRec.MinU21Potential, squadU21CompositionRec.MaxU21Potential, squadU21CompositionRec.AvgU21Potential);
    this.SquadPotential.Initialise(squadU21CompositionRec.MinSquadU21Potential, squadU21CompositionRec.MaxSquadU21Potential, squadU21CompositionRec.AvgSquadU21Potential);
    this.AverageCount.Initialise(squadU21CompositionRec.MinU21SquadSize, squadU21CompositionRec.MaxU21SquadSize, squadU21CompositionRec.AvgU21SquadSize);
    this.AverageLoanedOutNumber.Add(squadU21CompositionRec.AverageU21LoanedOutNumber);
    this.AverageLoanedInNumber.Add(squadU21CompositionRec.AverageU21LoanedInNumber);
  }

  public bool IsPlayerSuitableForClub(PlayerData playerData, Club clubData)
  {
    return this.Potential.IsInRange((int) playerData.GeneratedPotential) && clubData.squad.Under21ActualCount <= this.AverageCount.MaxValue;
  }
}
