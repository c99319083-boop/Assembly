// Decompiled with JetBrains decompiler
// Type: InternationalManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalManager
{
  public int ManagerID { get; set; }

  public ManagerData ManagerData => Game.managerData(this.ManagerID);

  public CountryAssociationID TeamID { get; set; } = CountryAssociationID.NoAssociation;

  public ManagerStatus Status { get; set; }

  public int GamesInTrouble { get; set; }

  public int BoardConfidence { get; set; } = 50;

  public InternationalTeam InternationalTeam => Game.instance.g_InternationalTeam[this.TeamID];

  public void StartJob(InternationalTeam team)
  {
    this.TeamID = team.AssociationID;
    this.Status = ManagerStatus.EmployedSafe;
    this.BoardConfidence = 50;
  }

  public void Sacked()
  {
    if (this.ManagerID <= 0 && InternationalJobController.DisableUserSacking)
      return;
    this.Status = ManagerStatus.Unemployed;
    this.LeaveTeam();
  }

  public void LeaveTeam()
  {
    if (this.TeamID == CountryAssociationID.NoAssociation)
      return;
    InternationalController.Instance.ManagerController.HiringScheduler.AddCountryLookingForManager(this.TeamID);
    this.InternationalTeam.ManagerID = -1;
    this.TeamID = CountryAssociationID.NoAssociation;
    if (this.ManagerID != 0)
      return;
    InternationalController.Instance.UserLeaveInternationalJob();
  }

  public void AdjustConfindence(
    InternationalTeam managedTeam,
    InternationalTeam oppTeam,
    Fixture fixture)
  {
    int goalsForClub1 = fixture.GetGoalsForClub((short) managedTeam.AssociationID);
    int goalsForClub2 = fixture.GetGoalsForClub((short) managedTeam.AssociationID);
    if (goalsForClub1 > goalsForClub2)
    {
      if (managedTeam.CurrentExpectation > oppTeam.CurrentExpectation)
        this.AdjustConfindenceValue(25);
      else
        this.AdjustConfindenceValue(5);
    }
    else if (goalsForClub1 < goalsForClub2)
    {
      if (managedTeam.CurrentExpectation >= oppTeam.CurrentExpectation)
        this.AdjustConfindenceValue(-5);
      else
        this.AdjustConfindenceValue(-25);
    }
    else if (managedTeam.CurrentExpectation > oppTeam.CurrentExpectation)
      this.AdjustConfindenceValue(5);
    this.CheckConfidence();
  }

  private void CheckConfidence()
  {
    if (this.BoardConfidence < 45 && this.BoardConfidence > 1)
    {
      if (this.Status != ManagerStatus.EmployedSafe)
        return;
      this.Status = ManagerStatus.EmployedTrouble;
      this.GamesInTrouble = 0;
    }
    else
    {
      if (this.BoardConfidence <= 45 || this.Status != ManagerStatus.EmployedTrouble)
        return;
      this.Status = ManagerStatus.EmployedSafe;
    }
  }

  private void AdjustConfindenceValue(int amount)
  {
    this.BoardConfidence = (int) (byte) MathSM.Clamp<int>(this.BoardConfidence + amount, 0, 100);
  }

  public void CompEndCheck(InternationalTeam.CompetitionResult result)
  {
    int num = this.WasExpectationMet(result) ? 1 : 0;
    this.AdjustConfindenceValue(25 * (int) (result + 1 + (int) (this.InternationalTeam.CurrentExpectation + 1)));
    if (num == 0)
    {
      if (this.BoardConfidence >= 25)
        return;
      this.Sacked();
    }
    else
    {
      if (this.BoardConfidence >= 1)
        return;
      this.Sacked();
    }
  }

  private bool WasExpectationMet(InternationalTeam.CompetitionResult expectation)
  {
    return expectation <= this.InternationalTeam.CurrentExpectation;
  }
}
