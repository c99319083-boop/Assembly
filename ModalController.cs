// Decompiled with JetBrains decompiler
// Type: ModalController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using SMSeries.CreateClub.UI;
using SMSeries.Publishing.FreeGiftEvents;
using SMSeries.Publishing.PromoEvents;
using SMSeries.UI;
using SMSeries.UI.International;
using SMSeries.UI.MainMenu;
using SMSeries.UI.MatchDay;
using SMSeries.UI.MatchScreens.MatchReport;
using SMSeries.UI.Publishing;
using SMSeries.UI.Shop;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

#nullable disable
public class ModalController : MonoBehaviour
{
  private static ModalController instance;
  public GameObject activeModalPanel;
  public List<GameObject> activeModals = new List<GameObject>();
  private int numModals;
  private bool allowBackgroundClick;

  public bool IsModalDisplayed => this.numModals > 0;

  public static ModalController Instance()
  {
    if ((UnityEngine.Object) ModalController.instance == (UnityEngine.Object) null)
      global::UI.GetInstance().CheckForOverlayElement(Constants.OverlayElement.MODAL_CONTROLLER);
    if ((UnityEngine.Object) ModalController.instance == (UnityEngine.Object) null)
      ModalController.instance = UnityEngine.Object.FindObjectOfType(typeof (ModalController)) as ModalController;
    return ModalController.instance;
  }

  public T GetActiveModal<T>()
  {
    for (int index = 0; index < this.activeModals.Count; ++index)
    {
      T component;
      if (this.activeModals[index].TryGetComponent<T>(out component))
        return component;
    }
    return default (T);
  }

