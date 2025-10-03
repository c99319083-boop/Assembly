// Decompiled with JetBrains decompiler
// Type: SMSeries.UI.LanguageDropdown
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using TMPro;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace SMSeries.UI;

[RequireComponent(typeof (TMP_Dropdown))]
public class LanguageDropdown : MonoBehaviour
{
  public System.Action OnLanguageChanged;
  [SerializeField]
  private TMP_Dropdown dropdown;

  public void Populate(string language)
  {
    for (int index = 0; index < Constants.AvailableLanguages.Count; ++index)
    {
      this.dropdown.options.Add(new TMP_Dropdown.OptionData(Translation.GetLanguageName(Constants.AvailableLanguages[index])));
      if (Constants.AvailableLanguages[index] == language)
        this.dropdown.SetValueWithoutNotify(index);
    }
    this.dropdown.onValueChanged.AddListener(new UnityAction<int>(this.OnLanguageOptionChanged));
  }

  private void OnLanguageOptionChanged(int index)
  {
    ModalController.Instance().ShowConfirmModal(Translation.GetText("language"), Translation.GetText("change-language-confirm"), new System.Action(this.OnConfirmLanguageChange), new System.Action(this.OnCancelLanguageChange));
  }

  private void OnConfirmLanguageChange()
  {
    this.StartCoroutine(Translation.SaveAndChangeLanguage(Constants.AvailableLanguages[this.dropdown.value]));
  }

  private void OnCancelLanguageChange()
  {
    for (int index = 0; index < Constants.AvailableLanguages.Count; ++index)
    {
      if (Constants.AvailableLanguages[index] == App.instance.CustomerLang)
        this.dropdown.SetValueWithoutNotify(index);
    }
  }
}
