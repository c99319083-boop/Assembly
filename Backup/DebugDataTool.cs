// Decompiled with JetBrains decompiler
// Type: DebugDataTool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 9857B26A-EB70-42F8-82E8-767A38E17A11
// Assembly location: C:\Program Files (x86)\Steam\steamapps\common\Soccer Manager 2025\sm_Data\Managed\Assembly-CSharp.dll

using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
public class DebugDataTool : MonoBehaviour
{
  public bool hasInit;
  private DebugDataTool.Tabs currentTab;
  private Dictionary<string, Dictionary<string, object>> ChangesMade = new Dictionary<string, Dictionary<string, object>>();
  private bool facilityChangesMade;
  private static Dictionary<DebugDataTool.Tabs, string> TabNames = new Dictionary<DebugDataTool.Tabs, string>()
  {
    {
      DebugDataTool.Tabs.ManagerLevels,
      "Manager Levels"
    },
    {
      DebugDataTool.Tabs.Finances,
      "Finances"
    },
    {
      DebugDataTool.Tabs.Training,
      "Training"
    },
    {
      DebugDataTool.Tabs.Facilities,
      "Facility Tree"
    },
    {
      DebugDataTool.Tabs.FacilityVals,
      "Facility Constants"
    }
  };

  public void Init()
  {
    if (this.hasInit)
      return;
    this.DrawTabs();
    this.DrawData(DebugDataTool.Tabs.Facilities);
    this.currentTab = DebugDataTool.Tabs.Facilities;
    this.ToggleHeading(DebugDataTool.Tabs.Facilities);
    this.InitExportButton();
    this.hasInit = true;
  }

