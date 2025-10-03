// Decompiled with JetBrains decompiler
// Type: SquadU21CompositionRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadU21CompositionRec
{
  public int TransferTier { get; set; }

  public float AvgU21SquadSize { get; set; }

  public int MinU21SquadSize { get; set; }

  public int MaxU21SquadSize { get; set; }

  public int U21SquadSize0 { get; set; }

  public float AvgSquadU21Potential { get; set; }

  public int MinSquadU21Potential { get; set; }

  public int MaxSquadU21Potential { get; set; }

  public float AvgU21Potential { get; set; }

  public int MinU21Potential { get; set; }

  public int MaxU21Potential { get; set; }

  public float AverageU21LoanedOutNumber { get; set; }

  public float AverageU21LoanedInNumber { get; set; }

  public void Add(int tierId, SquadU21Composition squadU21Composition)
  {
    this.TransferTier = tierId;
    this.AvgU21SquadSize = squadU21Composition.AverageCount.Calculate;
    this.MinU21SquadSize = squadU21Composition.AverageCount.MinValue;
    this.MaxU21SquadSize = squadU21Composition.AverageCount.MaxValue;
    this.U21SquadSize0 = squadU21Composition.AverageCount.Counter0;
    this.AvgSquadU21Potential = squadU21Composition.SquadPotential.Calculate;
    this.MinSquadU21Potential = squadU21Composition.SquadPotential.MinValue;
    this.MaxSquadU21Potential = squadU21Composition.SquadPotential.MaxValue;
    this.AvgU21Potential = squadU21Composition.Potential.Calculate;
    this.MinU21Potential = squadU21Composition.Potential.MinValue;
    this.MaxU21Potential = squadU21Composition.Potential.MaxValue;
    this.AverageU21LoanedOutNumber = squadU21Composition.AverageLoanedOutNumber.Calculate;
    this.AverageU21LoanedInNumber = squadU21Composition.AverageLoanedInNumber.Calculate;
  }
}
