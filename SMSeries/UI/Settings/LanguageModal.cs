// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.Settings.LanguageModal
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace SMSeries.UI.Settings;

public class LanguageModal : MonoBehaviour
{
  [SerializeField]
  private Toggle helperRow;
  [SerializeField]
  private Button confirmButton;
  private string selectedLanguage;

  private void Awake()
  {
    foreach (string availableLanguage in Constants.AvailableLanguages)
    {
      string countryCode = availableLanguage;
      Toggle toggle = Object.Instantiate<Toggle>(this.helperRow, this.helperRow.transform.parent);
      toggle.GetComponentInChildren<TMP_Text>().text = Translation.GetLanguageName(countryCode);
      toggle.onValueChanged.AddListener((UnityAction<bool>) (enable =>
      {
        if (!enable)
          return;
        this.selectedLanguage = countryCode;
      }));
      if (App.instance.CustomerLang == countryCode)
        toggle.isOn = true;
    }
    this.helperRow.gameObject.SetActive(false);
    this.confirmButton.onClick.AddListener(new UnityAction(this.ChangeLanguage));
  }

  private void ChangeLanguage() => App.ChangeLanguage(this.selectedLanguage);
}
