// Decompiled with JetBrains decompiler
// Type: CreateClubScreen
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Assets.Character;
using SMSeries.CreateClub.UI;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class CreateClubScreen : MonoBehaviour
{
  private const int KitColourDif = 35;
  private const int MinNameLength = 5;
  private const int MinAbbrNameLength = 3;
  public static System.Action OnConfirmChanges;
  public static CreatedClubData CaCData = new CreatedClubData();
  public static CreateClubKitData TempHomeKit = new CreateClubKitData(true);
  public static CreateClubKitData TempAwayKit = new CreateClubKitData(false);
  public static CreateClubBadgeData TempBadgeData = new CreateClubBadgeData();
  public static CreateClubKitCollection Kits = new CreateClubKitCollection();
  public static bool HasSetBadge = false;
  [SerializeField]
  public CreateClubPickerScreen createClubPickerScreen;
  [SerializeField]
  private AvailableKitCustomisationAssets kitCustomisationAssets;
  [SerializeField]
  private InputField ClubName;
  [SerializeField]
  private InputField StadiumName;
  [SerializeField]
  private InputField AbbrClubName;
  [SerializeField]
  private Button ConfirmBtn;
  [SerializeField]
  private Image Badge;
  [SerializeField]
  private Button BackBtn;
  [SerializeField]
  private Button BadgeSelBtn;
  private bool IsModal;
  private bool CustomStadiumName;

  private void Start()
  {
    CreateClubScreen.HasSetBadge = false;
    this.IsModal = Save.CurrentSlot > -1;
    this.TranslateScreen();
    this.ResetStaticData();
    this.InitButtons();
    this.DrawBadge();
    this.PopulateEditKitButtons();
    this.InitInputFields();
    if (this.IsModal)
    {
      this.LoadCurrentData();
      this.CustomStadiumName = true;
      this.transform.Find("Container/TopPanel/CloseBtn").GetComponent<Button>().onClick.AddListener(new UnityAction(this.DestroyCaCTexture));
    }
    this.Badge.enabled = true;
    if ((UnityEngine.Object) this.createClubPickerScreen != (UnityEngine.Object) null)
      this.createClubPickerScreen.createClubScreen = this;
    this.StartCoroutine(this.SetConfirmBtnActive());
  }

  private void OnDestroy() => this.WipeStaticData();

  private void OnEnable()
  {
    AudioController.Instance.PlayModalShow();
    BackButtonAction.SetBackBtnFunction(new System.Action(this.GoBack));
    BadgeScreenshot.OnBadgeScreenshot += new Action<Sprite>(this.ChangeBadgeImage);
  }

  private void OnDisable()
  {
    BadgeScreenshot.OnBadgeScreenshot -= new Action<Sprite>(this.ChangeBadgeImage);
  }

  private void ChangeBadgeImage(Sprite sprite) => this.Badge.sprite = sprite;

  private IEnumerator SetConfirmBtnActive()
  {
    yield return (object) new WaitForSeconds(1f);
    if ((UnityEngine.Object) this.ConfirmBtn != (UnityEngine.Object) null)
      this.ConfirmBtn.interactable = true;
  }

  private void TranslateScreen()
  {
    Transform transform = this.transform.Find("Container/Content/BottomPanel/Name");
    transform.Find("Club/InputHolder/Input/Placeholder").GetComponent<Text>().text = Translation.GetText("enter-text");
    transform.Find("ThreeLetter/InputHolder/Input/Placeholder").GetComponent<Text>().text = Translation.GetText("enter-text");
    transform.Find("Stadium/InputHolder/Input/Placeholder").GetComponent<Text>().text = Translation.GetText("enter-text");
  }

  private void ResetStaticData()
  {
    if (this.IsModal)
    {
      CreateClubScreen.CaCData = Game.instance.CurrentManagedClub.CacData;
      CreateClubScreen.TempHomeKit = new CreateClubKitData(CreateClubScreen.CaCData.HomeKit);
      CreateClubScreen.TempAwayKit = new CreateClubKitData(CreateClubScreen.CaCData.AwayKit);
      CreateClubScreen.TempBadgeData = new CreateClubBadgeData(CreateClubScreen.CaCData.BadgeData);
    }
    else
      this.WipeStaticData();
  }

  private void WipeStaticData()
  {
    CreateClubScreen.CaCData = new CreatedClubData();
    CreateClubScreen.TempHomeKit = new CreateClubKitData(true);
    CreateClubScreen.TempAwayKit = new CreateClubKitData(false);
    CreateClubScreen.TempBadgeData = new CreateClubBadgeData();
  }

  private void LoadCurrentData()
  {
    ImageController.GetInstance().LoadImage((int) Game.instance.CurrentManagedClubId, this.Badge, ImageType.Club);
    ManagedClub currentManagedClub = Game.instance.CurrentManagedClub;
    this.ClubName.text = currentManagedClub.CacData.ClubName;
    this.AbbrClubName.text = currentManagedClub.CacData.ClubAbbrName;
    this.StadiumName.text = currentManagedClub.CacData.StadiumName;
    this.LoadCurrentKit(this.transform.Find("Container/Content/BottomPanel/KitColours/HomeKit/PlayerShirt").gameObject, CreateClubScreen.CaCData.HomeKit);
    this.LoadCurrentKit(this.transform.Find("Container/Content/BottomPanel/KitColours/AwayKit/PlayerShirt").gameObject, CreateClubScreen.CaCData.AwayKit);
  }

  private void LoadCurrentKit(GameObject kitObj, CreateClubKitData kitData)
  {
    if (kitData.IsPreOrder)
    {
      kitObj.transform.Find("KitBase").gameObject.SetActive(!kitData.IsPreOrder);
      kitObj.transform.Find("PreOrderKit").gameObject.SetActive(kitData.IsPreOrder);
    }
    else if (!string.IsNullOrEmpty(kitData.CustomKitID))
    {
      CustomisationAssetData kitAsset = this.kitCustomisationAssets.GetKitAsset(kitData.CustomKitID);
      kitObj.transform.Find("PreOrderKit").GetComponent<Image>().sprite = kitAsset.assetImage;
      kitObj.transform.Find("KitBase").gameObject.SetActive(false);
      kitObj.transform.Find("PreOrderKit").gameObject.SetActive(true);
    }
    else
    {
      kitObj.transform.Find("KitBase/ShirtBase").GetComponent<Image>().color = Helpers.HexToColour(kitData.PrimColour);
      Image component = kitObj.transform.Find("KitBase/ShirtBase/ShirtStyle").GetComponent<Image>();
      KitStyleAssetID style = (KitStyleAssetID) kitData.Style;
      component.enabled = style != 0;
      if (style != KitStyleAssetID.Block)
      {
        component.sprite = this.kitCustomisationAssets.GetKitStyleAsset(style).styleImage;
        component.color = Helpers.HexToColour(kitData.SecColour);
      }
      kitObj.transform.Find("KitBase/ShortBase").GetComponent<Image>().color = Helpers.HexToColour(kitData.ShortsColour);
      kitObj.transform.Find("KitBase/SockBase").GetComponent<Image>().color = Helpers.HexToColour(kitData.SocksColour);
    }
  }

  private void InitInputFields()
  {
    this.ClubName.onValueChanged.AddListener(new UnityAction<string>(this.OnClubNameValueChanged));
    this.StadiumName.onEndEdit.AddListener((UnityAction<string>) (_param1 => this.CustomStadiumName = true));
    this.StadiumName.onValueChanged.AddListener(new UnityAction<string>(this.OnStadiumNameValueChanged));
  }

  private void OnClubNameValueChanged(string value)
  {
    this.SetAbbrClubName();
    this.SetDefaultStadiumName();
    this.ValidateInput(this.ClubName, value);
  }

  private void OnStadiumNameValueChanged(string value)
  {
    this.ValidateInput(this.StadiumName, value);
  }

  private void ValidateInput(InputField inputField, string value)
  {
    string str = "";
    foreach (char c in value)
    {
      if (char.IsLetterOrDigit(c) || c == ' ')
        str += c.ToString();
    }
    if (!(str != value))
      return;
    inputField.text = str;
  }

  private void InitButtons()
  {
    this.ConfirmBtn.onClick.RemoveAllListeners();
    if (!this.IsModal)
      this.ConfirmBtn.onClick.AddListener(new UnityAction(this.ConfirmData));
    else
      this.ConfirmBtn.onClick.AddListener(new UnityAction(this.OverwriteData));
    if (!((UnityEngine.Object) this.BackBtn != (UnityEngine.Object) null))
      return;
    this.BackBtn.onClick.RemoveAllListeners();
    this.BackBtn.onClick.AddListener(new UnityAction(this.GoBack));
  }

  public void GoBack()
  {
    if (!Save.SaveSlotLoaded)
    {
      App.instance.IsCreateClubSave = false;
      global::UI.screens[0].SetActive(true);
    }
    else
      ModalController.Instance().CloseModal();
    this.gameObject.SetActive(false);
  }

  private void PopulateEditKitButtons()
  {
    this.transform.Find("Container/Content/BottomPanel/KitColours/HomeKit/ButtonSecondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowCreateClubKitModal(true, CreateClubScreen.TempHomeKit)));
    this.transform.Find("Container/Content/BottomPanel/KitColours/AwayKit/ButtonSecondary").GetComponent<Button>().onClick.AddListener((UnityAction) (() => ModalController.Instance().ShowCreateClubKitModal(false, CreateClubScreen.TempAwayKit)));
  }

  private void OverwriteData()
  {
    if (!this.ValidateData())
      return;
    this.SetClubData();
    Club currentUserClubData = Game.CurrentUserClubData;
    if (CreateClubScreen.HasSetBadge)
    {
      this.DestroyCaCTexture();
      ImageController.GetInstance().ClearCaCBadgeFromCache();
      global::CreateClub.OverwriteBadgeData(currentUserClubData);
      global::CreateClub.SaveBadgeImage();
    }
    global::CreateClub.OverwriteKitData(currentUserClubData);
    global::CreateClub.OverwriteClubName(currentUserClubData);
    int stadiumDataId = Club.GetStadiumDataID(Game.GetCurrentUserClubID());
    global::CreateClub.OverwriteStadiumName(Game.instance.g_StadiumData[stadiumDataId], CreateClubScreen.CaCData.StadiumName);
    Save.SaveData();
    if (global::UI.GetInstance().g_currentscreen != 4)
      global::UI.GetInstance().ChangeScreen(4);
    Game.instance.CurrentManagedClub.CacData = CreateClubScreen.CaCData;
    System.Action onConfirmChanges = CreateClubScreen.OnConfirmChanges;
    if (onConfirmChanges != null)
      onConfirmChanges();
    ImageController.GetInstance().ClearOldCaCBadges();
    ModalController.Instance().CloseModal();
  }

  private void ConfirmData()
  {
    if (!this.ValidateData())
      return;
    this.SetClubData();
    this.transform.Find("Container/Content").gameObject.SetActive(false);
    this.createClubPickerScreen.gameObject.SetActive(true);
    BackButtonAction.SetBackBtnFunction(new System.Action(this.createClubPickerScreen.GoBack));
    AnalyticsController.LogEvent("setCreateClubDetails");
  }

  public void DestroyCaCTexture()
  {
    Image component = this.transform.Find("Container/Content/BottomPanel/KitColours/Badge/kitimagepanel/kitimage").GetComponent<Image>();
    if (CreateClubScreen.HasSetBadge)
      UnityEngine.Object.Destroy((UnityEngine.Object) component.sprite.texture);
    else
      component.sprite = (Sprite) null;
  }

  private bool ValidateData()
  {
    if (!this.NameIsValid(this.ClubName.text, 5) || !this.NameIsValid(this.StadiumName.text, 5) || !this.NameIsValid(this.AbbrClubName.text, 3))
      return false;
    if (this.KitsClash())
    {
      Helpers.ShowToast(Translation.GetText("kit-colour-similar"));
      return false;
    }
    if (CreateClubScreen.HasSetBadge)
      return true;
    Helpers.ShowToast(Translation.GetText("badge-select"));
    return false;
  }

  private bool KitsClash()
  {
    Color kitColour1 = this.GetKitColour(CreateClubScreen.TempHomeKit);
    Color kitColour2 = this.GetKitColour(CreateClubScreen.TempAwayKit);
    return (double) FixtureKitHelper.HexColorDelta(FixtureKitHelper.ColorToHex(kitColour1), FixtureKitHelper.ColorToHex(kitColour2)) <= 35.0 || CreateClubScreen.TempHomeKit.IsPreOrder && CreateClubScreen.TempAwayKit.IsPreOrder || !string.IsNullOrEmpty(CreateClubScreen.TempHomeKit.CustomKitID) && CreateClubScreen.TempHomeKit.CustomKitID == CreateClubScreen.TempAwayKit.CustomKitID;
  }

  private Color GetKitColour(CreateClubKitData kitData)
  {
    Color kitColour = Color.clear;
    if (!string.IsNullOrEmpty(kitData.CustomKitID))
    {
      bool home = kitData.CustomKitID.Contains("Home");
      bool foundKit = false;
      LicencedKitData.KitData placeholderKitData = KitLoader.GetPlaceholderKitData(kitData.CustomKitID, home, out foundKit);
      if (foundKit)
        kitColour = Helpers.HexToColour(placeholderKitData.shirtPrimaryHex);
    }
    else
      kitColour = !kitData.IsPreOrder ? Helpers.HexToColour(kitData.PrimColour) : (Color) new Color32((byte) 129, (byte) 197, (byte) 240 /*0xF0*/, byte.MaxValue);
    return kitColour;
  }

  private bool NameIsValid(string name, int length)
  {
    int num = 0;
    for (int index = 0; index < name.Length; ++index)
    {
      if (name[index] == ' ')
        ++num;
      else if (!char.IsLetterOrDigit(name[index]))
      {
        Helpers.ShowToast(Translation.GetText("invalid-value"));
        return false;
      }
    }
    if (name.Length - num < length)
    {
      Helpers.ShowToast(Translation.GetText("enter-valid-name").Replace("{3}", length.ToString()));
      return false;
    }
    if (Helpers.StringInputIsValid(name))
      return true;
    Helpers.ShowToast(Translation.GetText("invalid-value"));
    return false;
  }

  private void SetClubData()
  {
    App.instance.IsCreateClubSave = true;
    CreateClubScreen.CaCData.ClubName = this.ClubName.text;
    CreateClubScreen.CaCData.ClubAbbrName = this.AbbrClubName.text.ToUpper();
    CreateClubScreen.CaCData.StadiumName = this.StadiumName.text;
    CreateClubScreen.CaCData.HomeKit = CreateClubScreen.TempHomeKit;
    CreateClubScreen.CaCData.AwayKit = CreateClubScreen.TempAwayKit;
    CreateClubScreen.CaCData.BadgeData = CreateClubScreen.TempBadgeData;
  }

  private void DrawBadge()
  {
    Button component = this.BadgeSelBtn.GetComponent<Button>();
    component.onClick.RemoveAllListeners();
    component.onClick.AddListener((UnityAction) (() =>
    {
      if ((!(CreateClubScreen.TempBadgeData.TeamName == "SM FC") ? 0 : (!string.IsNullOrEmpty(this.ClubName.text) ? 1 : 0)) != 0)
        CreateClubScreen.TempBadgeData.TeamName = this.ClubName.text;
      ModalController.Instance().ShowCreateClubBadgeModal(CreateClubScreen.TempBadgeData);
    }));
  }

  public void SetDefaultStadiumName()
  {
    if (this.CustomStadiumName)
      return;
    this.StadiumName.text = $"{this.ClubName.text} {Translation.GetText("stadium")}";
  }

  public void SetAbbrClubName()
  {
    if (this.ClubName.text.Length > 3)
      return;
    this.AbbrClubName.text = this.ClubName.text.Substring(0, this.ClubName.text.Length).ToUpper();
  }

  public IEnumerator ResetBackBtnFunc()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    CreateClubScreen createClubScreen = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      BackButtonAction.SetBackBtnFunction(new System.Action(createClubScreen.GoBack));
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForEndOfFrame();
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
