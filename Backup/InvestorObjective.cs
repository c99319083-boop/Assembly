// Decompiled with JetBrains decompiler
// Type: InvestorObjective
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
public class InvestorObjective
{
  public int InitialInvestment;
  public int CompletionReward;
  public string InvestorName = "";
  public string InvestorImage = "";
  public ClubObjectivesList Objectives = new ClubObjectivesList();
  public static int InitInvestment = 500000;
  public static int InvestmentReward = 1000000;

  public ClubObjectivesData Objective
  {
    get
    {
      return this.Objectives.ClubObjectives.Count > 0 ? this.Objectives.ClubObjectives[0] : (ClubObjectivesData) null;
    }
  }

  public InvestorObjective()
  {
  }

  public InvestorObjective(ClubObjectivesData objective, int ID)
  {
    this.InvestorName = InvestorData.InvestorNames[ID];
    this.InvestorImage = InvestorData.InvestorImages[ID];
    this.InitialInvestment = this.CalcInitInvestment();
    this.CompletionReward = this.CalcCompReward();
    this.Objectives.ClubObjectives.Add(objective);
  }

  public static List<InvestorObjective> GenerateObjectives()
  {
    if (Game.instance.ManagedClubProfile.ObjectivesList.ClubObjectives.Count == 0)
      Game.instance.ManagedClubProfile.CreateNewObjectives();
    List<InvestorObjective> objectives = new List<InvestorObjective>();
    ClubObjectivesData activeClubObjective1 = ObjectivesController.Instance.GetActiveClubObjective(ClubObjectiveSubType.InvestorIncreaseClubRating);
    if (activeClubObjective1 != null)
      objectives.Add(new InvestorObjective(activeClubObjective1, 0));
    ClubObjectivesData activeClubObjective2 = ObjectivesController.Instance.GetActiveClubObjective(ClubObjectiveSubType.Profit);
    if (activeClubObjective2 != null)
      objectives.Add(new InvestorObjective(activeClubObjective2, 1));
    ClubObjectivesData activeClubObjective3 = ObjectivesController.Instance.GetActiveClubObjective(ClubObjectiveSubType.MaintainSquadValue);
    if (activeClubObjective3 != null)
      objectives.Add(new InvestorObjective(activeClubObjective3, 2));
    return objectives;
  }

  private int CalcInitInvestment() => InvestorObjective.InitInvestment;

  private int CalcCompReward() => InvestorObjective.InvestmentReward;

  public void PayInitialInvestment()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    currentManagedClub.Balance += (double) this.InitialInvestment;
    currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].CashInjection += (double) this.InitialInvestment;
    AnalyticsController.TrackCashInEvent("Investment", (double) this.InitialInvestment);
  }

  public void PayCompletionReward()
  {
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    currentManagedClub.Balance += (double) this.CompletionReward;
    currentManagedClub.BalanceSheet[currentManagedClub.CurrentBalanceSheet].CashInjection += (double) this.CompletionReward;
    AnalyticsController.TrackCashInEvent("InvestmentObjectiveReward", (double) this.CompletionReward);
  }
}
