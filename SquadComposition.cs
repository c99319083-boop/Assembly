// Decompiled with JetBrains decompiler
// Type: SquadComposition
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadComposition
{
  public SquadComposition()
  {
  }

  public SquadComposition(
    SquadCompositionRec squadCompositionRec,
    SquadU21CompositionRec squadU21CompositionRec)
  {
    this.SquadSize.Initialise(squadCompositionRec.MinSquadSize, squadCompositionRec.MaxSquadSize, squadCompositionRec.AvgSquadSize);
    this.TeamAge.Initialise(squadCompositionRec.MinTeamAge, squadCompositionRec.MaxTeamAge, squadCompositionRec.AvgTeamAge);
    this.TeamValue.Initialise(squadCompositionRec.MinTeamValue, squadCompositionRec.MaxTeamValue, squadCompositionRec.AvgTeamValue);
    this.TeamRating.Initialise(squadCompositionRec.MinTeamRating, squadCompositionRec.MaxTeamRating, squadCompositionRec.AvgTeamRating);
    this.TeamPotential.Initialise(squadCompositionRec.MinTeamPotential, squadCompositionRec.MaxTeamPotential, squadCompositionRec.AvgTeamPotential);
    this.AverageLoanedOutNumber.Add(squadCompositionRec.AverageLoanedOutNumber);
    this.AverageLoanedInNumber.Add(squadCompositionRec.AverageLoanedInNumber);
    this.SquadU21Composition.Initialise(squadU21CompositionRec);
  }

  public MinMaxAvgValue SquadSize { get; } = new MinMaxAvgValue();

  public MinMaxAvgValue TeamAge { get; } = new MinMaxAvgValue();

  public MinMaxAvgValue TeamValue { get; } = new MinMaxAvgValue();

  public MinMaxAvgValue TeamRating { get; } = new MinMaxAvgValue();

  public MinMaxAvgValue TeamPotential { get; } = new MinMaxAvgValue();

  public AverageValue AverageLoanedOutNumber { get; } = new AverageValue();

  public AverageValue AverageLoanedInNumber { get; } = new AverageValue();

  public SquadU21Composition SquadU21Composition { get; } = new SquadU21Composition();

  public MinMaxAvgValue AverageU21Count => this.SquadU21Composition.AverageCount;

  public int OldestInTeam { get; set; }

  public int WeakestInTeam { get; set; } = int.MaxValue;
}
