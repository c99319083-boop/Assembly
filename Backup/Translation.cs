// Decompiled with JetBrains decompiler
// Type: Translation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using EasyAlphabetArabic;
using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

#nullable disable
public class Translation : MonoBehaviour
{
  public const string English = "en_EN";
  public const string ArabicEgypt = "ar_EG";
  public const string Spanish = "es_ES";
  public const string French = "fr_FR";
  public const string German = "de_DE";
  public const string Indonesian = "id_ID";
  public const string Italian = "it_IT";
  public const string Dutch = "nl_NL";
  public const string PortuguesePortugal = "pt_PT";
  public const string Turkish = "tr_TR";
  public const string Japanese = "ja_JP";
  public const string Korean = "ko_KR";
  public const string Russian = "ru_RU";
  public const string Thai = "th_TH";
  public const string Malay = "ms_MY";
  public const string Polish = "pl_PL";
  public const string Greek = "el_GR";
  public const string PortugueseBrazil = "pt_BR";
  public const string Chinese = "zh_CN";
  public static Dictionary<string, string> translationDictionary;
  public static Dictionary<string, string> newTranslationText = new Dictionary<string, string>();
  public static List<string> RTLlanguages = new List<string>()
  {
    "ar_EG"
  };
  private static List<string> missingTranslations;

  public static Action<string> OnLanguageSet { get; set; }

  public static string GetLanguageName(string cultureCode)
  {
    string languageName;
    switch (cultureCode)
    {
      case "ar_EG":
        languageName = "العربية";
        break;
      case "de_DE":
        languageName = "Deutsch";
        break;
      case "el_GR":
        languageName = "Ελληνικά";
        break;
      case "en_EN":
        languageName = "English";
        break;
      case "es_ES":
        languageName = "Español";
        break;
      case "fr_FR":
        languageName = "Français";
        break;
      case "id_ID":
        languageName = "Indonesian";
        break;
      case "it_IT":
        languageName = "Italiano";
        break;
      case "ja_JP":
        languageName = "日本語";
        break;
      case "ko_KR":
        languageName = "한국어";
        break;
      case "ms_MY":
        languageName = "Melayu";
        break;
      case "nl_NL":
        languageName = "Nederlands";
        break;
      case "pl_PL":
        languageName = "Polski";
        break;
      case "pt_BR":
        languageName = "Português Brasileiro";
        break;
      case "pt_PT":
        languageName = "Português";
        break;
      case "ru_RU":
        languageName = "русский";
        break;
      case "th_TH":
        languageName = "ภาษาไทย";
        break;
      case "tr_TR":
        languageName = "Türkçe";
        break;
      case "zh_CN":
        languageName = "简体中文";
        break;
      default:
        languageName = "";
        break;
    }
    return languageName;
  }

  public static IEnumerator SaveAndChangeLanguage(string selectedLanguage)
  {
    UI.GetInstance().ShowGenericLoading();
    if (Save.SaveSlotLoaded)
      Save.SaveData(Save.CurrentSlot);
    while (Save.saveInProgress)
      yield return (object) new WaitForEndOfFrame();
    App.ChangeLanguage(selectedLanguage);
  }

  public static string TextNeedsDeciding(string text)
  {
    Debug.LogError((object) ("Translation::TextNeedsDeciding() String of text needs deciding / translating : " + text));
    return text;
  }

  public static string GetText(string key)
  {
    if (key.StartsWith("string-"))
      key = key.Remove(0, 7);
    string text = $"###{key}###";
    if (Translation.translationDictionary == null)
      Translation.LoadTranslationFromFile();
    if (Constants.ZULU_MODE)
    {
      if (Translation.translationDictionary.ContainsKey(key))
        text = "zzz";
      else if (Translation.newTranslationText.ContainsKey(key))
        text = "zzz";
      else
        Debug.LogError((object) ("no translation for : " + key));
    }
    else if (Translation.translationDictionary.ContainsKey(key))
      text = Translation.translationDictionary[key];
    else if (Translation.newTranslationText.ContainsKey(key))
    {
      text = Translation.newTranslationText[key];
    }
    else
    {
      if (Translation.missingTranslations == null)
        Translation.missingTranslations = new List<string>();
      if (!Translation.missingTranslations.Contains(key))
        Translation.missingTranslations.Add(key);
    }
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
      return !Constants.usingRTL ? text : EasyArabicCore.CorrectString(text);
    string str = PlayerPrefs.GetString("PrefLang");
    return Translation.RTLlanguages.Contains(str) ? EasyArabicCore.CorrectString(text) : text;
  }

  public static string TemplateReplace(
    string originalString,
    Dictionary<string, string> replacements)
  {
    foreach (KeyValuePair<string, string> replacement in replacements)
      originalString = Regex.Replace(originalString, StringBuilderHelper.MultiArgumentBuilder("{", replacement.Key, "}"), replacement.Value, RegexOptions.IgnoreCase);
    return originalString;
  }

  public static string SingularReplace(string originalString, string replacement)
  {
    return Regex.Replace(Translation.GetText(originalString), "\\{.*?\\}", replacement, RegexOptions.IgnoreCase);
  }

  public static string BuilderTemplateReplace(
    string originalString,
    Dictionary<string, string> replacements)
  {
    StringBuilderHelper.StartMultiFrameBuilder(originalString, originalString);
    foreach (KeyValuePair<string, string> replacement in replacements)
      StringBuilderHelper.ReplaceMultiFrameBuilder(originalString, StringBuilderHelper.MultiArgumentBuilder("{", replacement.Key, "}"), replacement.Value);
    return StringBuilderHelper.FinishMultiFrameBuilder(originalString);
  }

