// Decompiled with JetBrains decompiler
// Type: ManagerTraitsController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

#nullable disable
public class ManagerTraitsController : MonoBehaviour
{
  private ManagerTraitData traitToPurchase;

  public static ManagerTraitsController Instance { get; private set; }

  public ManagerTraitDataCollection TraitData { get; private set; }

  private void Awake()
  {
    if ((Object) ManagerTraitsController.Instance == (Object) null)
    {
      ManagerTraitsController.Instance = this;
      this.TraitData = Resources.Load<ManagerTraitDataCollection>("Manager Trait Data Collection");
    }
    else
      Object.Destroy((Object) this.gameObject);
  }

  public ManagerTraitData GetTraitData(TraitId traitId)
  {
    for (int index = 0; index < this.TraitData.TraitDatas.Count; ++index)
    {
      if (this.TraitData.TraitDatas[index].TraitId == traitId)
        return this.TraitData.TraitDatas[index];
    }
    return (ManagerTraitData) null;
  }

  public bool TraitIsAvailable(ManagerTraitData traitData, int level)
  {
    foreach (ManagerTraitLevelUnlockData traitLevelUnlockData in traitData.GetLevelData(level).TraitsNeededToUnlock)
    {
      if (!this.UserHasTraitAndLevel(traitLevelUnlockData.TraitId, traitLevelUnlockData.Level))
        return false;
    }
    return true;
  }

  public bool UserHasTrait(TraitId traitId)
  {
    for (int index = 0; index < Game.instance.UserManagerTraits.Count; ++index)
    {
      if (Game.instance.UserManagerTraits[index].TraitId == traitId)
        return true;
    }
    return false;
  }

  public bool UserHasTraitAndLevel(TraitId traitId, int level)
  {
    for (int index = 0; index < Game.instance.UserManagerTraits.Count; ++index)
    {
      if (Game.instance.UserManagerTraits[index].TraitId == traitId)
        return Game.instance.UserManagerTraits[index].currentTraitLevel >= level;
    }
    return false;
  }

  public void AddTraitToUser(ManagerTraitData traitData)
  {
    UnlockedManagerTraitData managerTraitData = new UnlockedManagerTraitData(traitData);
    Game.instance.UserManagerTraits.Add(managerTraitData);
    CrashReportLogging.Log($"ManagerTraits - Trait added with Id: {traitData.TraitId}");
  }

  public bool TryGetTrait(TraitId traitId, out UnlockedManagerTraitData trait)
  {
    trait = (UnlockedManagerTraitData) null;
    for (int index = 0; index < Game.instance.UserManagerTraits.Count; ++index)
    {
      if (Game.instance.UserManagerTraits[index].TraitId == traitId)
      {
        trait = Game.instance.UserManagerTraits[index];
        return true;
      }
    }
    return false;
  }

  public void TryPurchaseTrait(ManagerTraitData traitData, int cost)
  {
    this.traitToPurchase = traitData;
    UI.GetInstance().ShowGenericLoading();
    new AjaxRequest().PostAsync(new Dictionary<string, object>()
    {
      {
        "managerPoints",
        (object) cost
      }
    }, new AjaxRequestUnityWebRequestCallback(this.PurchaseManagerTraitCallBack), AjaxRequest.DataTitles.PurchaseManagerTrait);
  }

  private void PurchaseManagerTraitCallBack(UnityWebRequest response)
  {
    if (string.IsNullOrEmpty(response.error))
    {
      int num1 = (int) JObject.Parse(response.downloadHandler.text)["ManagerPoints"];
      CustomerDataController.Instance.SetManagerTraitPointsAmount(num1);
      ManagerTraitData traitToPurchase = this.traitToPurchase;
      UnlockedManagerTraitData trait;
      int num2 = this.TryGetTrait(traitToPurchase.TraitId, out trait) ? 1 : 0;
      int level = num2 != 0 ? trait.NextLevel : 1;
      int cost = traitToPurchase.GetLevelData(level).Cost;
      bool flag = false;
      if (num2 != 0)
      {
        if (!trait.AtMaxLevel)
        {
          trait.IncreaseTraitLevel();
          flag = true;
        }
      }
      else
      {
        this.AddTraitToUser(traitToPurchase);
        flag = true;
      }
      if (flag)
      {
        AnalyticsController.TrackManagerTraitEvent(traitToPurchase.TraitId.ToString(), level);
        EventManager.Instance.Trigger<OnMangerTraitPurchasedEvent>(new OnMangerTraitPurchasedEvent(traitToPurchase, level));
        Save.SaveData();
      }
    }
    UI.GetInstance().HideGenericLoading();
  }
}
