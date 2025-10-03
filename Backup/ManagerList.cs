// Decompiled with JetBrains decompiler
// Type: ManagerList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
public class ManagerList
{
  public static string GetName(int Id)
  {
    if (Id == 0)
      return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName;
    ManagerData managerData;
    return Game.instance.ManagerController.ManagerDataList.TryGetValue(Id, out managerData) ? managerData.Name : Translation.GetText("vacant-manager");
  }

  public static string GetSurname(int Id)
  {
    if (Id == 0)
      return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName;
    ManagerData managerData;
    return Game.instance.ManagerController.ManagerDataList.TryGetValue(Id, out managerData) ? managerData.Surname : Translation.GetText("vacant-manager");
  }

  public static DateTime GetCurrentJobStartDate(int managerId)
  {
    return Game.instance.ManagerController.ManagerDataList[managerId].StartDate;
  }

  public static int GetRating(int managerId)
  {
    ManagerData managerData;
    return Game.instance.ManagerController.ManagerDataList.TryGetValue(managerId, out managerData) ? (int) managerData.Rating : 0;
  }

  public static int GetWeeksAtClub(int managerId)
  {
    return Game.instance.ManagerController.ManagerDataList[managerId].WeeksAtClub;
  }

  public static ManagerStatus GetManagerStatus(int managerId)
  {
    return Game.instance.ManagerController.ManagerDataList[managerId].Status;
  }

  public static ManagerBadge GetManagerBadge(int managerId)
  {
    if (managerId == 0)
      return CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.CurManagerBadge;
    int num = (int) Mathf.Round((float) ManagerList.GetRating(managerId));
    return num > 5 ? (num <= 8 ? ManagerBadge.Elite : (num == 9 ? ManagerBadge.WorldClass : ManagerBadge.Legend)) : (num <= 0 ? ManagerBadge.None : ManagerBadge.Professional);
  }

  public static void Init()
  {
    foreach (int key in Game.instance.ManagerController.ManagerDataList.Keys)
      Game.instance.ManagerController.ManagerDataList[key].Init(key);
  }
}
