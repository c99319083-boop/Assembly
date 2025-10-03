// Decompiled with JetBrains decompiler
// Type: DebugCultureInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DebugCultureInfo : MonoBehaviour
{
  private Transform cultureDropdownsContainerTrans;
  private List<Dropdown> cultureDropdowns = new List<Dropdown>();
  private Text currentCultureInfoText;
  private Button confirmBtn;
  private Button cancelBtn;
  private string _selectedCultureInfo;

  private string SelectedCultureInfo
  {
    get => this._selectedCultureInfo;
    set
    {
      this._selectedCultureInfo = value;
      this.RefreshCurrentCultureInfoText();
    }
  }

  private void Start()
  {
    this.SetReferences();
    this.Init();
    this.SetupDropdowns();
    this.SetupButtons();
  }

  private void Init() => this.SelectedCultureInfo = Thread.CurrentThread.CurrentCulture.Name;

  private void RefreshCurrentCultureInfoText()
  {
    this.currentCultureInfoText.text = this.SelectedCultureInfo;
  }

  private void SetupDropdowns()
  {
    this.SetupCalendarDropdown(this.cultureDropdowns[0], typeof (GregorianCalendar));
    this.SetupCalendarDropdown(this.cultureDropdowns[1], typeof (UmAlQuraCalendar));
    this.SetupCalendarDropdown(this.cultureDropdowns[2], typeof (ThaiBuddhistCalendar));
    this.SetupCalendarDropdown(this.cultureDropdowns[3], typeof (HijriCalendar));
  }

  private void SetupCalendarDropdown(Dropdown cultureDropdown, System.Type calendarType)
  {
    List<CultureInfo> culturesData = ((IEnumerable<CultureInfo>) CultureInfo.GetCultures(CultureTypes.AllCultures)).Where<CultureInfo>((Func<CultureInfo, bool>) (x => x.Calendar.GetType() == calendarType)).OrderBy<CultureInfo, string>((Func<CultureInfo, string>) (x => x.Name)).ToList<CultureInfo>();
    List<string> options = new List<string>();
    for (int index = 0; index < culturesData.Count; ++index)
      options.Add($"{culturesData[index].EnglishName} - {culturesData[index].Name}");
    cultureDropdown.ClearOptions();
    cultureDropdown.AddOptions(options);
    cultureDropdown.onValueChanged.AddListener((UnityAction<int>) (index => this.SelectedCultureInfo = culturesData[index].Name));
  }

  private void SetupButtons()
  {
    this.confirmBtn.GetComponentInChildren<Text>().text = "Confirm";
    this.confirmBtn.onClick.AddListener((UnityAction) (() => this.ChangeCultureInfo()));
    this.cancelBtn.GetComponentInChildren<Text>().text = "Reset";
    this.cancelBtn.onClick.AddListener((UnityAction) (() => this.ResetCultureInfoToDefault()));
  }

  private void ResetCultureInfoToDefault()
  {
    PlayerPrefs.DeleteKey("PrefCultureInfoDebug");
    this.currentCultureInfoText.text = "en-GB";
    this.OnCultureInfoChanged();
  }

  private void ChangeCultureInfo()
  {
    PlayerPrefs.SetString("PrefCultureInfoDebug", this.SelectedCultureInfo);
    this.OnCultureInfoChanged();
  }

  private void OnCultureInfoChanged()
  {
    PlayerPrefs.DeleteKey("PrefLang");
    this.currentCultureInfoText.text += " - Restart the App";
    this.confirmBtn.gameObject.SetActive(false);
    this.cancelBtn.gameObject.SetActive(false);
    this.cultureDropdownsContainerTrans.gameObject.SetActive(false);
  }

  private void SetReferences()
  {
    Transform transform = this.transform.Find("BottomPanel");
    this.cultureDropdownsContainerTrans = transform.Find("Content/Dropdowns");
    this.cultureDropdowns.Add(this.cultureDropdownsContainerTrans.Find("Gregorian/Dropdown").GetComponent<Dropdown>());
    this.cultureDropdowns.Add(this.cultureDropdownsContainerTrans.Find("UmAlQura/Dropdown").GetComponent<Dropdown>());
    this.cultureDropdowns.Add(this.cultureDropdownsContainerTrans.Find("ThaiBuddhist/Dropdown").GetComponent<Dropdown>());
    this.cultureDropdowns.Add(this.cultureDropdownsContainerTrans.Find("HijriCalendar/Dropdown").GetComponent<Dropdown>());
    this.currentCultureInfoText = transform.Find("CurrentCultureInfo").GetComponent<Text>();
    this.confirmBtn = transform.Find("ConfirmBtn").GetComponent<Button>();
    this.cancelBtn = transform.Find("CancelBtn").GetComponent<Button>();
  }

  private void OnDestroy()
  {
    foreach (Dropdown cultureDropdown in this.cultureDropdowns)
      cultureDropdown.onValueChanged.RemoveAllListeners();
    this.confirmBtn.onClick.RemoveAllListeners();
    this.cancelBtn.onClick.RemoveAllListeners();
  }
}
