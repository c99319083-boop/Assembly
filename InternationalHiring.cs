// Decompiled with JetBrains decompiler
// Type: InternationalHiring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

#nullable disable
public class InternationalHiring : ManagerHiring
{
  public CountryAssociationID CountryID;

  public InternationalHiring()
  {
  }

  public InternationalHiring(CountryAssociationID countryID)
  {
    this.CountryID = countryID;
    this.StartDate = Game.instance.CurrentDate;
    this.LastSearch = Game.instance.CurrentDate;
  }

  public override void SearchEmployedManagers()
  {
    for (int key = 0; key < Game.instance.ManagerController.ManagerDataList.Count; ++key)
    {
      ManagerData manager;
      if (Game.instance.ManagerController.ManagerDataList.TryGetValue(key, out manager) && manager.Status == ManagerStatus.EmployedSafe && this.IsAIManagerSuitable(manager))
        this.ManagerCandidates.Add(manager.Id);
    }
  }

  public override void HireManagerIfFoundCandidate()
  {
    if (this.ManagerCandidates.Count > 0)
    {
      if (this.HasUserAppliedForJob && !Game.instance.jobApplicationManager.JobsOfferedToUser.Contains((int) this.CountryID))
        this.OfferJobToUser();
      else
        this.TryHireManager();
    }
    else
    {
      if (!this.AtMaxSearches)
        return;
      InternationalController.Instance.ManagerController.SpawnManagerForCountry(this.CountryID);
      InternationalController.Instance.ManagerController.HiringScheduler.CountriesLookingForManager.Remove(this);
    }
  }

  public override bool DoesNationalityMatch(ManagerData manager)
  {
    return this.CountryID == manager.CountryDataId;
  }

  public override void OfferJobToUser()
  {
  }

  public override void TryHireManager()
  {
    this.AddOtherNationalityManagers();
    this.SortCandidatesByEmployment();
    if (!this.HireBestCandidate())
      return;
    InternationalController.Instance.ManagerController.HiringScheduler.CountriesLookingForManager.Remove(this);
  }

  public override bool HireBestCandidate()
  {
    for (int index = 0; index < this.ManagerCandidates.Count; ++index)
    {
      int managerCandidate = this.ManagerCandidates[index];
      ManagerData manager;
      if (Game.instance.ManagerController.ManagerDataList.TryGetValue(managerCandidate, out manager) && manager.Status == ManagerStatus.Unemployed)
      {
        InternationalTeam internationalTeam = Game.GetInternationalTeam(this.CountryID);
        InternationalController.Instance.ManagerController.StartJob(manager, internationalTeam);
        return true;
      }
    }
    return false;
  }

  private void AddOtherNationalityManagers()
  {
    if (this.ManagerCandidates.Count != 0)
      return;
    for (int key = 0; key < Game.instance.ManagerController.ManagerDataList.Count; ++key)
    {
      ManagerData manager;
      if (Game.instance.ManagerController.ManagerDataList.TryGetValue(key, out manager) && manager.Status == ManagerStatus.Unemployed && this.IsRatingInRange(manager))
        this.ManagerCandidates.Add(manager.Id);
    }
  }

  public override bool CanHireEmployedManager(ManagerData manager) => this.IsRatingInRange(manager);

  public override bool IsUserManagerSuitable()
  {
    return this.IsRatingInRange(Game.instance.ManagerController.UserManager);
  }

  public override bool IsAIManagerSuitable(ManagerData manager)
  {
    return !manager.IsUser && this.DoesNationalityMatch(manager) && this.IsRatingInRange(manager) && manager.Age <= 74;
  }

  public override bool IsRatingInRange(ManagerData manager)
  {
    foreach (int num in InternationalExpectationManValues.ExpectationManagerRatings[Game.instance.g_InternationalTeam[this.CountryID].CurrentExpectation])
    {
      if (num == (int) manager.Rating)
        return true;
    }
    return false;
  }

  public override void SearchForCandidates()
  {
    this.SearchUnemployedManagers();
    this.LastSearch = Game.instance.CurrentDate;
  }
}
