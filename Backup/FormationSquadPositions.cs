// Decompiled with JetBrains decompiler
// Type: FormationSquadPositions
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class FormationSquadPositions
{
  public List<RequiredSquadPosition> RequiredSquadPositions { get; private set; } = new List<RequiredSquadPosition>();

  public void SetRequiredSquadPositions(
    FormationSquadPositionDataRec formationSquadPositionDataRec)
  {
    if (formationSquadPositionDataRec.NumGK > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.GK, formationSquadPositionDataRec.NumGK));
    if (formationSquadPositionDataRec.NumDL > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DL | PlayerPosition.DML, formationSquadPositionDataRec.NumDL));
    if (formationSquadPositionDataRec.NumDR > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DR | PlayerPosition.DMR, formationSquadPositionDataRec.NumDR));
    if (formationSquadPositionDataRec.NumDC > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DC, formationSquadPositionDataRec.NumDC));
    if (formationSquadPositionDataRec.NumDML > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DL | PlayerPosition.DML, formationSquadPositionDataRec.NumDML));
    if (formationSquadPositionDataRec.NumDMR > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DR | PlayerPosition.DMR, formationSquadPositionDataRec.NumDMR));
    if (formationSquadPositionDataRec.NumDMC > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DMC, formationSquadPositionDataRec.NumDMC));
    if (formationSquadPositionDataRec.NumML > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DML | PlayerPosition.ML | PlayerPosition.AML, formationSquadPositionDataRec.NumML));
    if (formationSquadPositionDataRec.NumMR > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.DMR | PlayerPosition.MR | PlayerPosition.AMR, formationSquadPositionDataRec.NumMR));
    if (formationSquadPositionDataRec.NumMC > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.MC, formationSquadPositionDataRec.NumMC));
    if (formationSquadPositionDataRec.NumAML > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.AML | PlayerPosition.FL, formationSquadPositionDataRec.NumAML));
    if (formationSquadPositionDataRec.NumAMR > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.AMR | PlayerPosition.FR, formationSquadPositionDataRec.NumAMR));
    if (formationSquadPositionDataRec.NumAMC > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.AMC, formationSquadPositionDataRec.NumAMC));
    if (formationSquadPositionDataRec.NumFL > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.AML | PlayerPosition.FL, formationSquadPositionDataRec.NumFL));
    if (formationSquadPositionDataRec.NumFR > 0)
      this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.AMR | PlayerPosition.FR, formationSquadPositionDataRec.NumFR));
    if (formationSquadPositionDataRec.NumFC <= 0)
      return;
    this.RequiredSquadPositions.Add(new RequiredSquadPosition(PlayerPosition.FC, formationSquadPositionDataRec.NumFC));
  }
}
