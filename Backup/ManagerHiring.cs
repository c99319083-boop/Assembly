// Decompiled with JetBrains decompiler
// Type: ManagerHiring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public abstract class ManagerHiring
{
  private const byte ClubMaxSearchWeeks = 4;

  public List<int> ManagerCandidates { get; set; } = new List<int>();

  public DateTime StartDate { get; set; }

  public DateTime LastSearch { get; set; }

  public bool HasMediaMessage { get; set; }

  public void ProcessSearch()
  {
    if (!this.IsReadyForSearch)
      return;
    this.SearchForCandidates();
    this.HireManagerIfFoundCandidate();
  }

  public abstract void SearchForCandidates();

  public abstract void SearchEmployedManagers();

  public abstract void HireManagerIfFoundCandidate();

  public abstract bool DoesNationalityMatch(ManagerData manager);

  public abstract void OfferJobToUser();

  public abstract void TryHireManager();

  public abstract bool HireBestCandidate();

  public abstract bool CanHireEmployedManager(ManagerData manager);

  public abstract bool IsAIManagerSuitable(ManagerData manager);

  public abstract bool IsRatingInRange(ManagerData manager);

  public abstract bool IsUserManagerSuitable();

  public void SearchUnemployedManagers()
  {
    for (int index = 0; index < Game.instance.ManagerController.UnemployedManagers.Count; ++index)
    {
      int unemployedManager = Game.instance.ManagerController.UnemployedManagers[index];
      ManagerData managerData = Game.instance.ManagerController.ManagerDataList[unemployedManager];
      if (this.IsAIManagerSuitable(managerData))
        this.ManagerCandidates.Add(managerData.Id);
    }
  }

  public bool IsReadyForSearch => this.LastSearch.AddDays(7.0) <= Game.instance.CurrentDate;

  public bool AtMaxSearches => this.StartDate.AddDays(28.0) <= Game.instance.CurrentDate;

  public bool HasUserAppliedForJob => this.ManagerCandidates.Contains(0);

  public void SortCandidatesByEmployment()
  {
    this.ManagerCandidates = this.ManagerCandidates.OrderBy<int, ManagerStatus>((Func<int, ManagerStatus>) (x => ManagerList.GetManagerStatus(x))).ToList<int>();
  }
}
