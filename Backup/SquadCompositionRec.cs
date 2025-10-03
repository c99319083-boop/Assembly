// Decompiled with JetBrains decompiler
// Type: SquadCompositionRec
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class SquadCompositionRec
{
  public int TransferTier { get; set; }

  public float AvgSquadSize { get; set; }

  public int MinSquadSize { get; set; }

  public int MaxSquadSize { get; set; }

  public float AvgTeamAge { get; set; }

  public int MinTeamAge { get; set; }

  public int MaxTeamAge { get; set; }

  public float AvgTeamValue { get; set; }

  public int MinTeamValue { get; set; }

  public int MaxTeamValue { get; set; }

  public float AvgTeamRating { get; set; }

  public int MinTeamRating { get; set; }

  public int MaxTeamRating { get; set; }

  public float AvgTeamPotential { get; set; }

  public int MinTeamPotential { get; set; }

  public int MaxTeamPotential { get; set; }

  public float AverageLoanedOutNumber { get; set; }

  public float AverageLoanedInNumber { get; set; }

  public int OldestInTeam { get; set; }

  public int WeakestInTeam { get; set; }

  public void Add(int tierId, SquadComposition squadComposition)
  {
    this.TransferTier = tierId;
    this.AvgSquadSize = squadComposition.SquadSize.Calculate;
    this.MinSquadSize = squadComposition.SquadSize.MinValue;
    this.MaxSquadSize = squadComposition.SquadSize.MaxValue;
    this.AvgTeamAge = squadComposition.TeamAge.Calculate;
    this.MinTeamAge = squadComposition.TeamAge.MinValue;
    this.MaxTeamAge = squadComposition.TeamAge.MaxValue;
    this.AvgTeamValue = squadComposition.TeamValue.Calculate;
    this.MinTeamValue = squadComposition.TeamValue.MinValue;
    this.MaxTeamValue = squadComposition.TeamValue.MaxValue;
    this.AvgTeamRating = squadComposition.TeamRating.Calculate;
    this.MinTeamRating = squadComposition.TeamRating.MinValue;
    this.MaxTeamRating = squadComposition.TeamRating.MaxValue;
    this.AvgTeamPotential = squadComposition.TeamPotential.Calculate;
    this.MinTeamPotential = squadComposition.TeamPotential.MinValue;
    this.MaxTeamPotential = squadComposition.TeamPotential.MaxValue;
    this.AverageLoanedOutNumber = squadComposition.AverageLoanedOutNumber.Calculate;
    this.AverageLoanedInNumber = squadComposition.AverageLoanedOutNumber.Calculate;
    this.OldestInTeam = squadComposition.OldestInTeam;
    this.WeakestInTeam = squadComposition.WeakestInTeam;
  }
}
