// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.ModalHierarchy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace SMSeries.UI;

[Serializable]
public class ModalHierarchy
{
  public const string Spotlight = "Spotlight";
  public const string CrossPromo = "CrossPromo";
  public const string Sale = "Sale";
  public const string NewUserSale = "NewUserSale";
  public const string SeasonalSale = "SeasonalSale";
  public static bool ShownOnLaunch = false;
  public static DateTime LastModalDisplayTime = DateTime.UtcNow;
  public bool ShowOnLaunch;
  public int CooldownSeconds;
  public List<ModalHierarchy.ModalHierarchyEntry> Modals = new List<ModalHierarchy.ModalHierarchyEntry>();

  public static void LaunchModalFromHierarchyIfRequired()
  {
    ModalHierarchy json = RemoteConfig.GetJSON<ModalHierarchy>(RemoteKeys.ModalConfig, "{\"ShowOnLaunch\":false,\"CooldownSeconds\":600,\"Modals\":[]}");
    if (((ModalHierarchy.ShownOnLaunch ? 0 : (json.ShowOnLaunch ? 1 : 0)) | ((DateTime.UtcNow - ModalHierarchy.LastModalDisplayTime).TotalSeconds > (double) json.CooldownSeconds ? 1 : 0)) == 0)
      return;
    string newModalName = "";
    for (int index = json.Modals.Count - 1; index >= 0; --index)
    {
      ModalHierarchy.ModalHierarchyEntry modal = json.Modals[index];
      if (modal.IsActive && ModalHierarchy.IsModalEligible(modal.Name, out newModalName))
        modal.Name = newModalName;
      else
        json.Modals.RemoveAt(index);
    }
    if (json.Modals.Count > 0)
    {
      json.Modals.Shuffle<ModalHierarchy.ModalHierarchyEntry>();
      ModalHierarchy.LaunchModal(json.Modals[0].Name);
      ModalHierarchy.LastModalDisplayTime = DateTime.UtcNow;
    }
    ModalHierarchy.ShownOnLaunch = true;
  }

  private static bool IsModalEligible(string modalName, out string newModalName)
  {
    newModalName = modalName;
    bool flag;
    switch (modalName)
    {
      case "CrossPromo":
        flag = CrossPromoModal.ShouldModalTrigger();
        break;
      case "Spotlight":
        flag = SpotlightRefreshModal.ShouldModalTrigger();
        break;
      case "Sale":
        flag = ModalHierarchy.IsSaleModalEligible(out newModalName);
        break;
      default:
        flag = false;
        break;
    }
    return flag;
  }

  private static bool IsSaleModalEligible(out string modalName)
  {
    if (NewUserSaleData.ShouldModalTrigger())
    {
      modalName = "NewUserSale";
      return true;
    }
    if (SeasonalShopOfferData.ShouldModalTrigger())
    {
      modalName = "SeasonalSale";
      return true;
    }
    modalName = "";
    return false;
  }

  private static void LaunchModal(string modalName)
  {
    switch (modalName)
    {
      case "CrossPromo":
        ModalController.Instance().ShowCrossPromoModal();
        break;
      case "NewUserSale":
        ModalController.Instance().ShowNewUserSaleModal();
        break;
      case "SeasonalSale":
        SeasonalShopOfferData shopOfferData = SeasonalShopOfferData.GetShopOfferData();
        ModalController.Instance().ShowSeasonalShopOfferModal(shopOfferData.ModalName);
        break;
      case "Spotlight":
        ModalController.Instance().ShowSpotlightRefreshModal();
        break;
    }
  }

  [Serializable]
  public class ModalHierarchyEntry
  {
    public string Name;
    public bool IsActive;
  }
}
