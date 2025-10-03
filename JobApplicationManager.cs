// Decompiled with JetBrains decompiler
// Type: JobApplicationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
public class JobApplicationManager
{
  internal const int MaxJobOffers = 3;
  private const int MaxOverseasJobOfferTier = 4;
  private const int GoodTransferTier = 6;
  private const byte ApplicationLimitMonth = 3;

  public List<int> JobsOfferedToUser { get; set; }

  public List<int> AppliedClubs { get; set; }

  public DateTime ApplicationLimitDate { get; set; }

  public JobApplicationManager(DateTime startDate)
  {
    this.JobsOfferedToUser = new List<int>();
    this.AppliedClubs = new List<int>();
    this.ApplicationLimitDate = startDate.AddMonths(3);
  }

  internal List<Club> BuildManagerJobOffers(bool sacked = true)
  {
    Club currentUserClubData = Game.CurrentUserClubData;
    int val1_1 = (int) currentUserClubData.transferTier + 3;
    int val1_2 = (int) currentUserClubData.transferTier + 1;
    if (!sacked)
    {
      val1_1 -= 2;
      val1_2 -= 3;
    }
    List<CountryAssociationID> countryAssociationIdList = new List<CountryAssociationID>();
    if (currentUserClubData.transferTier < (byte) 4)
    {
      foreach (CountryAssociationID chosenCountry in Game.instance.ChosenCountries)
        countryAssociationIdList.Add(chosenCountry);
    }
    else
    {
      countryAssociationIdList.Add(currentUserClubData.Association.ID);
      if (currentUserClubData.transferTier < (byte) 6 & sacked)
      {
        ++val1_2;
        ++val1_1;
      }
    }
    int num1 = Math.Min(val1_1, TransfersController.instance.TransferTierList.MaxTransferTier);
    int num2 = Math.Max(val1_2, 0);
    List<Club> list1 = new List<Club>();
    List<short> list2 = Game.instance.ManagedClubProfile.CareerHistory.Keys.ToList<short>();
    while (list1.Count < 3)
    {
      foreach (CountryAssociationID key in countryAssociationIdList)
      {
        foreach (Club club in Game.instance.g_association[key].GetClubList())
        {
          if ((int) club.transferTier >= num2 && (int) club.transferTier <= num1 && !list1.Contains(club) && !club.AreRivals(club.ID) && !list2.Contains(club.ID) && club.LeaguePosition > 3)
            list1.Add(club);
        }
      }
      if (num1 < TransfersController.instance.TransferTierList.MaxTransferTier)
      {
        ++num1;
      }
      else
      {
        int num3;
        num2 = Math.Max(num3 = num2 - 1, 0);
      }
    }
    list1.Shuffle<Club>();
    list1.RemoveRange(3, list1.Count - 3);
    return list1;
  }

  public JobApplicationManager()
  {
  }

  public void ApplyForJob(short clubId)
  {
    if (this.AppliedClubs.Contains((int) clubId))
      return;
    this.AppliedClubs.Add((int) clubId);
    ClubHiring clubHiring = Game.instance.ManagerController.HiringScheduler.GetClubHiring(clubId);
    if (clubHiring.IsUserManagerSuitable())
      clubHiring.ManagerCandidates.Add(0);
    else
      MessageManager.JobApplicationRejected(clubId);
  }

  public void ConfirmTakeJob(short clubID)
  {
    this.TakeJob(clubID);
    this.LogTakeJobEvent(clubID);
  }

  public void TakeJob(short clubId)
  {
    Game.instance.TakeClubJobOffer(clubId);
    this.RemoveActiveApplications(clubId);
    this.ApplicationLimitDate = Game.instance.CurrentDate.AddMonths(3);
    EventManager.Instance.Trigger<OnTakeJobEvent>(new OnTakeJobEvent(clubId));
  }

  public void LogTakeJobEvent(short clubId, int goldAmount = 0)
  {
    Club club = Game.clubData(clubId);
    AnalyticsController.LogEvent("clubTakeOver", new Dictionary<string, string>()
    {
      {
        nameof (goldAmount),
        goldAmount.ToString()
      },
      {
        "leagueName",
        club.League.Name
      },
      {
        "teamName",
        club.Name
      },
      {
        "saveID",
        Save.saveUID
      }
    });
  }

  public void RemoveActiveApplications(short clubId)
  {
    this.AppliedClubs.Remove((int) clubId);
    this.JobsOfferedToUser.Remove((int) clubId);
  }
}
