// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.International.InternationalJobOffersModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.UI.Shop;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace SMSeries.UI.International;

public class InternationalJobOffersModal : MonoBehaviour
{
  [SerializeField]
  private List<InternationalJobOffersPanel> jobOffersPanels;
  [SerializeField]
  private InternationalJobOffersPanel premiumOfferPanel;
  [Header("Ultimate Edition Product")]
  [SerializeField]
  private Transform advertParent;
  [SerializeField]
  private VIPProductPanel VIPProductPanel;
  private List<InternationalTeam> jobOffers;
  private InternationalTeam premiumOffer;

  private void Awake()
  {
    this.jobOffers = Game.instance.InternationalController.ManagerController.CurrentJobOffers;
    this.premiumOffer = Game.instance.InternationalController.ManagerController.CurrentPremiumJobOffer;
    this.PopulateShopOfferPanel();
    this.PopulateJobOfferPanels();
    this.PopulatePremiumOfferPanel();
    this.SendOffersAnalyticEvent();
  }

  private void OnEnable() => Save.OnSaveSuccess += new System.Action(this.CloseModal);

  private void OnDisable() => Save.OnSaveSuccess -= new System.Action(this.CloseModal);

  private void CloseModal() => ModalController.Instance().CloseAllModals();

  private void PopulateShopOfferPanel()
  {
    bool isVipUser = CustomerDataController.Instance.IsVIPUser;
    if (!isVipUser)
      this.VIPProductPanel.PopulateProduct();
    this.advertParent.gameObject.SetActive(!isVipUser);
  }

  private void PopulateShopOfferPanelOnClick()
  {
    ModalController.Instance().ShowShopModal(ShopModalController.ScreenTypes.Front);
  }

  private void PopulateJobOfferPanels()
  {
    for (int index = 0; index < this.jobOffersPanels.Count; ++index)
    {
      if (index < this.jobOffers.Count)
        this.jobOffersPanels[index].Populate(this.jobOffers[index]);
      else
        this.jobOffersPanels[index].gameObject.SetActive(false);
    }
  }

  private void PopulatePremiumOfferPanel()
  {
    if (this.premiumOffer == null)
      this.premiumOffer = Game.instance.InternationalController.ManagerController.CurrentPremiumJobOffer;
    this.premiumOfferPanel.Populate(this.premiumOffer);
  }

  private void SendOffersAnalyticEvent()
  {
    string str = "";
    foreach (InternationalTeam jobOffer in this.jobOffers)
      str = $"{str}{jobOffer.Name}:";
    AnalyticsController.LogEvent("visitJobOffer", "offers", str + this.premiumOffer.Name);
  }
}
