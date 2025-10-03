// Decompiled with JetBrains decompiler
// Type: ClubHiring
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System.Diagnostics;
using System.Linq;

#nullable disable
[DebuggerDisplay("{Club.Name} ({ClubId})")]
public class ClubHiring : ManagerHiring
{
  public short ClubId;

  private Club Club => Game.instance.g_ClubData[(int) this.ClubId];

  public ClubHiring()
  {
  }

  public ClubHiring(short clubId)
  {
    this.ClubId = clubId;
    this.StartDate = Game.instance.CurrentDate;
    this.LastSearch = Game.instance.CurrentDate;
  }

  public override void HireManagerIfFoundCandidate()
  {
    if (Game.instance.jobApplicationManager.JobsOfferedToUser.Contains((int) this.ClubId))
      this.ExpireUserJobOffer();
    if (this.ManagerCandidates.Count > 0)
    {
      if (this.HasUserAppliedForJob)
      {
        if (Game.instance.jobApplicationManager.JobsOfferedToUser.Contains((int) this.ClubId))
          return;
        this.OfferJobToUser();
      }
      else
        this.TryHireManager();
    }
    else if (this.AtMaxSearches)
    {
      Game.instance.ManagerController.SpawnManagerForClub(this.Club);
      Game.instance.ManagerController.HiringScheduler.ClubsLookingForManager.Remove(this);
    }
    else
    {
      if (this.HasMediaMessage)
        return;
      this.HasMediaMessage = true;
      if (this.Club.transferTier >= (byte) 5)
        return;
      MessageManager.ClubLookingForManager(this.ClubId);
    }
  }

  private void ExpireUserJobOffer()
  {
    this.ManagerCandidates.Remove(0);
    Game.instance.jobApplicationManager.RemoveActiveApplications(this.ClubId);
    Messages.DeleteJobOfferMessagesForClub((int) this.ClubId);
  }

  public override void OfferJobToUser()
  {
    if (!Game.clubData(this.ClubId).IsActive)
      return;
    Game.instance.jobApplicationManager.JobsOfferedToUser.Add((int) this.ClubId);
    MessageManager.JobApplicationOffer(this.ClubId);
  }

  public override void TryHireManager()
  {
    this.SortCandidatesByEmployment();
    if (this.HireBestCandidate())
    {
      Game.instance.ManagerController.HiringScheduler.ClubsLookingForManager.Remove(this);
    }
    else
    {
      if (this.HasMediaMessage || this.Club.transferTier >= (byte) 5)
        return;
      this.HasMediaMessage = true;
      MessageManager.ManagerOnShortlist(this.ManagerCandidates.First<int>(), this.ClubId);
    }
  }

  public override bool HireBestCandidate()
  {
    for (int index = 0; index < this.ManagerCandidates.Count; ++index)
    {
      int managerCandidate = this.ManagerCandidates[index];
      ManagerData manager;
      if (Game.instance.ManagerController.ManagerDataList.TryGetValue(managerCandidate, out manager) && (manager.Status == ManagerStatus.Unemployed || this.CanHireEmployedManager(manager)))
      {
        this.Club.HireManager(manager);
        return true;
      }
    }
    return false;
  }

  public override bool CanHireEmployedManager(ManagerData manager) => manager.CanPoach;

  public override void SearchEmployedManagers()
  {
    for (int key = 0; key < Game.instance.ManagerController.ManagerDataList.Count; ++key)
    {
      ManagerData manager;
      if (Game.instance.ManagerController.ManagerDataList.TryGetValue(key, out manager) && manager.Status == ManagerStatus.EmployedSafe && this.IsAIManagerSuitable(manager) && manager.HasGoodReputationCurrently)
        this.ManagerCandidates.Add(manager.Id);
    }
  }

  public override bool IsUserManagerSuitable()
  {
    if (!Game.clubData(this.ClubId).IsActive)
      return false;
    ManagerData userManager = Game.instance.ManagerController.UserManager;
    return this.IsRatingEnough(userManager) && userManager.CanPoach && !this.IsLastClubRivals(userManager);
  }

  public override bool IsAIManagerSuitable(ManagerData manager)
  {
    return !manager.IsUser && this.IsRatingInRange(manager) && this.DoesNationalityMatch(manager) && !this.IsLastClubRivals(manager) && !this.ManagerJustLeftThisClub(manager) && !manager.IsHoneymoonPeriod && manager.Age <= 74;
  }

  public override bool DoesNationalityMatch(ManagerData manager)
  {
    return this.Club.transferTier <= (byte) 5 || manager.CountryDataId == Club.GetAssociationID(this.ClubId);
  }

  public bool IsRatingEnough(ManagerData manager)
  {
    int num = (this.Club.MinManagerRating - 10) / 10;
    return (int) manager.Rating >= num;
  }

  public override bool IsRatingInRange(ManagerData manager)
  {
    int minManagerRating = this.Club.MinManagerRating;
    int num1 = (minManagerRating - 10) / 10;
    int num2 = (minManagerRating + 10) / 10;
    return (int) manager.Rating >= num1 && (int) manager.Rating <= num2;
  }

  private bool IsLastClubRivals(ManagerData manager)
  {
    return manager.HasCareerHistories && this.Club.AreBitterRivals(manager.LastClubCareer.ClubId);
  }

  private bool ManagerJustLeftThisClub(ManagerData manager)
  {
    return manager.HasCareerHistories && (int) manager.LastClubCareer.ClubId == (int) this.ClubId;
  }

  public override void SearchForCandidates()
  {
    int num = this.ManagerCandidates.Contains(0) ? 1 : 0;
    this.ManagerCandidates.Clear();
    this.SearchUnemployedManagers();
    if (this.ManagerCandidates.Count == 0)
      this.SearchEmployedManagers();
    this.ManagerCandidates.Shuffle<int>();
    if (num != 0)
      this.ManagerCandidates.Add(0);
    this.LastSearch = Game.instance.CurrentDate;
  }
}