  private void ShowModalPanel()
  {
    RectTransform parent = (RectTransform) this.transform.parent;
    if ((UnityEngine.Object) parent.Find("ScreenHolderMatch") != (UnityEngine.Object) null)
      parent = parent.Find("ScreenHolderMatch").GetComponent<RectTransform>();
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.transform.Find("ModalPanel").gameObject, (Transform) parent, false);
    gameObject.SetActive(true);
    gameObject.transform.GetComponent<RectTransform>().StretchToParent();
    gameObject.GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickModalBackground));
    this.activeModalPanel = gameObject;
  }

  private void OnClickModalBackground()
  {
    if (!this.allowBackgroundClick)
      return;
    this.CloseModal();
  }

  public GameObject DisplayModal(GameObject modalPrefab)
  {
    BackButtonAction.ResetBackBtnFunction();
    bool flag = false;
    if (this.numModals++ == 0)
    {
      flag = true;
      this.ShowModalPanel();
    }
    Transform transform1 = this.activeModalPanel.transform;
    Transform parent = this.activeModalPanel.transform.Find("Content");
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(modalPrefab, parent, false);
    Modal component1 = gameObject.GetComponent<Modal>();
    if (flag)
      EventManager.Instance.Trigger<OnModalPanelCreatedEvent>(new OnModalPanelCreatedEvent(component1));
    EventManager.Instance.Trigger<OnModalOpenedEvent>(new OnModalOpenedEvent(component1));
    EventManager.Instance.Trigger<OnModalOpenedEvent>(new OnModalOpenedEvent(component1));
    AnalyticsController.LogEvent("showModal", "modalName", modalPrefab.name);
    gameObject.transform.GetComponent<RectTransform>().StretchToParent();
    this.ToggleBackgroundClick(component1);
    AudioController.Instance.PlayModalShow();
    if ((UnityEngine.Object) gameObject.transform.Find("TopPanel") != (UnityEngine.Object) null)
    {
      Transform transform2 = gameObject.transform.Find("TopPanel/CloseBtn");
      if ((UnityEngine.Object) transform2 != (UnityEngine.Object) null)
      {
        transform2.GetComponent<Button>().onClick.RemoveAllListeners();
        transform2.GetComponent<Button>().onClick.AddListener(new UnityAction(this.CloseModal));
      }
    }
    this.activeModals.Add(gameObject);
    if (!gameObject.TryGetComponent<Button>(out Button _))
      gameObject.AddComponent<Button>().transition = Selectable.Transition.None;
    if (global::UI.GetInstance().isUltraThinScreen)
    {
      RectTransform component2 = gameObject.GetComponent<RectTransform>();
      component2.offsetMin = new Vector2(global::UI.GetInstance().screenMargin + component2.offsetMin.x, component2.offsetMin.y);
      component2.offsetMax = new Vector2((float) -((double) global::UI.GetInstance().screenMargin - (double) component2.offsetMax.x), component2.offsetMax.y);
    }
    this.DisableModalsInStack(component1);
    return gameObject;
  }

  private void ToggleBackgroundClick(Modal modal)
  {
    if ((UnityEngine.Object) modal != (UnityEngine.Object) null)
      this.allowBackgroundClick = modal.AllowBackgroundClickClose;
    else
      this.allowBackgroundClick = false;
  }

  private void DisableModalsInStack(Modal modal)
  {
    if (!((UnityEngine.Object) modal != (UnityEngine.Object) null) || modal.IgnoreModalStackOptimisation)
      return;
    for (int index = 0; index < this.activeModals.Count; ++index)
    {
      CanvasGroup component;
      if (index < this.activeModals.Count - 1 && this.activeModals[index].TryGetComponent<CanvasGroup>(out component))
        component.alpha = 0.0f;
    }
  }

  public bool IsModalActive(string modalName)
  {
    if (this.activeModals.Count > 0)
    {
      for (int index = 0; index < this.activeModals.Count; ++index)
      {
        if ((UnityEngine.Object) this.activeModals[index] != (UnityEngine.Object) null && this.activeModals[index].name == modalName)
          return true;
      }
    }
    return false;
  }

  public void CloseAllModals()
  {
    CrashReportLogging.LogToConsole("CloseAllModals()");
    while (this.activeModals.Count > 0)
    {
      GameObject activeModal = this.activeModals[this.numModals - 1];
      Modal component = activeModal.GetComponent<Modal>();
      this.activeModals.RemoveAt(this.numModals - 1);
      UnityEngine.Object.Destroy((UnityEngine.Object) activeModal);
      --this.numModals;
      if (this.numModals == 0)
      {
        EventManager.Instance.Trigger<OnModalPanelDestroyedEvent>(new OnModalPanelDestroyedEvent(component));
        UnityEngine.Object.Destroy((UnityEngine.Object) this.activeModalPanel);
      }
    }
  }

  public void CloseModal() => this.CloseModal(this.activeModals.Count - 1);

  public void CloseModal(string modalName)
  {
    for (int index = 0; index < this.activeModals.Count; ++index)
    {
      if (this.activeModals[index].name == modalName)
      {
        this.CloseModal(index);
        break;
      }
    }
  }

  private void CloseModal(int index)
  {
    if (this.activeModals.Count <= 0)
      return;
    GameObject activeModal = this.activeModals[index];
    Modal component1 = activeModal.GetComponent<Modal>();
    this.activeModals.RemoveAt(index);
    UnityEngine.Object.Destroy((UnityEngine.Object) activeModal);
    --this.numModals;
    if (this.numModals == 0)
    {
      EventManager.Instance.Trigger<OnModalPanelDestroyedEvent>(new OnModalPanelDestroyedEvent(component1));
      UnityEngine.Object.Destroy((UnityEngine.Object) this.activeModalPanel);
    }
    else if (this.activeModals[this.numModals - 1].name.ToLower().Contains("ShopModal"))
      this.activeModals[this.numModals - 1].SetActive(true);
    if (this.activeModals.Count <= 0)
      return;
    List<GameObject> activeModals1 = this.activeModals;
    CanvasGroup component2;
    if (activeModals1[activeModals1.Count - 1].TryGetComponent<CanvasGroup>(out component2))
      component2.alpha = 1f;
    List<GameObject> activeModals2 = this.activeModals;
    this.ToggleBackgroundClick(activeModals2[activeModals2.Count - 1].GetComponent<Modal>());
  }

  public void ToggleActiveModalRaycast(bool raycast)
  {
    if (!((UnityEngine.Object) this.activeModalPanel != (UnityEngine.Object) null))
      return;
    this.activeModalPanel.GetComponent<Image>().raycastTarget = raycast;
  }

  public void ConfirmCloseApp()
  {
    this.ShowConfirmModal(Translation.GetText("exit"), $"{Translation.GetText("exit")}\n\n{Translation.GetText("are-you-sure")}", new System.Action(Application.Quit));
  }

  public void ConfirmBackToMainMenu()
  {
    this.ShowConfirmModal(Translation.GetText("exit"), $"{Translation.GetText("exit")}\n\n{Translation.GetText("are-you-sure")}", new System.Action(App.instance.ExitGame));
  }

  [ContextMenu("Show Social Channel Modal")]
  public void ShowSocialChannelModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SocialChannel_Modal"));
  }

  [ContextMenu("Show Cross Promo Modal")]
  public async void ShowCrossPromoModal()
  {
    await PromotionData.CachePromotionAssets();
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("CrossPromo_Modal"));
  }

  [ContextMenu("Show Promotional Event Modal")]
  public async void ShowPromoEventModal()
  {
    PromoEvent promoEvent = (await PromoEventConfig.GetEventData()).Result;
    PromoEventProgress result;
    if (promoEvent.HasProgression)
      result = (await PromoEventsController.GetEventProgress(promoEvent.ID)).Result;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>(promoEvent.HasProgression ? "PromotionEvent_Modal" : "PromotionEvent_NoProgress_Modal")).GetComponent<PromotionEventModal>().Populate(promoEvent, result);
    promoEvent = (PromoEvent) null;
  }

  [ContextMenu("Show New User Starter Pack Claim Modal")]
  public void ShowNewUserStarterPackClaimModal(int creditsClaimed, int boostsClaimed)
  {
    this.DisplayModal((GameObject) UnityEngine.Resources.Load("Modals/NewUserStarterPackClaimModal")).GetComponent<NewUserStarterPackClaimModal>().PopulateModal(creditsClaimed, boostsClaimed);
  }

  public void ShowDataDeletionModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataDeletion_Modal"));
  }

  public void ShowDataRequestModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataRequest_Modal"));
  }

  public void ShowManagerHandbookModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ManagerHandbook_Modal"));
  }

  [ContextMenu("Show Spotlight Refresh Modal")]
  public void ShowSpotlightRefreshModal()
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    SpotlightRefreshModal.modalActive = true;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SpotlightRefresh_Modal"));
  }

  [ContextMenu("Show UE Purchased Modal")]
  public void ShowUEPurchaseModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("UltimateEditionConfirm_Modal"));
  }

  [ContextMenu("Show UE Info Modal")]
  public void ShowUEInfoModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("UltimateEditionDetail_Modal"));
  }

  public void ShowSeasonalShopOfferModal(string modalName)
  {
    GameObject modalPrefab = UnityEngine.Resources.Load<GameObject>(modalName);
    if ((UnityEngine.Object) modalPrefab == (UnityEngine.Object) null)
      modalPrefab = UnityEngine.Resources.Load<GameObject>("DefaultShopOffer_Modal");
    this.DisplayModal(modalPrefab);
  }

  [ContextMenu("Show New User Sale Modal")]
  public void ShowNewUserSaleModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("NewUserSale_Modal"));
  }

  [ContextMenu("Show Starting Balance Modal")]
  public void ShowStartingBalanceModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("StartingBalance_Modal"));
  }

  [ContextMenu("Show Discord PopUp Modal")]
  public void ShowDiscordPopUpModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DiscordPopUp_Modal"));
  }

  [ContextMenu("Show International Job Offers Modal")]
  public void ShowInternationalJobOffersModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("International_JobOffers_Modal"));
  }

  public void ShowLoanOfferModal(PlayerData playerData)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoanOffer_Modal")).GetComponent<LoanOfferModal>().Populate(playerData);
  }

  public void ShowLoanResponseModal(PlayerData playerData, LoanBid loanBid)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoanResponse_Modal")).GetComponent<LoanResponseModal>().Populate(playerData, loanBid);
  }

  [ContextMenu("Show Loan To Buy Modal")]
  public void ShowLoanToBuyModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoantoBuy_Modal"));
  }

  public void ShowLoanTerminationModal(PlayerData playerData)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoanTermination_Modal")).GetComponent<TerminateLoanModal>().Populate(playerData);
  }

  public void ShowOfferContractModal(PlayerData playerData)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("OfferContract_Modal")).GetComponent<OfferContractModal>().Populate(playerData);
  }

  public void ShowContractResultModal(PlayerData playerData, bool successfulResult)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ContractResultPanel")).GetComponent<ContractResultPanel>().Populate(playerData, successfulResult);
  }

  [ContextMenu("Show Manager Creation Modal")]
  public void ShowManagerCreationModal()
  {
    global::UI.GetInstance().ShowGenericLoading();
    SceneManager.LoadSceneAsync("ManagerCreation", LoadSceneMode.Additive).completed += new Action<AsyncOperation>(this.OnManagerCreationSceneLoaded);
  }

  private void OnManagerCreationSceneLoaded(AsyncOperation asyncOperation)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ManagerCreation_Modal"));
    global::UI.GetInstance().HideGenericLoading();
  }

  [ContextMenu("Show Nationality Select Modal")]
  public NationalityModal ShowNationalitySelectModal()
  {
    return this.DisplayModal((GameObject) UnityEngine.Resources.Load("SearchPlayerNationality_Modal")).GetComponent<NationalityModal>();
  }

  public void ShowBoostSquadModal(List<int> playerIDs = null)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("BoostSquad_Modal"));
    BoostSquadModal.Instance.PopulateModal(playerIDs);
  }

  [ContextMenu("Show Formation Select Modal")]
  public void ShowFormationSelectModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TacticsFormations_Modal"));
  }

  [ContextMenu("Show Team Instructions Modal")]
  public void ShowTeamInstructionsModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TacticsInstructions_Modal"));
  }

  [ContextMenu("Show Team Roles Modal")]
  public void ShowTeamRolesSelectModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>(TacticsController.IsMatchTactics ? "TacticsPlayerRoles_MatchEngine_Modal" : "TacticsPlayerRoles_Modal"));
  }

  public void ShowSaveFormationModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SaveTactics_Modal"));
  }

  [ContextMenu("Show PreSeason Competition Modal")]
  public void ShowPreSeasonCompModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PreSeasonComp_Modal"));
  }

  [ContextMenu("Show International Squad Selection Modal")]
  public void ShowInternationalSquadSelectionModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("International_SquadSelection_Modal"));
  }

  [ContextMenu("Show Investor Modal")]
  public void ShowInvestorObjectivesModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Investor_Modal"));
  }

  [ContextMenu("Show Daily Login Modal")]
  public void ShowDailyLoginModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DailyLogin_Modal"));
  }

  public void ShowPreSeasonCompetitionStatusModal(bool firstTime)
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PreSeasonCompStats_Modal")).GetComponent<PreSeasonCompStatsModal>().Show(firstTime);
  }

  public void ShowCompetitionWinnersModal(
    eCompetitionType competitionType,
    int rewardPrizeMoney,
    CompetitionID competitionID = CompetitionID.None)
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("CompetitionWinners_Modal")).GetComponent<CompetitionWinnersModal>().Populate(competitionType, rewardPrizeMoney, competitionID);
  }

  public void ShowSquadNumberModalForNextMatch()
  {
    List<int> lineup = new List<int>();
    for (int index = 0; index < Game.instance.CurrentManagedClub.currentTactics.lineUp.Length; ++index)
    {
      int playerId = Game.instance.CurrentManagedClub.currentTactics.lineUp[index];
      if (playerId != -1 && Game.playerData(playerId).SquadNo == (byte) 0)
        lineup.Add(playerId);
    }
    this.ShowSquadNumberModal(lineup: lineup);
  }

  public void ShowSquadNumberModal(int playerFromInbox = -1, List<int> lineup = null)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SquadNumber_Modal")).GetComponent<SquadNumberModal>().Populate(playerFromInbox, lineup);
  }

  [ContextMenu("Show Language Modal")]
  public void ShowLanguageModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Language_Modal"));
  }

  public ConfirmModal ShowConfirmModal(
    string title,
    string message,
    System.Action confirmOnclick,
    string btnText = "")
  {
    ConfirmModal component = this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Confirm_Modal")).GetComponent<ConfirmModal>();
    component.Populate(title, message, confirmOnclick, btnText);
    return component;
  }

  public ConfirmModal ShowConfirmModal(
    string title,
    string message,
    System.Action onClickConfirm,
    System.Action onClickCancel,
    string btnText = "")
  {
    ConfirmModal component = this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Confirm_Modal")).GetComponent<ConfirmModal>();
    component.Populate(title, message, onClickConfirm, onClickCancel, btnText);
    return component;
  }

  public void ShowInternationalJobConfirmModal(
    InternationalTeam internationalTeam,
    string message,
    System.Action confirmOnclick)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("International_ConfirmJob_Modal")).GetComponent<InternationalConfirmJobModal>().Populate(internationalTeam, message, confirmOnclick);
  }

  public void ShowAutomatedErrorModal(Action<string> onClickConfirm, System.Action onClickCancel)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("AutomatedError_Modal")).GetComponent<AutomatedErrorModal>().Populate(onClickConfirm, onClickCancel);
  }

  public void ShowSaveLoadModal(bool isLoadGame, SaveType saveType)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoadSave_Modal")).GetComponent<SaveLoadModal>().Populate(saveType, isLoadGame);
  }

  [ContextMenu("Show Enjoyment Modal")]
  public void ShowEnjoymentModal() => this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Enjoy_Modal"));

  [ContextMenu("Show Improve Modal")]
  public void ShowImproveModal() => this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Improve_Modal"));

  [ContextMenu("Show Feedback Modal")]
  public void ShowFeedbackModal()
  {
    ReviewController.Instance.ResetReviewData();
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Feedback_Modal"));
  }

  public void ShowShopModal(ShopModalController.ScreenTypes screen)
  {
    if (!Save.SaveSlotLoaded)
      return;
    if ((UnityEngine.Object) ShopModalController.Instance != (UnityEngine.Object) null)
    {
      int index1 = -1;
      for (int index2 = 0; index2 < this.activeModals.Count; ++index2)
      {
        if (this.activeModals[index2].name == "ShopModal")
        {
          index1 = index2;
          break;
        }
      }
      if (index1 >= 0)
      {
        GameObject activeModal = this.activeModals[index1];
        this.activeModals.RemoveAt(index1);
        this.activeModals.Add(activeModal);
        activeModal.transform.SetAsLastSibling();
        activeModal.GetComponent<CanvasGroup>().alpha = 1f;
      }
      ShopModalController.Instance.DrawShopScreen(screen);
    }
    else
    {
      GameObject gameObject = this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Modals/ShopScreenModal"));
      gameObject.name = "ShopModal";
      gameObject.GetComponent<ShopModalController>().DrawShopScreen(screen);
    }
  }

  [ContextMenu("Show Consume Cash Token Modal")]
  public void ShowConsumeCashTokenModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ConsumeCashToken_Modal"));
  }

  public void ShowSettingsModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Settings_Modal")).name = "SettingsModal";
  }

  public void ShowHelpModal(string defaultErrorMessage = "")
  {
    (!((UnityEngine.Object) GameObject.Find("SubmitBug_Modal(Clone)") == (UnityEngine.Object) null) ? GameObject.Find("SubmitBug_Modal(Clone)") : this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SubmitBug_Modal"))).GetComponent<Help>().Init(defaultErrorMessage);
  }

  public CreateDataPackModal ShowCreateDataPackModal()
  {
    return this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataPackCreate_Modal")).GetComponent<CreateDataPackModal>();
  }

  public void ShowCreateDataPackInstructionsModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataPack_CreateInstructions_Modal"));
  }

  public void ShowReportDataPackModal(DataPackMetaData metaData)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataPackReport_Modal")).GetComponent<ReportDataPackModal>().Draw(metaData);
  }

  [ContextMenu("Show News Feed Modal")]
  public void ShowNewsFeedModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("NewsFeed_Modal"));
  }

  [ContextMenu("Show Username Change Modal")]
  public void ShowSettingsNameChangeModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ChangeName_Modal"));
  }

  public void ShowUserProfileCreateModal(bool startGame)
  {
    GameObject modalPrefab = UnityEngine.Resources.Load<GameObject>("Modals/UsernameModal");
    UserProfileCreateModal.StartOfGame = startGame;
    this.DisplayModal(modalPrefab);
  }

  [ContextMenu("Show Terms Modal")]
  public void ShowTermsModal()
  {
    UnityEngine.Object.Instantiate<GameObject>(UnityEngine.Resources.Load<GameObject>("Terms_Modal"), GameObject.Find("OverlayCanvas").transform, false);
  }

  public void ShowTransferBidsModal(PlayerData data)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TransferBid_Modal")).GetComponent<LiveBidController>().Populate(data);
  }

  public void ShowUnableToBidModal(PlayerData data)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TransferUnavailable_Modal")).GetComponent<UnableToBidModal>().Populate(data);
  }

  public void ShowReceivedTransferBidsModal(PlayerData data, List<AuctionBid> bids)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TransferBidReceived_Modal")).GetComponent<LiveBidsReceivedController>().Populate(data, bids);
  }

  public void ShowInsufficientInGameCurrencyModal(
    CurrencyType currencyType,
    int cost = 0,
    bool disableShop = false)
  {
    if (currencyType == CurrencyType.Cash && CustomerDataController.Instance.CashTokenBalance > 0)
      this.ShowConsumeCashTokenModal();
    else
      this.DisplayModal(UnityEngine.Resources.Load<GameObject>("InsufficientFunds_Modal")).GetComponent<InsufficientFundsModal>().Populate(currencyType, cost, disableShop);
  }

  public void ShowMoveToFirstTeamModal(int selectedPlayer)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("SquadSelection_Modal")).GetComponent<MoveToFirstTeamModal>().Populate(selectedPlayer);
  }

  public void ShowRewardedVideoPackModal(RewardVideoType rewardType)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Modals/BonusModal")).GetComponent<FreeBonusScreen>().SetNewFreePackRewardVideoDate(rewardType);
  }

  public void ShowFreeBonusModal(int packID)
  {
    bool flag = false;
    if (App.instance.freePackState == App.PackState.PackAvailable || App.instance.freePackState == App.PackState.RewardVideoPackAvailable)
      flag = true;
    else if (App.instance.freePackState == App.PackState.WaitForNextPack)
    {
      if (packID == 3)
        flag = true;
      else
        Helpers.ShowToast(Translation.GetText("freepack-time").Replace("{n}", 4.ToString()));
    }
    if (!flag)
      return;
    GameObject gameObject = this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Modals/BonusModal"));
    if (!((UnityEngine.Object) gameObject != (UnityEngine.Object) null))
      return;
    gameObject.GetComponent<FreeBonusScreen>().OpenFreePack(packID);
  }

  public void ShowTeamModal(Fixture fixture, short teamID)
  {
    if (fixture.IsClubMode)
      this.ShowOppositionClubModal((int) teamID);
    else
      this.ShowInternationalTeamModal(Game.GetInternationalTeam((CountryAssociationID) teamID));
  }

  public void ShowOppositionClubModal(int clubID)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Opposition_Modal")).GetComponent<OppositionModal>().Populate(Game.clubData((short) clubID));
  }

  public void ShowInternationalTeamModal(InternationalTeam internationalTeam)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Opposition_Modal_International")).GetComponent<OppositionModal>().Populate(internationalTeam);
  }

  public void ShowPlayerProfileMatchModal(int playerId)
  {
    PlayerData playerData = Game.playerData(playerId);
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PlayerProfileMatch_Modal")).GetComponent<PlayerProfileScreen>().DisplayMatchOnlyView(playerData);
  }

  public void ShowPlayerProfileModal(int playerId, PlayerProfileBase.PlayerTabs selectedTab = PlayerProfileBase.PlayerTabs.Profile)
  {
    if (Game.playerData(playerId).IsRetired)
      return;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PlayerProfile_Modal_Desktop")).GetComponent<PlayerProfileScreen>().InitialisePlayerProfileScreen(playerId, selectedTab);
  }

  public void ShowPlayerProfileToolTipModal(BoostType boostType, int playerId)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PlayerProfileToolTip_Modal")).GetComponent<PlayerProfileToolTipController>().DrawBoostToolTip(boostType, playerId);
  }

  public void ShowTutorialModal(TutorialData data)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Modals/TutorialHolderPanel")).GetComponent<TutorialHolderPanel>().Populate(data);
  }

  [ContextMenu("Show Sacked Modal")]
  public void ShowSackedModal() => this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Sacked_Modal"));

  public void ShowMatchReportModal(Fixture fixture, bool isModal = true)
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.DisplayModal(isModal ? UnityEngine.Resources.Load<GameObject>("MatchReportScreen_Modal") : UnityEngine.Resources.Load<GameObject>("MatchReportScreen")).GetComponent<MatchReportScreen>().Populate(fixture);
  }

  public void ShowClubPickerToSelectOpponent(
    Continent continentID,
    List<short> omittedClubs,
    Action<short> clubSelectedClick)
  {
    this.DisplayModal((GameObject) UnityEngine.Resources.Load("ClubPicker_Modal")).GetComponent<ClubPickerModal>().ShowContinentClubPickerForModal(continentID, clubSelectedClick, omittedClubs);
  }

  public void ShowShopConfirm(
    string productID,
    string productName,
    long credits,
    Sprite sprite,
    Action<string> callback)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ConfirmPurchase_Modal")).GetComponent<ConfirmBuyModal>().Populate(productID, productName, credits, sprite, callback);
  }

  public void ShowTeamOfMonth(int month, eLeagueDataId leagueId, string SeasonID = "")
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TeamOfTheDuration_Modal")).GetComponent<TeamOfTheDurationModal>().PopulateTeamOfTheMonth(month, leagueId, SeasonID);
  }

  public void ShowTeamOfYear(eLeagueDataId leagueId)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TeamOfTheDuration_Modal")).GetComponent<TeamOfTheDurationModal>().PopulateTeamOfTheYear(leagueId);
  }

  public void ShowContinentalTeamOfYear(CompetitionID competitionId)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TeamOfTheDuration_Modal")).GetComponent<TeamOfTheDurationModal>().PopulateContinentalTeamOfTheYear(competitionId);
  }

  public void ShowXPModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LevelupModal")).GetComponent<LevelUpScreen>().ShowPostMatchScreen();
  }

  public void ShowLevelUpModal(int newLevel)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LevelupModal")).GetComponent<LevelUpScreen>().ShowLevelUpScreen(newLevel);
  }

  public void ShowDataPackModal(bool isClosable = true)
  {
    if ((bool) (UnityEngine.Object) GameObject.Find("DataPackModal"))
      return;
    GameObject gameObject = this.DisplayModal(UnityEngine.Resources.Load<GameObject>("DataPack_Modal"));
    gameObject.transform.name = "DataPackModal";
    gameObject.GetComponent<DataPackModal>().DrawDataPackModal(isClosable);
  }

  public void ShowDataPackOutOfDateModal()
  {
    string text = Translation.GetText("update-title");
    Dictionary<string, string> replacements = new Dictionary<string, string>()
    {
      {
        "Data Pack",
        Translation.GetText("datapack")
      }
    };
    string message = Translation.TemplateReplace($"{Translation.GetText("updated-squads")}\n\n{Translation.GetText("data-pack-out-of-date")}", replacements);
    string upper = Translation.GetText("choose-data-pack").ToUpper();
    System.Action confirmOnclick = (System.Action) (() =>
    {
      this.CloseModal();
      this.ShowDataPackModal();
    });
    this.ShowConfirmModal(text, message, confirmOnclick, upper).HideCloseButtons();
    AnalyticsController.LogEvent("visitDataPackOutOfDateModal");
  }

  public void ShowAwardNominationsModal(AwardType awardType, List<int> nominations, int winnerID)
  {
    if ((awardType == AwardType.LeagueManagerMonth ? 1 : (awardType == AwardType.LeagueManagerYear ? 1 : 0)) != 0)
      this.DisplayModal(UnityEngine.Resources.Load<GameObject>("ManagerOfTheMonth_Modal")).GetComponent<PersonOfTheMonthModal<ManagerData>>().Populate(awardType, nominations, winnerID);
    else
      this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PlayerOfTheMonth_Modal")).GetComponent<PersonOfTheMonthModal<PlayerData>>().Populate(awardType, nominations, winnerID);
  }

  public void ShowTop50Modal(AwardType type)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Top50_Modal")).GetComponent<Top50Modal>().Populate(type);
  }

  public void ShowPreMatchPlayerBoostModal(MatchdayBoost matchdayBoost)
  {
    if (App.instance.DEBUG_TOOLS_PROCESSING)
      return;
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("PreMatchPlayerBoost_Modal")).GetComponent<MatchdayBoostModal>().DrawPlayers(matchdayBoost);
  }

  [ContextMenu("Show Loan Report Modal")]
  public void ShowLoanReportModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("LoanReport_Modal"));
  }

  public void ShowCreateClubKitModal(bool homeKit, CreateClubKitData kitData)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("CreateClubCustomiseKit_Modal")).GetComponent<CustomiseKitModal>().PopulateModal(homeKit, kitData);
  }

  public void ShowCreateClubBadgeModal(CreateClubBadgeData badgeData)
  {
    SceneManager.LoadSceneAsync("BadgeCreation", LoadSceneMode.Additive).completed += (Action<AsyncOperation>) (op => this.DisplayModal(UnityEngine.Resources.Load<GameObject>("CreateClubCustomiseCrest_Modal")).GetComponent<CustomiseBadgeModal>().PopulateModal(badgeData));
  }

  [ContextMenu("Show Game Over Modal")]
  public void ShowGameOverModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("GameOver_Modal"));
    Save.SaveData();
  }

  public void ShowEditClubModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("CreateClubEdit_Modal"));
  }

  [ContextMenu("Show International Team Select Modal")]
  public void ShowInternationalTeamSelectModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("TeamSelect_International_Modal"));
  }

  [ContextMenu("Show World News Modal")]
  public void ShowWorldNewsModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("WorldNews_Modal"));
  }

  [ContextMenu("Show Giveaway Event Modal")]
  public void ShowGiveawayEventModal() => this.StartCoroutine(this.LoadGiveawayEventModal());

  public void ShowObjectivesModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Objectives_Modal"));
  }

  public void ShowObjectivesModalSeason()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Objectives_Modal")).GetComponent<ObjectivesModal>().ShowSeasonObjectives();
  }

  private IEnumerator LoadGiveawayEventModal()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    ModalController modalController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      SceneManager.LoadSceneAsync("GiveawayEvent", LoadSceneMode.Additive).completed += new Action<AsyncOperation>(modalController.OnGiveawayEventSceneLoaded);
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    global::UI.GetInstance().ShowGenericLoading();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void OnGiveawayEventSceneLoaded(AsyncOperation asyncOperation)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>(GiveawayEventModal.GetModalName())).GetComponent<GiveawayEventModal>().Populate();
    global::UI.GetInstance().HideGenericLoading();
  }

  [ContextMenu("Show Free Gift Event Modal")]
  public void ShowFreeGiftEventModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>(FreeGiftEventModal.GetModalName(FreeGiftEvent.CurrentEvent))).GetComponent<FreeGiftEventModal>().Populate();
  }

  [ContextMenu("Show Achievement Progress Modal")]
  public void ShowAchievementProgressModal()
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("AchievementProgress_Modal"));
  }

  public void ShowTrainingLevelUpModal(List<PlayerData> levelledUpPlayers)
  {
    this.DisplayModal(UnityEngine.Resources.Load<GameObject>("Training_LevelUp_Modal")).GetComponent<PlayerLevelUpModal>().Populate(levelledUpPlayers);
  }
}