  public static void LoadTranslationFromFile()
  {
    string savedLanguage = Translation.GetSavedLanguage();
    TextAsset textAsset = UnityEngine.Resources.Load("Translation_File_" + savedLanguage) as TextAsset;
    if ((UnityEngine.Object) textAsset == (UnityEngine.Object) null)
    {
      textAsset = UnityEngine.Resources.Load("Translation_File_en_EN") as TextAsset;
      PlayerPrefs.SetString("PrefLang", "en_EN");
    }
    JSONObject asObject = JSON.Parse(textAsset.ToString()).AsObject;
    Translation.translationDictionary = new Dictionary<string, string>();
    foreach (string key in asObject.Keys)
      Translation.translationDictionary.Add(key, (string) asObject[key]);
    Action<string> onLanguageSet = Translation.OnLanguageSet;
    if (onLanguageSet == null)
      return;
    onLanguageSet(savedLanguage);
  }

  public static string GetSavedLanguage()
  {
    if (!PlayerPrefs.HasKey("PrefLang") || !Constants.AvailableLanguages.Contains(PlayerPrefs.GetString("PrefLang")))
    {
      string fromSystemLanguage = Translation.GetJsonLanguageCodeFromSystemLanguage(Application.systemLanguage);
      if (fromSystemLanguage == null)
        return Constants.DEFAULT_LANGUAGE[SystemLanguage.English];
      PlayerPrefs.SetString("PrefLang", fromSystemLanguage);
    }
    string savedLanguage = PlayerPrefs.GetString("PrefLang");
    if ((UnityEngine.Object) App.instance != (UnityEngine.Object) null)
    {
      App.instance.CustomerLang = savedLanguage;
      Constants.usingRTL = Translation.RTLlanguages.Contains(App.instance.CustomerLang);
    }
    return savedLanguage;
  }

  public static string GetLanguageISOCultureCode(string languageCode)
  {
    switch (languageCode)
    {
      case "Deutschland":
        return "de-DE";
      case "Español":
        return "es-ES";
      case "Français":
        return "fr-FR";
      case "Indonesian":
        return "id-ID";
      case "Italiano":
        return "it-IT";
      case "Melayu":
        return "ms-MY";
      case "Nederlands":
        return "nl-NL";
      case "Polski":
        return "pl-PL";
      case "Português":
        return "pt-PT";
      case "Türkçe":
        return "tr-TR";
      case "Zulu":
        return "zu-ZA";
      case "português brasileiro":
        return "pt-BR";
      case "Ελληνικά":
        return "el-GR";
      case "Русский":
        return "ru-RU";
      case "ภาษาไทย":
        return "th-TH";
      case "中文 (简体)":
        return "zh-CN";
      case "中文 (繁體)":
        return "zh-TW";
      case "日本語":
        return "ja-JP";
      case "한국어":
        return "ko-KR";
      default:
        return "en-US";
    }
  }

  public static string GetJsonLanguageCodeFromSystemLanguage(SystemLanguage systemLanguage)
  {
    return Constants.DEFAULT_LANGUAGE.ContainsKey(systemLanguage) ? Constants.DEFAULT_LANGUAGE[systemLanguage] : (string) null;
  }

  public static void TranslateTacticsScreen(GameObject screen)
  {
    if (TacticsController.IsMatchTactics)
      OverviewTabSelection.Instance.showStats.GetComponentInChildren<TextMeshProUGUI>().text = Translation.GetText("match-stats");
    Transform transform = screen.transform.Find("ScreenContainer/ScreenContent");
    string n = "TacticsPosText/Text";
    for (int index = 1; index < 8; ++index)
    {
      Transform child = transform.Find("PosZones").transform.GetChild(index);
      if (index != 1)
      {
        if (index != 4)
        {
          if (index == 7)
          {
            child.GetChild(1).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-D").ToUpper() + Translation.GetText("pos-R").ToUpper();
            child.GetChild(2).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-DM").ToUpper() + Translation.GetText("pos-R").ToUpper();
            child.GetChild(3).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-M").ToUpper() + Translation.GetText("pos-R").ToUpper();
            child.GetChild(5).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-AM").ToUpper() + Translation.GetText("pos-R").ToUpper();
            child.GetChild(7).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-F").ToUpper() + Translation.GetText("pos-R").ToUpper();
          }
        }
        else
        {
          child.GetChild(1).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-D").ToUpper() + Translation.GetText("pos-C").ToUpper();
          child.GetChild(2).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-DM").ToUpper() + Translation.GetText("pos-C").ToUpper();
          child.GetChild(3).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-M").ToUpper() + Translation.GetText("pos-C").ToUpper();
          child.GetChild(5).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-AM").ToUpper() + Translation.GetText("pos-C").ToUpper();
          child.GetChild(7).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-F").ToUpper() + Translation.GetText("pos-C").ToUpper();
        }
      }
      else
      {
        child.GetChild(1).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-D").ToUpper() + Translation.GetText("pos-L").ToUpper();
        child.GetChild(2).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-DM").ToUpper() + Translation.GetText("pos-L").ToUpper();
        child.GetChild(3).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-M").ToUpper() + Translation.GetText("pos-L").ToUpper();
        child.GetChild(5).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-AM").ToUpper() + Translation.GetText("pos-L").ToUpper();
        child.GetChild(7).Find(n).GetComponent<TMP_Text>().text = Translation.GetText("pos-F").ToUpper() + Translation.GetText("pos-L").ToUpper();
      }
    }
  }
}
