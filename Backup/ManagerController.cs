// Decompiled with JetBrains decompiler
// Type: ManagerController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
public class ManagerController
{
  public ManagerHiringScheduler HiringScheduler = new ManagerHiringScheduler();
  public const byte ManagerRespawnStartRating = 3;
  public const byte BoardConfidenceHighMessage = 80 /*0x50*/;
  public const byte BoardConfidenceLowMessage = 40;
  public const byte ClubTransferTierHighLimit = 5;
  public const byte SackBanWeeks = 24;
  public const byte ManagerInTroubleConfidence = 35;
  public const byte InTroubleMatchesReview = 5;
  public const int ConfidenceIncreaseSmall = 2;
  public const int ConfidenceIncreaseBig = 4;
  public const int ConfidenceDecreaseSmall = -2;
  public const int ConfidenceDecreaseBig = -4;
  public const int RatingPositionIncrease = 2;
  public const int RatingPositionDecrease = -2;
  public const int RatingChangeAmount = 1;

  public int NextManagerId { get; set; }

  public Dictionary<int, int> ManagerWikiIdLookup { get; set; } = new Dictionary<int, int>();

  public Dictionary<int, ManagerData> ManagerDataList { get; set; } = new Dictionary<int, ManagerData>();

  public ManagerData UserManager => this.ManagerDataList[0];

  public List<int> UnemployedManagers { get; set; } = new List<int>();

  public void SpawnManagerForClub(Club club)
  {
    CountryAssociationID associationId = club.AssociationId;
    Generator.NameParts name = Generator.GetName(associationId);
    int minManagerRating = club.MinManagerRating;
    if (minManagerRating > 0)
      minManagerRating /= 10;
    ManagerData managerData = new ManagerData();
    managerData.Rating = (byte) Game.instance.Random.GetRand(minManagerRating - 1, minManagerRating + 1);
    managerData.CountryDataId = associationId;
    managerData.DateOfBirth = Generator.GetManagerDOB();
    managerData.Forename = name.Forename;
    managerData.Surname = name.Surname;
    managerData.ClubId = club.ID;
    managerData.Status = ManagerStatus.EmployedSafe;
    ManagerData spawn = managerData;
    this.SpawnManager(spawn);
    club.ManagerId = spawn.Id;
    spawn.StartJob(club.ID);
    if (!(Game.instance.CurrentDate != Game.instance.StartDate) || !spawn.ShouldCreateMessage())
      return;
    MessageManager.ManagerRespawnHire(spawn.Id, club.ID);
  }

  public void SpawnManager(ManagerData spawn)
  {
    spawn.Id = this.NextManagerId;
    spawn.ManagerDataId = this.NextManagerId++;
    this.ManagerDataList.Add(spawn.ManagerDataId, spawn);
  }

  public void SetManagerUnemployed(int managerId) => this.UnemployedManagers.Add(managerId);

  public void SetManagerEmployed(int managerId)
  {
    if (!this.UnemployedManagers.Contains(managerId))
      return;
    this.UnemployedManagers.Remove(managerId);
  }

  public static int GetWeekSackingLimit(float patience) => (int) (24.0 * (double) patience);

  public void PostLoad()
  {
    ManagerData userManagerData;
    if (!this.ManagerDataList.TryGetValue(0, out userManagerData) || (int) userManagerData.ClubId == (int) Game.instance.CurrentManagedClubId)
      return;
    this.FixOutOfSyncClubId(userManagerData);
  }

  private void FixOutOfSyncClubId(ManagerData userManagerData)
  {
    AnalyticsController.LogEvent("errorMonitor", new Dictionary<string, string>()
    {
      {
        "errorType",
        "outOfSyncManagerClubId"
      },
      {
        "saveVersion",
        Save.buildVersion
      }
    });
    int clubId = (int) userManagerData.ClubId;
    userManagerData.LeaveClub();
    userManagerData.ClubId = Game.instance.CurrentManagedClubId;
    userManagerData.Status = ManagerStatus.EmployedSafe;
    Game.instance.ManagerController.SetManagerEmployed(userManagerData.Id);
    if (userManagerData.ClubId != (short) -1)
      this.InitPlayerManagerRating(userManagerData);
    for (int index = userManagerData.CareerHistory.CareerEntries.Count - 1; index >= 0; --index)
    {
      CareerEntry careerEntry = userManagerData.CareerHistory.CareerEntries[index];
      if ((int) careerEntry.ClubId == clubId)
        userManagerData.CareerHistory.CareerEntries.Remove(careerEntry);
    }
  }

  public void InitPlayerManagerRating(ManagerData managerData)
  {
    int num = (managerData.Club.MinManagerRating - 10) / 10;
    managerData.Rating = (byte) Math.Clamp(num - 2, 1, 10);
  }

  public void UserManagerHired(short oldClubId, short newClubId)
  {
    this.HiringScheduler.AddClubLookingForManager(oldClubId);
    this.UserManager.LeaveClub();
    this.UserManager.StartJob(newClubId);
    this.UserManager.Club.ManagerId = 0;
    Game.instance.g_season.Schedule.UpdateUnplayedFixtureDateForDisplayAndCustomer(Game.instance.CurrentDate);
    Game.instance.g_season.Schedule.UpdateAssociationForArrangedFriendlies((int) newClubId, Game.instance.ManagedClubCountryId);
  }

  public void EndGame()
  {
    foreach (ManagerData managerData in this.ManagerDataList.Values)
    {
      if (managerData.ClubId != (short) -1)
        managerData.LastClubCareer.EndDate = Game.instance.CurrentDate;
    }
  }

  public void InitUserManager(short clubId)
  {
    this.UserManager.StartJob(clubId);
    this.InitPlayerManagerRating(this.UserManager);
  }

  public void EndOfSeason()
  {
    for (int key = this.ManagerDataList.Count - 1; key >= 0; --key)
    {
      ManagerData managerData;
      if (this.ManagerDataList.TryGetValue(key, out managerData))
        managerData.EndOfSeason();
    }
  }

  internal List<ManagerAwardContainer> GetAwardsForManager(int managerId)
  {
    return Game.instance.sqLiteService.managerAwardTbl.GetAwardsForManager(managerId);
  }
}