  private void InitExportButton()
  {
    this.transform.Find("DataContainer/ExportBtn").GetComponent<Button>().onClick.RemoveAllListeners();
    this.transform.Find("DataContainer/ExportBtn").GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
    {
      this.CreateGenericJSONFiles();
      if (this.facilityChangesMade)
        this.CreateFacilitiesJSONFile();
      Helpers.ShowToast("Changes Exported");
    }));
  }

  private void DrawTabs()
  {
    for (int key = 0; key < DebugDataTool.TabNames.Count; ++key)
    {
      DebugDataTool.Tabs tab = (DebugDataTool.Tabs) key;
      GameObject gameObject = Object.Instantiate<GameObject>(this.transform.Find("TabContainer/Template").gameObject, this.transform.Find("TabContainer"));
      gameObject.transform.Find("Text").GetComponent<Text>().text = DebugDataTool.TabNames[(DebugDataTool.Tabs) key];
      gameObject.GetComponent<Button>().onClick.RemoveAllListeners();
      gameObject.GetComponent<Button>().onClick.AddListener((UnityAction) (() =>
      {
        this.DrawData(tab);
        this.ToggleHeading(tab);
      }));
    }
    this.transform.Find("TabContainer/Template").gameObject.SetActive(false);
  }

  private void ToggleHeading(DebugDataTool.Tabs tab)
  {
    if (tab == DebugDataTool.Tabs.Facilities)
    {
      this.transform.Find("DataContainer/FacilityHeading").gameObject.SetActive(true);
      this.transform.Find("DataContainer/ManagerHeading").gameObject.SetActive(false);
    }
    else
    {
      this.transform.Find("DataContainer/FacilityHeading").gameObject.SetActive(false);
      this.transform.Find("DataContainer/ManagerHeading").gameObject.SetActive(false);
    }
  }

  private void DrawData(DebugDataTool.Tabs tab)
  {
    this.DestroyOldRows();
    this.currentTab = tab;
    if (tab != DebugDataTool.Tabs.Facilities)
    {
      Dictionary<string, object> valuesFromClass = this.GetValuesFromClass(tab);
      if (valuesFromClass != null)
        this.DrawGenericData(tab, valuesFromClass);
    }
    global::UI.ScrollToTop(this.transform.Find("DataContainer/Scroll View/Viewport/Content").GetComponent<RectTransform>(), pos: -10000f);
  }

  private void DestroyOldRows()
  {
    foreach (Transform transform in this.transform.Find("DataContainer/Scroll View/Viewport/Content/Data"))
    {
      if (transform.name.Contains("ConstRow"))
        Object.Destroy((Object) transform.gameObject);
    }
  }

  private void DrawGenericData(DebugDataTool.Tabs tab, Dictionary<string, object> values)
  {
    int count = 0;
    foreach (KeyValuePair<string, object> data in values)
    {
      data.GetType();
      values.GetType();
      this.CreateRowForData(data, count, tab);
      ++count;
    }
  }

  private void CreateRowForData(
    KeyValuePair<string, object> data,
    int count,
    DebugDataTool.Tabs tab)
  {
    GameObject newRow = Object.Instantiate<GameObject>(this.transform.Find("DataContainer/Scroll View/Viewport/Content/Data/Template").gameObject, this.transform.Find("DataContainer/Scroll View/Viewport/Content/Data"));
    newRow.name = "ConstRow" + count.ToString();
    newRow.transform.Find("Text").GetComponent<Text>().text = data.Key;
    newRow.transform.Find("Type").GetComponent<Text>().text = data.Value.GetType().ToString();
    newRow.transform.Find("InputField").GetComponent<InputField>().SetTextWithoutNotify(data.Value.ToString());
    newRow.SetActive(true);
    newRow.transform.Find("Button").GetComponent<Button>().onClick.RemoveAllListeners();
    object obj = data.Value;
    newRow.transform.Find("Button").GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.EditValueFromTab(tab, data, newRow.transform.Find("InputField").GetComponent<InputField>().text)));
  }

  private void EditValueFromTab(
    DebugDataTool.Tabs tab,
    KeyValuePair<string, object> data,
    string newVal)
  {
    object classFromTab = this.GetClassFromTab(tab);
    if (classFromTab == null)
      return;
    foreach (FieldInfo field in classFromTab.GetType().GetFields())
    {
      if (field.Name == data.Key)
      {
        object obj1 = field.GetValue(classFromTab);
        object obj2 = DebugDataController.ParseValue((object) newVal, data.Value);
        if (obj2 != null)
        {
          field.SetValue(classFromTab, obj2);
          if (obj1 != field.GetValue(classFromTab))
          {
            this.AddChangeToDictionary(classFromTab.ToString(), data);
            Helpers.ShowToast("Value changed");
          }
        }
      }
    }
  }

  private void AddChangeToDictionary(string className, KeyValuePair<string, object> data)
  {
    this.ClearOrAddClassToChanges(className);
    foreach (KeyValuePair<string, object> keyValuePair in this.GetValuesFromClass(this.currentTab))
      this.ChangesMade[className].Add(keyValuePair.Key, keyValuePair.Value);
  }

  private void ClearOrAddClassToChanges(string className)
  {
    if (this.ChangesMade.ContainsKey(className))
      this.ChangesMade[className].Clear();
    else
      this.ChangesMade.Add(className, new Dictionary<string, object>());
  }

  private object GetClassFromTab(DebugDataTool.Tabs tab)
  {
    object classFromTab;
    switch (tab)
    {
      case DebugDataTool.Tabs.FacilityVals:
        classFromTab = (object) new FacilitiesConfig();
        break;
      case DebugDataTool.Tabs.Finances:
        classFromTab = (object) new FinanceConfig();
        break;
      case DebugDataTool.Tabs.ManagerLevels:
        classFromTab = (object) new ManagerLevelConfig();
        break;
      case DebugDataTool.Tabs.Training:
        classFromTab = (object) new TrainingConfig();
        break;
      default:
        classFromTab = (object) null;
        break;
    }
    return classFromTab;
  }

  private Dictionary<string, object> GetValuesFromClass(DebugDataTool.Tabs tab)
  {
    object classFromTab = this.GetClassFromTab(tab);
    return classFromTab != null ? this.GetValuesFromFields(classFromTab) : (Dictionary<string, object>) null;
  }

  private Dictionary<string, object> GetValuesFromFields(object classType)
  {
    Dictionary<string, object> valuesFromFields = new Dictionary<string, object>();
    foreach (FieldInfo field in classType.GetType().GetFields())
    {
      if (DebugDataController.IsFieldEditableType(field.GetValue(classType)))
        valuesFromFields.Add(field.Name, field.GetValue(classType));
    }
    return valuesFromFields;
  }

  public void CreateGenericJSONFiles()
  {
    foreach (KeyValuePair<string, Dictionary<string, object>> keyValuePair in this.ChangesMade)
    {
      string contents = JsonConvert.SerializeObject((object) keyValuePair.Value);
      File.WriteAllText($"Assets/Resources/DataConfig/{keyValuePair.Key}.json", contents);
    }
  }

  public void CreateFacilitiesJSONFile()
  {
    File.WriteAllText("Assets/Resources/DataConfig/FacilitiesScoutConfig.json", JsonConvert.SerializeObject((object) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Scouting]));
    File.WriteAllText("Assets/Resources/DataConfig/FacilitiesYouthConfig.json", JsonConvert.SerializeObject((object) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.YouthAcademy]));
    File.WriteAllText("Assets/Resources/DataConfig/FacilitiesTrainingConfig.json", JsonConvert.SerializeObject((object) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.Training]));
    File.WriteAllText("Assets/Resources/DataConfig/FacilitiesStadiumConfig.json", JsonConvert.SerializeObject((object) FacilitiesConstants.CONST_FACILITY_TECH_TREES[Facility.ClubZone]));
  }

  private enum Tabs
  {
    Facilities,
    FacilityVals,
    Finances,
    ManagerLevels,
    Training,
  }
}
