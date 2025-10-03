// Decompiled with JetBrains decompiler
// Type: HallOfFameData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class HallOfFameData
{
  public static List<HallOfFameData.ClubManagerData> GetClubDataForTopManagers(
    out HallOfFameData.ClubManagerData userManagerData)
  {
    userManagerData = (HallOfFameData.ClubManagerData) null;
    List<HallOfFameData.ClubManagerData> dataForTopManagers = new List<HallOfFameData.ClubManagerData>();
    Dictionary<int, ManagerData> managerDataList = Game.instance.ManagerController.ManagerDataList;
    for (int key = 0; key < managerDataList.Count; ++key)
    {
      if (managerDataList[key].Status != ManagerStatus.Retired)
      {
        HallOfFameData.ClubManagerData clubDataForManager = HallOfFameData.GetClubDataForManager(managerDataList[key]);
        if (clubDataForManager != null)
          dataForTopManagers.Add(clubDataForManager);
      }
    }
    dataForTopManagers.Sort((Comparison<HallOfFameData.ClubManagerData>) ((a, b) => HallOfFameData.Sort(a, b)));
    for (int index = 0; index < dataForTopManagers.Count; ++index)
    {
      dataForTopManagers[index].HallOfFameRanking = index + 1;
      if (dataForTopManagers[index].IsUserClub)
        userManagerData = dataForTopManagers[index];
    }
    return dataForTopManagers;
  }

  private static int Sort(HallOfFameData.ClubManagerData a, HallOfFameData.ClubManagerData b)
  {
    int num = b.ManagerData.Rating.CompareTo(a.ManagerData.Rating);
    if (num == 0)
      num = b.ClubData.AverageRating.CompareTo(a.ClubData.AverageRating);
    return num;
  }

  private static HallOfFameData.ClubManagerData GetClubDataForManager(ManagerData managerData)
  {
    HallOfFameData.ClubManagerData clubDataForManager = (HallOfFameData.ClubManagerData) null;
    if (managerData.ClubId != (short) -1)
    {
      Club clubData = Game.clubData(managerData.ClubId);
      if (clubData != null)
      {
        bool isUserClub = (int) clubData.ID == (int) Game.instance.CurrentManagedClubId;
        clubDataForManager = new HallOfFameData.ClubManagerData(managerData, clubData, true, isUserClub);
        if (isUserClub)
        {
          ManagerBadge managerBadge = ManagerList.GetManagerBadge(0);
          clubDataForManager.ManagerData.Rating = (byte) ((uint) managerBadge * 2U);
        }
      }
    }
    return clubDataForManager;
  }

  public class ClubManagerData
  {
    public ManagerData ManagerData { get; }

    public Club ClubData { get; }

    public bool ManagerHasClub { get; }

    public bool IsUserClub { get; }

    public string LevelName { get; }

    public Sprite LevelBadge { get; }

    public int HallOfFameRanking { get; set; }

    public ClubManagerData(ManagerData managerData, Club clubData, bool hasClub, bool isUserClub)
    {
      this.ManagerData = managerData;
      this.ClubData = clubData;
      this.ManagerHasClub = hasClub;
      this.IsUserClub = isUserClub;
      ManagerBadge managerBadge = ManagerList.GetManagerBadge(this.ManagerData.Id);
      this.LevelName = managerBadge.GetTranslation();
      this.LevelBadge = managerBadge.GetSprite();
      this.HallOfFameRanking = -1;
    }
  }
}
