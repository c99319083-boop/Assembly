// Decompiled with JetBrains decompiler
// Type: PlayerProfileBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using ME;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public abstract class PlayerProfileBase : MonoBehaviour
{
  public static Action<PlayerData> OnPlayerUpdated;
  [Header("Top Bar Title")]
  [SerializeField]
  private TMP_Text playerName;
  [SerializeField]
  private Image nationality;
  [SerializeField]
  private TMP_Text teamName;
  [SerializeField]
  private Image teamImage;
  [Header("Tabs")]
  [SerializeField]
  private Toggle profileTab;
  [SerializeField]
  private Toggle attributesTab;
  [SerializeField]
  private Toggle statsTab;
  [SerializeField]
  private Toggle contractTab;
  [SerializeField]
  private Toggle comparePlayerTab;
  [SerializeField]
  private Toggle scoutReportTab;
  [SerializeField]
  private PlayerCard playerCard;
  private Transform ProfileModalContainer;
  private Transform PlayerInfoContainer;
  private Transform TopPanel;
  private Dictionary<PlayerProfileBase.PlayerTabs, GameObject> tabContent;
  private Transform actionsTabs;
  private Dictionary<PlayerProfileBase.PlayerActions, GameObject> playerActions;
  protected PlayerData playerData;
  private short managedClubId;
  private PlayerProfileOverviewScreen profileOverviewScreen;
  private PlayerProfileContractScreenNew contractScreen;
  private PlayerProfileAttriutesScreen attributesScreen;
  private PlayerProfileStatsScreen statsScreen;
  private PlayerProfileReportScreen reportsScreen;
  private PlayerProfileCompareScreen playerCompareScreen;

  private void OnEnable()
  {
    AdMobController.OnGiveBoostCallback += new Action<int>(this.OnPlayerBoosted);
    LoanOfferModal.OnLoanBidPlaced = new System.Action(this.OnLoanBidPlaced);
    OfferContractModal.OnContractOfferPlaced = new System.Action(this.OnContractOffered);
  }

  private void OnDisable()
  {
    AdMobController.OnGiveBoostCallback -= new Action<int>(this.OnPlayerBoosted);
    LoanOfferModal.OnLoanBidPlaced = (System.Action) null;
    OfferContractModal.OnContractOfferPlaced = (System.Action) null;
  }

  private void OnPlayerBoosted(int playerID)
  {
    if (this.playerData.Id != playerID)
      return;
    this.RefreshPlayerProfile();
  }

  public void DisplayMatchOnlyView(PlayerData playerData)
  {
    this.playerData = playerData;
    this.PopulateTopBar();
    this.playerCard.Populate(playerData);
    this.attributesScreen = this.transform.Find("Container/Content/Container/AttributesContent").GetComponent<PlayerProfileAttriutesScreen>();
    this.attributesScreen.DrawAttributesTab(playerData);
  }

  public virtual void InitialisePlayerProfileScreen(
    int playerID,
    PlayerProfileBase.PlayerTabs tabToView = PlayerProfileBase.PlayerTabs.Profile)
  {
    this.playerData = Game.playerData(playerID);
    this.managedClubId = Game.GetCurrentUserClubID();
    this.TopPanel = this.transform.Find("Container/TopPanel");
    this.ProfileModalContainer = this.transform.Find("Container/Content/Container");
    this.PlayerInfoContainer = this.transform.Find("Container/Content/Container/PlayerInfoContainer");
    this.ProfileModalContainer.Find("ProfileContentBoosts").gameObject.SetActive(true);
    this.InitialiseNavigationBar();
    this.playerCard.Populate(this.playerData);
    this.profileOverviewScreen = this.ProfileModalContainer.Find("ProfileContentBoosts").GetComponent<PlayerProfileOverviewScreen>();
    this.attributesScreen = this.profileOverviewScreen.transform.Find("Boosts/PlayerProfile_Attributes").GetComponent<PlayerProfileAttriutesScreen>();
    this.contractScreen = this.ProfileModalContainer.Find("ContractContentSimple").GetComponent<PlayerProfileContractScreenNew>();
    this.statsScreen = this.ProfileModalContainer.Find("Stats").GetComponent<PlayerProfileStatsScreen>();
    this.reportsScreen = this.ProfileModalContainer.Find("CoachReportContent").GetComponent<PlayerProfileReportScreen>();
    this.playerCompareScreen = this.ProfileModalContainer.Find("Compare").GetComponent<PlayerProfileCompareScreen>();
    this.contractScreen.DrawContractTab(this.playerData);
    this.profileOverviewScreen.DrawOverviewTab(this.playerData);
    this.attributesScreen.DrawAttributesTab(this.playerData);
    this.statsScreen.DrawStatsTab(this.playerData);
    this.reportsScreen.DrawReportTab(this.playerData);
    this.playerCompareScreen.DrawComparePlayerTab(this.playerData);
    this.PopulateTopBar();
    this.SetupActionsButton();
    this.InitialiseActionsMenu();
    this.ToggleActionButtons();
    this.SwitchTabs(tabToView);
    if (!((UnityEngine.Object) SeController.instance != (UnityEngine.Object) null))
      return;
    BackButtonAction.SetBackBtnFunction(new System.Action(ModalController.Instance().CloseModal));
  }

  private void PopulateTopBar()
  {
    this.playerName.SetText(this.playerData.FullName);
    string code = this.playerData.CountryData().Code;
    this.nationality.sprite = CountryFlagImageController.GetInstance().GetFlagImage(code);
    if (this.playerData.ClubId != (short) -1)
    {
      this.teamName.SetText(Game.clubData(this.playerData.ClubId).Name);
      ImageController.GetInstance().LoadImage((int) this.playerData.ClubId, this.teamImage, ImageType.Club);
    }
    else
      this.teamName.SetText(Translation.GetText("free-agent"));
    this.teamImage.gameObject.SetActive(this.playerData.ClubId != (short) -1);
  }

  private void RefreshPlayerProfile() => this.RefreshPlayerProfile(true);

  public virtual void RefreshPlayerProfile(bool switchToOverview = true)
  {
    if (!((UnityEngine.Object) this != (UnityEngine.Object) null))
      return;
    if (switchToOverview)
      this.SwitchTabs(PlayerProfileBase.PlayerTabs.Profile);
    if ((UnityEngine.Object) this.ProfileModalContainer != (UnityEngine.Object) null)
    {
      this.ProfileModalContainer.Find("ProfileContentBoosts").GetComponent<PlayerProfileOverviewScreen>().DrawOverviewTab(this.playerData);
      this.contractScreen.DrawContractTab(this.playerData);
      this.playerCard.Populate(this.playerData);
    }
    this.ToggleActionButtons();
  }

  private void SetupActionsButton()
  {
    Button component = this.PlayerInfoContainer.Find("ActionsBtn").GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() => this.ToggleActionsMenu()));
  }

  private void InitialiseNavigationBar()
  {
    this.InitialiseTabButtonDictionary();
    if ((int) this.playerData.ClubId == (int) this.managedClubId || (int) this.playerData.ClubIDLoanParent == (int) this.managedClubId)
      this.scoutReportTab.gameObject.SetActive(false);
    this.AssignTabButtonOnClicks();
    this.InitialiseTabContentDictionary();
  }

  private void InitialiseTabButtonDictionary()
  {
    this.contractTab.gameObject.SetActive(global::UI.Mode != GameMode.International);
    this.scoutReportTab.gameObject.SetActive(global::UI.Mode != GameMode.International);
  }

  private void InitialiseTabContentDictionary()
  {
    this.tabContent = new Dictionary<PlayerProfileBase.PlayerTabs, GameObject>()
    {
      [PlayerProfileBase.PlayerTabs.Profile] = this.ProfileModalContainer.Find("ProfileContentBoosts").gameObject,
      [PlayerProfileBase.PlayerTabs.Contract] = this.ProfileModalContainer.Find("ContractContentSimple").gameObject,
      [PlayerProfileBase.PlayerTabs.Attributes] = this.ProfileModalContainer.Find("ProfileContentBoosts").gameObject,
      [PlayerProfileBase.PlayerTabs.Stats] = this.ProfileModalContainer.Find("Stats").gameObject,
      [PlayerProfileBase.PlayerTabs.Report] = this.ProfileModalContainer.Find("CoachReportContent").gameObject,
      [PlayerProfileBase.PlayerTabs.ComparePlayer] = this.ProfileModalContainer.Find("Compare").gameObject
    };
  }

  private void AssignTabButtonOnClicks()
  {
    this.contractTab.onValueChanged.AddListener((UnityAction<bool>) (enabled => this.ProfileModalContainer.Find("ContractContentSimple").GetComponent<PlayerProfileContractScreenNew>().DrawContractTab(this.playerData)));
  }

  public virtual void SwitchTabs(PlayerProfileBase.PlayerTabs selectedTab)
  {
    foreach (PlayerProfileBase.PlayerTabs key in Enum.GetValues(typeof (PlayerProfileBase.PlayerTabs)))
    {
      if (this.tabContent.ContainsKey(key))
        this.tabContent[key].SetActive(key == selectedTab);
    }
    Toggle toggle = this.GetToggle(selectedTab);
    toggle.onValueChanged.Invoke(true);
    toggle.isOn = true;
  }

  private Toggle GetToggle(PlayerProfileBase.PlayerTabs tab)
  {
    Toggle toggle;
    switch (tab)
    {
      case PlayerProfileBase.PlayerTabs.Profile:
        toggle = this.profileTab;
        break;
      case PlayerProfileBase.PlayerTabs.Contract:
        toggle = this.contractTab;
        break;
      case PlayerProfileBase.PlayerTabs.ComparePlayer:
        toggle = this.comparePlayerTab;
        break;
      case PlayerProfileBase.PlayerTabs.Attributes:
        toggle = this.attributesTab;
        break;
      case PlayerProfileBase.PlayerTabs.Stats:
        toggle = this.statsTab;
        break;
      case PlayerProfileBase.PlayerTabs.Report:
        toggle = this.scoutReportTab;
        break;
      default:
        toggle = this.profileTab;
        break;
    }
    return toggle;
  }

  private void InitialiseActionsMenu()
  {
    this.actionsTabs = this.PlayerInfoContainer.Find("ActionButtons");
    UnityEngine.Debug.Log((object) "SM24-2287: populating playerActions Dictionary");
    this.playerActions = new Dictionary<PlayerProfileBase.PlayerActions, GameObject>()
    {
      [PlayerProfileBase.PlayerActions.AddToTransferList] = this.actionsTabs.Find("AddToTransferList").gameObject,
      [PlayerProfileBase.PlayerActions.RemoveFromTransferList] = this.actionsTabs.Find("RemoveFromTransferList").gameObject,
      [PlayerProfileBase.PlayerActions.AddToLoanList] = this.actionsTabs.Find("AddToLoanList").gameObject,
      [PlayerProfileBase.PlayerActions.RemoveFromLoanList] = this.actionsTabs.Find("RemoveFromLoanList").gameObject,
      [PlayerProfileBase.PlayerActions.AddToShortlist] = this.actionsTabs.Find("AddToShortlist").gameObject,
      [PlayerProfileBase.PlayerActions.RemoveFromShortlist] = this.actionsTabs.Find("RemoveFromShortlist").gameObject,
      [PlayerProfileBase.PlayerActions.ReleasePlayer] = this.actionsTabs.Find("ReleasePlayer").gameObject,
      [PlayerProfileBase.PlayerActions.MakeContractOffer] = this.actionsTabs.Find("OfferContract").gameObject,
      [PlayerProfileBase.PlayerActions.MakeTransferBid] = this.actionsTabs.Find("MakeTransferBid").gameObject,
      [PlayerProfileBase.PlayerActions.WithdrawBid] = this.actionsTabs.Find("WithdrawBid").gameObject,
      [PlayerProfileBase.PlayerActions.MakeLoanBid] = this.actionsTabs.Find("MakeLoanBid").gameObject,
      [PlayerProfileBase.PlayerActions.MoveToReserve] = this.actionsTabs.Find("MoveToReserve").gameObject,
      [PlayerProfileBase.PlayerActions.MoveToFirst] = this.actionsTabs.Find("MoveToFirstTeam").gameObject,
      [PlayerProfileBase.PlayerActions.RespondToBid] = this.PlayerInfoContainer.Find("RespondToBid").gameObject,
      [PlayerProfileBase.PlayerActions.InternationalCallUp] = this.actionsTabs.Find("InternationalCallUp").gameObject
    };
    this.actionsTabs.Find("RespondToBid").gameObject.SetActive(false);
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].SetActive(false);
    this.playerActions[PlayerProfileBase.PlayerActions.RecallFromLoan] = this.actionsTabs.Find("RecallFromLoan").gameObject;
    this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract] = this.actionsTabs.Find("OfferNewContract").gameObject;
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract] = this.actionsTabs.Find("WithdrawContract").gameObject;
    this.playerActions[PlayerProfileBase.PlayerActions.TerminateLoan] = this.actionsTabs.Find("TerminateLoan").gameObject;
    this.playerActions[PlayerProfileBase.PlayerActions.OfferPreContract] = this.actionsTabs.Find("OfferPreContract").gameObject;
    if (global::UI.Mode == GameMode.International)
      this.ToggleInternationalActions();
    this.TranslateActionsMenu();
    this.RemoveActionsListeners();
    this.SetActionsOnClickEvents();
  }

  private void ToggleInternationalActions()
  {
    this.playerActions[PlayerProfileBase.PlayerActions.AddToTransferList].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromTransferList].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.AddToLoanList].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromLoanList].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.MoveToReserve].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.MoveToFirst].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.RecallFromLoan].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.TerminateLoan].SetActive(global::UI.IsClubMode);
    this.playerActions[PlayerProfileBase.PlayerActions.OfferPreContract].SetActive(global::UI.IsClubMode);
    this.ToggleShortlistActions();
  }

  private void SetActionsOnClickEvents()
  {
    this.playerActions[PlayerProfileBase.PlayerActions.AddToTransferList].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickAddToTransferList));
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromTransferList].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRemoveFromTransferList));
    this.playerActions[PlayerProfileBase.PlayerActions.AddToLoanList].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickAddToLoanList));
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromLoanList].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRemoveFromLoanList));
    this.playerActions[PlayerProfileBase.PlayerActions.AddToShortlist].GetComponent<Button>().onClick.AddListener(new UnityAction(this.playerData.AddToShortList));
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromShortlist].GetComponent<Button>().onClick.AddListener(new UnityAction(this.playerData.RemoveFromShortList));
    this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickReleasePlayer));
    this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickMakeContractOffer));
    this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickMakeTransferBid));
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickWithdrawBid));
    this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickMakeLoanBid));
    this.playerActions[PlayerProfileBase.PlayerActions.MoveToReserve].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickMoveToReserves));
    this.playerActions[PlayerProfileBase.PlayerActions.MoveToFirst].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickMoveToFirstTeam));
    this.playerActions[PlayerProfileBase.PlayerActions.OfferPreContract].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickOfferContract));
    this.playerActions[PlayerProfileBase.PlayerActions.TerminateLoan].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickTerminateLoan));
    this.playerActions[PlayerProfileBase.PlayerActions.RecallFromLoan].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRecallFromLoan));
    this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickOfferNewContract));
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickWithdrawContract));
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickRespondToBid));
    this.playerActions[PlayerProfileBase.PlayerActions.InternationalCallUp].GetComponent<Button>().onClick.AddListener(new UnityAction(this.OnClickInternationalCallUp));
  }

  private void OnClickAddToTransferList()
  {
    this.playerData.AddToTransferList();
    this.ToggleActionButtons();
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickRemoveFromTransferList()
  {
    TransfersController.instance.TransferListManager.RemovePlayerFromTransferList(this.playerData.Id);
    Helpers.ShowToast(Translation.GetText("removed-from-transfer-list"));
    this.ToggleActionButtons();
    PlayerConcernsScheduler.Instance.ForceConcernCheckForClub(ConcernType.SquadStatus, this.playerData.ClubId);
    this.RefreshPlayerProfile(false);
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickAddToLoanList()
  {
    this.playerData.AddToLoanList();
    Helpers.ShowToast(Translation.GetText("added-to-loan-list"));
    this.ToggleActionButtons();
    this.RefreshPlayerProfile(false);
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickRemoveFromLoanList()
  {
    TransfersController.instance.LoanManager.RemovePlayerFromLoanList(this.playerData.Id);
    Helpers.ShowToast(Translation.GetText("removed-from-loan-list"));
    this.ToggleActionButtons();
    this.RefreshPlayerProfile(false);
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickReleasePlayer()
  {
    Player.ReleasePlayer(this.playerData);
    this.ToggleActionButtons();
  }

  private void OnClickMakeContractOffer()
  {
    PlayerProfileHelpers.OfferContract(this.playerData);
    this.ToggleActionButtons();
  }

  private void OnClickMakeTransferBid()
  {
    PlayerProfileHelpers.MakeTransferBid(this.playerData);
    this.ToggleActionButtons();
  }

  private void OnClickWithdrawBid()
  {
    int num = TransfersController.instance.TransferBidManager.HasUnprocessedBidFromClub(this.playerData.Id, Game.instance.CurrentManagedClubId) ? 1 : 0;
    PlayerProfileHelpers.WithdrawBid(this.playerData);
    Helpers.ShowToast(num != 0 ? Translation.GetText("offer-withdrawn") : Translation.GetText("loan-bid-withdrawn"));
    this.ToggleActionButtons();
    Messages.RefreshMessages();
    this.RefreshPlayerProfile();
  }

  private void OnClickMakeLoanBid()
  {
    ModalController.Instance().ShowLoanOfferModal(this.playerData);
  }

  private void OnClickMoveToReserves()
  {
    PlayerProfileHelpers.MoveToReserves(this.playerData);
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickMoveToFirstTeam()
  {
    this.playerData.SetFirstTeam();
    Action<PlayerData> onPlayerUpdated = PlayerProfileBase.OnPlayerUpdated;
    if (onPlayerUpdated == null)
      return;
    onPlayerUpdated(this.playerData);
  }

  private void OnClickOfferContract() => PlayerProfileHelpers.OfferContract(this.playerData);

  private void OnClickTerminateLoan() => PlayerProfileHelpers.LoanTerminationSetup(this.playerData);

  private void OnClickRecallFromLoan()
  {
    if (Game.instance.CurrentManagedClub.CanBeRecalledFromLoan(this.playerData))
      PlayerProfileHelpers.LoanTerminationSetup(this.playerData);
    else
      Helpers.ShowToast(Translation.GetText("loan-recall-not-allowed"));
  }

  private void OnClickOfferNewContract() => PlayerProfileHelpers.OfferContract(this.playerData);

  private void OnClickWithdrawContract()
  {
    TransfersController.instance.TransferBidManager.WithdrawTransferBid(this.playerData.Id, 1);
  }

  private void OnClickRespondToBid()
  {
    TransfersController.instance.TransferBidManager.GetTransferBid(Game.instance.CurrentManagedClub.ClubID, this.playerData.Id);
    LoanBid unprocessedBid = TransfersController.instance.LoanManager.GetUnprocessedBid((int) Game.instance.CurrentManagedClub.ClubID, this.playerData.Id);
    List<AuctionBid> bids = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayerAuction(this.playerData.Id);
    if (bids.Count > 0)
    {
      ModalController.Instance().ShowReceivedTransferBidsModal(this.playerData, bids);
    }
    else
    {
      if (unprocessedBid == null)
        return;
      ModalController.Instance().ShowLoanResponseModal(this.playerData, unprocessedBid);
    }
  }

  private void OnClickInternationalCallUp()
  {
    SquadErrorCode team = InternationalController.Instance.TryAddPlayerToTeam(this.playerData);
    this.playerActions[PlayerProfileBase.PlayerActions.InternationalCallUp].SetActive(team != 0);
    if (team == SquadErrorCode.OK)
      return;
    Helpers.ShowToast(TranslationHelpers.GetSquadErrorCodeString(team, this.playerData));
  }

  public virtual void ToggleRespondToBidButton(bool enabled)
  {
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].SetActive(enabled);
  }

  public virtual void ComparePlayer(PlayerData playerDataToCompare)
  {
    this.playerCompareScreen.DrawComparePlayerPanel(playerDataToCompare);
  }

  private void ToggleActionsMenu()
  {
    this.actionsTabs.gameObject.SetActive(!this.actionsTabs.gameObject.activeSelf);
  }

  private void RemoveActionsListeners()
  {
    this.playerActions[PlayerProfileBase.PlayerActions.AddToTransferList].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromTransferList].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.AddToLoanList].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromLoanList].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.AddToShortlist].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromShortlist].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.MoveToReserve].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.OfferPreContract].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.TerminateLoan].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.RecallFromLoan].GetComponent<Button>().onClick.RemoveAllListeners();
    this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].GetComponent<Button>().onClick.RemoveAllListeners();
  }

  private void TranslateActionsMenu()
  {
    this.PlayerInfoContainer.Find("ActionsBtn/ButtonText").GetComponent<TextMeshProUGUI>().text = Translation.GetText("actions");
    this.actionsTabs.Find("AddToTransferList").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("add-to-transfer-list");
    this.actionsTabs.Find("RemoveFromTransferList").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("remove-from-transfer-list");
    this.actionsTabs.Find("AddToLoanList").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("add-to-loan-list");
    this.actionsTabs.Find("RemoveFromLoanList").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("remove-from-loan-list");
    this.actionsTabs.Find("AddToShortlist").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("add-to-shortlist");
    this.actionsTabs.Find("RemoveFromShortlist").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("remove-from-shortlist");
    this.actionsTabs.Find("ReleasePlayer").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("msg-player-release-title");
    this.actionsTabs.Find("OfferContract").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("offer-contract");
    this.actionsTabs.Find("MakeTransferBid").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("make-transfer-bid");
    this.actionsTabs.Find("WithdrawBid").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("withdraw-bid");
    this.actionsTabs.Find("MakeLoanBid").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("make-loan-bid");
    this.actionsTabs.Find("MoveToReserve").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("move-to-reserve");
    this.actionsTabs.Find("MoveToFirstTeam").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("move-to-first");
    this.actionsTabs.Find("RespondToBid").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("respond-to-bid");
    this.actionsTabs.Find("RecallFromLoan").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("recall-from-loan");
    this.actionsTabs.Find("OfferNewContract").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("offer-new-contract");
    this.actionsTabs.Find("WithdrawContract").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("withdraw-contract-offer");
    this.actionsTabs.Find("TerminateLoan").GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("terminate-loan");
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("respond-to-bid");
  }

  public virtual void ToggleActionButtons()
  {
    this.ResetActionsMenu();
    if ((int) this.playerData.ClubId == (int) Game.GetCurrentUserClubID())
      this.ToggleOwnClubActionButtons();
    else if (this.playerData.IsFreeAgent)
      this.ToggleFreeAgentButtons();
    else
      this.ToggleNonOwnedActionButtons();
    bool flag1 = false;
    bool flag2 = false;
    if (Game.instance.ManagesInternationalTeam)
    {
      InternationalTeam internationalTeam = Game.instance.CurrentManagedInternationalTeam;
      flag1 = internationalTeam.AssociationID == this.playerData.CountryDataId;
      flag2 = !internationalTeam.Squad.Players.Contains(this.playerData);
    }
    this.playerActions[PlayerProfileBase.PlayerActions.InternationalCallUp].SetActive(flag1 & flag2);
    if (global::UI.Mode != GameMode.International)
      return;
    this.ToggleInternationalActions();
  }

  protected void OnLoanBidPlaced()
  {
    try
    {
      this.ToggleActionButtons();
    }
    catch (Exception ex)
    {
      ModalController.Instance().CloseAllModals();
      UnityEngine.Debug.Log((object) ("SM24-2287: Exception Message = " + ex.Message));
    }
  }

  private void OnContractOffered()
  {
    try
    {
      this.ToggleActionButtons();
    }
    catch (Exception ex)
    {
      ModalController.Instance().CloseAllModals();
      UnityEngine.Debug.Log((object) ("SM24-2287: Exception Message = " + ex.Message));
    }
  }

  private void ToggleFreeAgentButtons()
  {
    this.ToggleShortlistActions();
    if (TransfersController.instance.TransferBidManager.HasUnprocessedBidsForPlayer(this.playerData.Id))
    {
      bool flag = false;
      List<TransferBid> transferBidList = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(this.playerData.Id);
      for (int index = 0; index < transferBidList.Count; ++index)
      {
        if (transferBidList[index].Type == eType.FreeAgent && transferBidList[index].Processed != eBidStatus.PlayerRejectedContract)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        return;
      this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(false);
      this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(true);
    }
    else
    {
      this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(true);
      this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(false);
    }
  }

  private void ToggleOwnClubActionButtons()
  {
    if (this.playerData.IsOnLoan)
    {
      this.ToggleLoanActions();
      this.ToggleMovingTeamActions();
    }
    else
    {
      LoanBid unprocessedBid = TransfersController.instance.LoanManager.GetUnprocessedBid((int) Game.instance.CurrentManagedClub.ClubID, this.playerData.Id);
      this.ToggleContractOfferButtons();
      this.ToggleMovingTeamActions();
      this.ToggleTransferListedActions();
      this.ToggleLoanListedActions();
      this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].SetActive(!Game.instance.CurrentManagedClub.sacked);
      if (TransfersController.instance.TransferBidManager.HasUnprocessedBidsForPlayer(this.playerData.Id))
      {
        List<TransferBid> bids = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(this.playerData.Id);
        this.ToggleContractActions(bids);
        this.ToggleTransferRespondToBidButton(bids);
        if (TransfersController.instance.TransferBidManager.BidStatusForPlayer(this.playerData.Id) == eBidStatus.Accepted)
        {
          this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(false);
          this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].SetActive(false);
        }
      }
      else if (TransfersController.instance.GetPendingTransfer(this.playerData.Id) != null)
      {
        this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(false);
        this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].SetActive(false);
      }
      else if (unprocessedBid != null)
        this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].SetActive(true);
      if (!TransfersController.instance.LoanManager.IsBidInProgress(this.playerData.Id))
        return;
      this.playerActions[PlayerProfileBase.PlayerActions.ReleasePlayer].SetActive(false);
    }
  }

  private void ToggleContractOfferButtons()
  {
    if (TransfersController.instance.TransferBidManager.HasUnprocessedBidsForPlayer(this.playerData.Id))
    {
      bool flag = false;
      List<TransferBid> transferBidList = TransfersController.instance.TransferBidManager.UnprocessedBidForPlayer(this.playerData.Id);
      for (int index = 0; index < transferBidList.Count; ++index)
      {
        if (transferBidList[index].Type == eType.NewContract && transferBidList[index].Processed != eBidStatus.PlayerRejectedContract)
        {
          flag = true;
          break;
        }
      }
      if (!flag)
        return;
      this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(false);
      this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(true);
    }
    else
    {
      if (!this.playerData.IsOnLoan)
        this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(true);
      this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(false);
    }
  }

  private void ToggleLoanActions()
  {
    if ((int) this.playerData.ClubIDLoanParent == (int) this.managedClubId)
    {
      this.playerActions[PlayerProfileBase.PlayerActions.RecallFromLoan].SetActive(true);
      this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(true);
    }
    else
    {
      if ((int) this.playerData.ClubId == (int) this.managedClubId)
        this.playerActions[PlayerProfileBase.PlayerActions.TerminateLoan].SetActive(true);
      this.playerActions[PlayerProfileBase.PlayerActions.AddToShortlist].SetActive(!this.playerData.IsOnShortList);
      this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromShortlist].SetActive(this.playerData.IsOnShortList);
    }
    this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
    this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
  }

  private void ToggleMovingTeamActions()
  {
    if (this.playerData.IsFirstTeam)
      this.playerActions[PlayerProfileBase.PlayerActions.MoveToReserve].SetActive(true);
    else
      this.playerActions[PlayerProfileBase.PlayerActions.MoveToFirst].SetActive(true);
  }

  private void ToggleTransferListedActions()
  {
    if (this.playerData.IsTransferListed)
      this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromTransferList].SetActive(true);
    else
      this.playerActions[PlayerProfileBase.PlayerActions.AddToTransferList].SetActive(true);
  }

  private void ToggleLoanListedActions()
  {
    if (this.playerData.IsOnLoanList)
      this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromLoanList].SetActive(true);
    else
      this.playerActions[PlayerProfileBase.PlayerActions.AddToLoanList].SetActive(true);
  }

  private void ToggleShortlistActions()
  {
    if (this.playerData.IsOnShortList)
      this.playerActions[PlayerProfileBase.PlayerActions.RemoveFromShortlist].SetActive(true);
    else
      this.playerActions[PlayerProfileBase.PlayerActions.AddToShortlist].SetActive(true);
  }

  private void ToggleContractActions(List<TransferBid> bids)
  {
    if (bids.Where<TransferBid>((Func<TransferBid, bool>) (x => x.Type == eType.NewContract && x.Processed != eBidStatus.PlayerRejectedContract)).Count<TransferBid>() > 0)
      this.playerActions[PlayerProfileBase.PlayerActions.WithdrawContract].SetActive(true);
    else
      this.playerActions[PlayerProfileBase.PlayerActions.OfferNewContract].SetActive(true);
  }

  private void ToggleTransferRespondToBidButton(List<TransferBid> bids)
  {
    if (bids.Where<TransferBid>((Func<TransferBid, bool>) (x => x.Type == eType.Transfer && x.Processed != eBidStatus.Accepted && x.Processed != eBidStatus.ClubRejectedBidTooLow)).Count<TransferBid>() <= 0)
      return;
    this.playerActions[PlayerProfileBase.PlayerActions.RespondToBid].SetActive(true);
  }

  private void ToggleNonOwnedActionButtons()
  {
    TransferBid transferBid = TransfersController.instance.TransferBidManager.UnprocessedBid(this.playerData.Id);
    bool flag = TransfersController.instance.LoanManager.HasMadeLoanBid(this.playerData.Id, (int) this.managedClubId);
    if (Game.instance.CurrentManagedClub.sacked)
    {
      this.playerActions[PlayerProfileBase.PlayerActions.AddToShortlist].SetActive(false);
      this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
      this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
    }
    else if (this.playerData.IsOnLoan)
    {
      this.ToggleLoanActions();
    }
    else
    {
      if (flag)
      {
        this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
        this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].SetActive(true);
      }
      else if (TransfersController.instance.TransferBidManager.HasUnprocessedBidFromClub(this.playerData.Id, this.managedClubId))
      {
        this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
        this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].SetActive(true);
      }
      else
      {
        this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(true);
        this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].SetActive(false);
      }
      this.ToggleShortlistActions();
      if (transferBid != null)
      {
        if (this.playerData.IsFreeAgent || transferBid.Processed == eBidStatus.Accepted && (int) transferBid.ClubBidFromId == (int) Game.GetCurrentUserClubID() || transferBid.Processed == eBidStatus.PlayerRejectedContract)
        {
          if (!this.playerData.IsFreeAgent)
          {
            if (transferBid.ContractInfo != null && transferBid.ContractInfo.Wage == 0)
              this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(true);
            else
              this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(false);
            this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
            this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
            this.playerActions[PlayerProfileBase.PlayerActions.WithdrawBid].SetActive(true);
          }
        }
        else if (!TransfersController.instance.TransferBidManager.HasUnprocessedBidFromClub(this.playerData.Id, this.managedClubId) && !flag)
          this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(true);
      }
      else if (!flag)
        this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(true);
      if (TransfersController.instance.GetPendingTransfer(this.playerData.Id) != null)
      {
        this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
        this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
      }
      if (TransfersController.instance.PlayerOnBlackList(this.playerData.Id))
      {
        this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
        this.playerActions[PlayerProfileBase.PlayerActions.MakeTransferBid].SetActive(false);
      }
      if (!Game.CurrentUserClubData.Association.IsTransferWindowOpen)
        this.playerActions[PlayerProfileBase.PlayerActions.MakeLoanBid].SetActive(false);
      if (!this.playerData.IsFreeAgent || transferBid != null)
        return;
      this.playerActions[PlayerProfileBase.PlayerActions.MakeContractOffer].SetActive(true);
    }
  }

  private void ResetActionsMenu()
  {
    this.ResetAction(PlayerProfileBase.PlayerActions.MoveToFirst);
    this.ResetAction(PlayerProfileBase.PlayerActions.MoveToReserve);
    this.ResetAction(PlayerProfileBase.PlayerActions.AddToShortlist);
    this.ResetAction(PlayerProfileBase.PlayerActions.RemoveFromShortlist);
    this.ResetAction(PlayerProfileBase.PlayerActions.MakeTransferBid);
    this.ResetAction(PlayerProfileBase.PlayerActions.MakeLoanBid);
    this.ResetAction(PlayerProfileBase.PlayerActions.WithdrawBid);
    this.ResetAction(PlayerProfileBase.PlayerActions.RespondToBid);
    this.ResetAction(PlayerProfileBase.PlayerActions.MakeContractOffer);
    this.ResetAction(PlayerProfileBase.PlayerActions.AddToTransferList);
    this.ResetAction(PlayerProfileBase.PlayerActions.RemoveFromTransferList);
    this.ResetAction(PlayerProfileBase.PlayerActions.AddToLoanList);
    this.ResetAction(PlayerProfileBase.PlayerActions.RemoveFromLoanList);
    this.ResetAction(PlayerProfileBase.PlayerActions.TerminateLoan);
    this.ResetAction(PlayerProfileBase.PlayerActions.RecallFromLoan);
    this.ResetAction(PlayerProfileBase.PlayerActions.OfferNewContract);
    this.ResetAction(PlayerProfileBase.PlayerActions.ReleasePlayer);
    this.ResetAction(PlayerProfileBase.PlayerActions.WithdrawContract);
    this.ResetAction(PlayerProfileBase.PlayerActions.OfferPreContract);
  }

  private void ResetAction(PlayerProfileBase.PlayerActions playerAction)
  {
    GameObject gameObject;
    if (!this.playerActions.TryGetValue(playerAction, out gameObject))
      return;
    gameObject.SetActive(false);
  }

  public enum PlayerTabs
  {
    Profile,
    Contract,
    SquadSelect,
    ComparePlayer,
    Attributes,
    Stats,
    Report,
  }

  public enum ContractNegotiationType
  {
    Contract,
    PreContract,
  }

  public enum PlayerActions
  {
    AddToTransferList,
    RemoveFromTransferList,
    AddToLoanList,
    RemoveFromLoanList,
    ReleasePlayer,
    ScoutPlayer,
    AddToShortlist,
    RemoveFromShortlist,
    MakeContractOffer,
    MakeTransferBid,
    MakeLoanBid,
    MoveToReserve,
    MoveToFirst,
    RespondToBid,
    RecallFromLoan,
    WithdrawBid,
    GetCoachReport,
    OfferNewContract,
    WithdrawContract,
    TerminateLoan,
    OfferPreContract,
    InternationalCallUp,
  }
}
