// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.MainMenu.SaveLoadRow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.MainMenu;

public class SaveLoadRow : MonoBehaviour
{
  [Header("Save Details")]
  [SerializeField]
  private TMP_Text saveName;
  [SerializeField]
  private TMP_Text gameDate;
  [SerializeField]
  private TMP_Text saveDate;
  [SerializeField]
  private TMP_Text buttonText;
  [SerializeField]
  private TMP_Text version;
  [SerializeField]
  private Image teamIcon;
  [SerializeField]
  private Button saveButton;
  [Header("Purchase Panel")]
  [SerializeField]
  private GameObject vipIcon;
  [SerializeField]
  private GameObject purchasePanel;
  [SerializeField]
  private PurchaseButton purchaseButton;
  [Header("Locked Panel")]
  [SerializeField]
  private GameObject lockedPanel;
  [SerializeField]
  private Button unlockButton;

  public int SaveSlotIndex { get; private set; }

  private void Awake()
  {
    this.purchaseButton.Populate(ShopController.Instance.GetPriceText("sm25_saves_1"));
    this.purchaseButton.onClick.AddListener(new UnityAction(this.OnClickPurchaseButton));
    this.unlockButton.onClick.AddListener(new UnityAction(this.OnClickUnlockButton));
  }

  public void DrawOccupiedSaveSlot(int saveSlotIndex, SaveMetadata metaData, bool isLoadGame)
  {
    this.SaveSlotIndex = saveSlotIndex;
    this.saveName.SetText($"{metaData.Name} - {Translation.GetText("slot")} {{0}}", (float) (saveSlotIndex + 1));
    this.gameDate.SetText($"{Translation.GetText("game-date")}: {TimeDateHelpers.FormatShortDateForVersion(metaData.GameDate)}");
    this.saveDate.SetText($"{Translation.GetText("save-date")}: {TimeDateHelpers.FormatShortDateForVersion(metaData.SaveDate)}");
    this.buttonText.SetText(Translation.GetText("Load-Game"));
    this.version.SetText(metaData.BuildVersion);
    ImageController.GetInstance().LoadSaveSlotClubImage(this.teamIcon, metaData);
    if (!isLoadGame)
    {
      this.buttonText.SetText(Translation.GetText("overwrite-save"));
      this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSaveToSlot));
    }
    else
      this.saveButton.onClick.AddListener(new UnityAction(this.OnClickLoadSave));
    bool flag = saveSlotIndex <= 1;
    this.vipIcon.SetActive(!flag);
    this.lockedPanel.SetActive(!flag && !this.IsValidSlot());
    this.purchasePanel.SetActive(false);
    this.gameObject.SetActive(true);
  }

  public void DrawEmptySaveSlot(int saveSlotIndex)
  {
    this.SaveSlotIndex = saveSlotIndex;
    this.saveName.SetText(Translation.GetText("save-to-slot"));
    this.gameDate.SetText("");
    this.saveDate.SetText("");
    this.version.SetText("");
    this.saveButton.onClick.AddListener(new UnityAction(this.OnClickSaveToSlot));
    this.buttonText.SetText(Translation.GetText("Save-Game"));
    bool flag = saveSlotIndex <= 1;
    this.vipIcon.SetActive(!flag);
    this.lockedPanel.SetActive(!flag && !this.IsValidSlot());
    this.purchasePanel.SetActive(CustomerDataController.Instance.IsVIPUser && CustomerDataController.Instance.SaveSlots <= saveSlotIndex);
    if (!Save.AreSavesVIPLocked && saveSlotIndex >= CustomerDataController.Instance.SaveSlots)
    {
      this.lockedPanel.SetActive(false);
      this.purchasePanel.SetActive(true);
    }
    this.gameObject.SetActive(true);
  }

  private bool IsValidSlot()
  {
    return !Save.AreSavesVIPLocked || this.SaveSlotIndex <= CustomerDataController.Instance.MaxValidSaveSlotIndex;
  }

  private void OnClickLoadSave()
  {
    ModalController.Instance().CloseAllModals();
    global::UI.GetInstance().LoadSaveGameButtonClickHandler(this.SaveSlotIndex);
  }

  private void OnClickSaveToSlot()
  {
    Save.CurrentSlot = this.SaveSlotIndex;
    Save.ResetSlot(this.SaveSlotIndex);
    ModalController.Instance().CloseModal();
    if (!App.instance.IsCreateClubSave)
    {
      CrashReportLogging.Log($"Starting new career as club ID: {ClubPickerScreen.ClubIdPicked}");
      global::UI.GetInstance().ClubPickerScreen.PickClub(ClubPickerScreen.ClubIdPicked);
    }
    else
    {
      CrashReportLogging.Log("Starting new create-a-club career");
      global::UI.GetInstance().CreateClubScreen.createClubPickerScreen.PickClub();
    }
  }

  private void OnClickUnlockButton()
  {
    ShopHelpers.PurchaseInAppProduct(SmUltimateEdition.ActiveEditionId, this.gameObject);
  }

  private void OnClickPurchaseButton()
  {
    ShopHelpers.PurchaseInAppProduct("sm25_saves_1", this.gameObject);
  }
}
