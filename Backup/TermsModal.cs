// Decompiled with JetBrains decompiler
// Type: TermsModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class TermsModal : MonoBehaviour
{
  [SerializeField]
  private TMP_Text title;
  [SerializeField]
  private TMP_Text description;
  [SerializeField]
  private Button termsButton;
  [SerializeField]
  private Button privacyButton;
  [SerializeField]
  private Button confirmButton;

  private void Start()
  {
    AnalyticsController.LogEvent("visitAdPersonalisation");
    this.PopulateText();
    this.confirmButton.onClick.AddListener(new UnityAction(this.OnClickConfirmButton));
    this.privacyButton.onClick.AddListener(new UnityAction(this.OnClickPrivacyButton));
    this.termsButton.onClick.AddListener(new UnityAction(this.OnClickTermsButton));
  }

  private void PopulateText()
  {
    this.title.SetText(Translation.SingularReplace("tandcaccept-title", "Soccer Manager 2026"));
    this.description.SetText($"{Translation.GetText("tandcaccept-body1")} {Translation.GetText("tandcaccept-body2")}");
  }

  private void OnClickConfirmButton() => this.AttemptToSendAcceptedDetails();

  private void OnClickPrivacyButton()
  {
    AnalyticsController.LogEvent("onboardingAdPersonalisation", "choice", "viewPolicy");
    Application.OpenURL("https://www.soccermanager.com/privacy/");
  }

  private void OnClickTermsButton()
  {
    AnalyticsController.LogEvent("onboardingAdPersonalisation", "choice", "viewTerms");
    Application.OpenURL("https://www.soccermanager.com/terms/");
  }

  public void AttemptToSendAcceptedDetails()
  {
    Object.Destroy((Object) this.gameObject);
    if (CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile == null || CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.BaseManagerType != ManagerType.Unselected && CustomerDataController.Instance.CustomerDataHolder.Userdata.UserManagerProfile.ManagerUserName != null)
      return;
    ModalController.Instance().ShowUserProfileCreateModal(true);
  }
}
